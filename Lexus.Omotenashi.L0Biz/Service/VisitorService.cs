using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0Biz.Service
{

    public class VisitorService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitorService
    {

        #region コンストラクタ
        public VisitorService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        public enum ErrCode
        {
            OK = 0                            /* Errなし                    */
        }

        #endregion

        #region メソッド

        public int SetInitStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            Log.Trace(string.Format("SetInitStatus Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}"
                                   , kaisyaCd, tenpoCd, rttCd, cstmrCd));
            var watch = Stopwatch.StartNew();
            var ret = (int)ErrCode.OK;
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            //初期店内エリアCDを取得
            string tareaCd = null;
            VisitorRaitenInfoDTO raitenInfo = GetRaitenInfo(kaisyaCd, tenpoCd, rttCd);

            // 受付完了時のみエリア移動を実施する
            if (raitenInfo.cdUketukeStatus == L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE)
            {
                // 外出優先
                if (raitenInfo.kbMatiGaisyutu == L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT)
                {
                    tareaCd = GetOutTAreaCode(kaisyaCd, tenpoCd);
                }
                // 外出以外は目的毎
                else
                {
                    switch (raitenInfo.cdUmokuteki)
                    {
                        case L3Constant.DB_L2.CD_MOKUTEKI.SERVICE:
                            tareaCd = GetTAreaCode(kaisyaCd, tenpoCd, rttCd);
                            break;
                        case L3Constant.DB_L2.CD_MOKUTEKI.NEGOTIATION:
                            var dto = DbContext.GetSettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.INIT_POS_NEGO);
                            if (dto != null)
                                tareaCd = dto.SettingValue;
                            break;
                        default:
                            break;
                    }
                }
            }

            if (!GetMainChipStatus(kaisyaCd, tenpoCd, rttCd))
            {
                //お客様チップ登録APIを呼び出す
                var operationKb = L0Biz.Service.VisitorChipService.OPERATION.CREATE;
                ret = ServiceContext.VisitorChipService.SetVisitorChip(kaisyaCd, tenpoCd, operationKb, rttCd, cstmrCd);
            }
            else
            {
                //既存のメインチップを更新
                UpdateMainChip(kaisyaCd, tenpoCd, rttCd, cstmrCd, tareaCd);
            }

            //同伴者ステータステーブルに未登録の顧客IDを取得
            var setCstmr = GetCustomersList(rttCd);

            if (setCstmr.Count != 0)
            {
                for (int i = 0; i < setCstmr.Count; i++)
                {
                    //未登録の顧客IDを同伴者テーブルに追加
                    CreateCustomer(kaisyaCd, tenpoCd, setCstmr[i].cstmrCd);
                }
            }

            //初期店内エリアCDが取得できた場合呈茶指示登録APIを呼び出す
            if (tareaCd != null)
            {
                ServingInstructInfo sevInfo = new ServingInstructInfo();
                sevInfo.rttCd = rttCd;
                sevInfo.chipNo = 1;
                sevInfo.instructKbn = L3Constant.DB.KB_TSIJI.DOING;

                ret = ServiceContext.TeicyaService.SetSiji(kaisyaCd, tenpoCd, new ServingInstructInfo[] { sevInfo });
            }
            Log.Trace(string.Format("SetInitStatus End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }

        #region Valentine専用初期ステータス登録
        /// <summary>
        /// 受付後、人・車管理で必要な情報を作成する(Valentine専用)
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        public int SetInitStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, decimal? vehicleId, string pAreaCd = null)
        {
            Log.Trace(string.Format("SetInitStatus Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}"
                                   , kaisyaCd, tenpoCd, rttCd, cstmrCd));
            var watch = Stopwatch.StartNew();
            var ret = (int)ErrCode.OK;
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            //if (String.IsNullOrEmpty(pAreaCd))
            //    throw new ArgumentException("Argment Err (pAreaCd)");

            //初期店内エリアCDを取得
            string tareaCd = null;
            VisitorRaitenInfoDTO raitenInfo = GetRaitenInfo(kaisyaCd, tenpoCd, rttCd);

            // 受付完了時のみエリア移動を実施する
            if (raitenInfo.cdUketukeStatus == L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE) 
            {
                // 外出優先
                if (raitenInfo.kbMatiGaisyutu == L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT)
                {
                    tareaCd = GetOutTAreaCode(kaisyaCd, tenpoCd);
                }
                // 外出以外は目的毎
                else 
                {
                    switch (raitenInfo.cdUmokuteki)
                    {
                        case L3Constant.DB_L2.CD_MOKUTEKI.SERVICE:
                            tareaCd = GetTAreaCode(kaisyaCd, tenpoCd, rttCd);
                            break;
                        case L3Constant.DB_L2.CD_MOKUTEKI.NEGOTIATION:
                            var dto = DbContext.GetSettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.INIT_POS_NEGO);
                            if (dto != null)
                                tareaCd = dto.SettingValue;
                            break;
                        default:
                            break;
                    }
                }
            }

            if (!GetMainChipStatus(kaisyaCd, tenpoCd, rttCd))
            {
                //お客様チップ登録APIを呼び出す
                var operationKb = L0Biz.Service.VisitorChipService.OPERATION.CREATE;
                ret = ServiceContext.VisitorChipService.SetVisitorChip(kaisyaCd, tenpoCd, operationKb, rttCd, cstmrCd);
            }
            else
            {
                //既存のメインチップを更新
                UpdateMainChip(kaisyaCd, tenpoCd, rttCd, cstmrCd, tareaCd);
            }

            //同伴者ステータステーブルに未登録の顧客IDを取得
            var setCstmr = GetCustomersList(rttCd);

            if(setCstmr.Count != 0){
                for(int i = 0 ;i < setCstmr.Count ;i++){
                    //未登録の顧客IDを同伴者テーブルに追加
                    CreateCustomer(kaisyaCd, tenpoCd, setCstmr[i].cstmrCd);
                }
            }
           
            //初期店内エリアCDが取得できた場合呈茶指示登録APIを呼び出す
            if (tareaCd != null)
            {
                ServingInstructInfo sevInfo = new ServingInstructInfo();
                sevInfo.rttCd = rttCd;
                sevInfo.chipNo = 1;
                sevInfo.instructKbn = L3Constant.DB.KB_TSIJI.DOING;

                ret = ServiceContext.TeicyaService.SetSiji(kaisyaCd, tenpoCd, new ServingInstructInfo[] { sevInfo });
            }

            if (vehicleId != null)
            {

                decimal vclid = (decimal)vehicleId;

                // 車両ステータステーブルに当該車両IDのレコードが存在するか確認する
                int result = DbContext.VisitorRepository.IsPAreaCd(kaisyaCd, vclid);

                // 受付時来店目的コードごとの車両の作業ステータスの初期値を設定
                string initWorkStatusCd = GetInitWorkStatus(raitenInfo.cdUmokuteki);

                if (false)
                {
                    // 予約情報取得
                    Log.Trace(string.Format("GetCarWashReservation Begin. kaisyaCd:{0}, vclCd:{1}", kaisyaCd, vclid));
                    VehicleWashReservationDTO vehicleWashInfoDTO = DbContext.VisitorRepository.GetCarWashReservation(kaisyaCd, tenpoCd, rttCd, vclid);

                    // 車両作業実績の作業実績Noの最大値を取得
                    Log.Trace(string.Format("CountMaxVehicleWorkJisseki Begin. kaisyaCd:{0}, vclCd:{1}", kaisyaCd, vclid));
                    int nextNoWorkAct = DbContext.VisitorRepository.CountMaxVehicleWorkJisseki(kaisyaCd, vclid) + 1;
                    vehicleWashInfoDTO.noWorkact = nextNoWorkAct;

                    // 車両作業実績テーブルにレコード追加
                    Log.Trace(string.Format("InsertVehicleWorkJisseki Begin. kaisyaCd:{0}, vclCd:{1}, nextNoWorkAct:{2}, carWashDTO:{3}"
                        , kaisyaCd, vclid, nextNoWorkAct, vehicleWashInfoDTO));
                    DbContext.VisitorRepository.InsertVehicleWorkJisseki(kaisyaCd, tenpoCd, rttCd, vclid, vehicleWashInfoDTO);

                    if (raitenInfo.cdUketukeStatus == L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE)
                    {
                        // 予約情報再取得
                        Log.Trace(string.Format("GetCurrentCarWashReservation Begin. kaisyaCd:{0}, vclCd:{1}", kaisyaCd, vclid));
                        vehicleWashInfoDTO = DbContext.VisitorRepository.GetCurrentCarWashReservation(kaisyaCd, vclid);

                        // 車両ステータス更新
                        DbContext.VisitorRepository.UpdateVehicleStatusWashInfo(kaisyaCd, vclid, vehicleWashInfoDTO);

                        // 車両作業実績更新
                        DbContext.VisitorRepository.UpdateVehicleWorkJissekiWashInfo(kaisyaCd, vclid, vehicleWashInfoDTO.cdYoyaku, vehicleWashInfoDTO.noWorkact, vehicleWashInfoDTO);
                    }

                    // 来店目的が、洗車(20)、洗車(内装清掃)(21)の場合、
                    // 来店目的が、サービス(10)、サービス飛込(40)かつ予約IDが無いの場合
                    if (((raitenInfo.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH ||
                         raitenInfo.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.CLEANING) ||
                        ((raitenInfo.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE ||
                         raitenInfo.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT) &&
                         vehicleWashInfoDTO.cdYoyaku == null)) &&
                        raitenInfo.cdUketukeStatus == L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE)
                    {
                        // 無料洗車予約 + 待ち時間取得API実行
                        ServiceContext.VehicleWash.SetFreeReservWash(kaisyaCd, tenpoCd, rttCd, vclid);

                        // 予約情報再取得
                        Log.Trace(string.Format("GetCarWashReservation 2nd Begin. kaisyaCd:{0}, vclCd:{1}", kaisyaCd, vclid));
                        vehicleWashInfoDTO = DbContext.VisitorRepository.GetCarWashReservation(kaisyaCd, tenpoCd, rttCd, vclid);
                    }

                    // レコードが存在しない場合は、レコードを作成する
                    if (result == L3Constant.API_CONST.KB_ISPAREA.NO_RECORD)
                    {
                        // 車両ステータステーブル登録
                        DbContext.VisitorRepository.CreateVehicle(kaisyaCd, tenpoCd, rttCd, vclid, "", initWorkStatusCd, vehicleWashInfoDTO);
                    }
                    // レコードが存在し、かつ車両ステータス．駐車エリアコードがNULLである場合、内容を初期値に更新する
                    else if (result == L3Constant.API_CONST.KB_ISPAREA.RECORD_ONLY)
                    {
                        // 車両ステータステーブルを初期値で更新
                        DbContext.VisitorRepository.UpdateVehicleData(kaisyaCd, rttCd, vclid, "", initWorkStatusCd, vehicleWashInfoDTO);
                    }
                    // レコードが存在し、かつ車両ステータス．駐車エリアコードがNULLでない場合、来店通知IDを更新する
                    else
                    {
                        // 車両ステータステーブルの来店通知IDを更新
                        DbContext.VisitorRepository.UpdateVehicleCdRtt(kaisyaCd, rttCd, vclid);
                    }

                }
            }
            Log.Trace(string.Format("SetInitStatus End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;

        }
        #endregion

        /// <summary>
        /// 来店者単位でデータを削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public int DelVisitor(string kaisyaCd, string tenpoCd, decimal rttCd, decimal[] cstmrCd)
        {
            var ret = (int)ErrCode.OK;
            Log.Trace(string.Format("DelVisitor Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}"
                                   , kaisyaCd, tenpoCd, rttCd, cstmrCd));
            var watch = Stopwatch.StartNew();
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            //顧客IDの数だけループ開始
            for (int i = 0; i < cstmrCd.Length; i++)
            {
                DelUpdateVisitor(kaisyaCd, tenpoCd, rttCd, cstmrCd[i]);
            }

            // 顔写真登録を呼び出す
            ret = SetMainChipCustomer(kaisyaCd, tenpoCd, rttCd);

            Log.Trace(string.Format("DelVisitor End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }

        /// <summary>
        /// 来店者_店内情報テーブルを確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public bool GetMainChipStatus(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            Log.Trace(string.Format("GetMainChipStatus Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}"
                                  , kaisyaCd, tenpoCd, rttCd));
            bool ret = this.DbContext.VisitorRepository.GetMainChip(kaisyaCd, tenpoCd, rttCd);
            return ret;
        }

        /// <summary>
        /// メインチップに表示する顧客の顔写真情報を登録する 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public int SetMainChipCustomer(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            Log.Trace(string.Format("SetMainChipCustomer Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}"
                                  , kaisyaCd, tenpoCd, rttCd));
            var watch = Stopwatch.StartNew();
            var ret = (int)ErrCode.OK;
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            //来店客情報取得 
            List<VisitorCustomerInfoDTO> list = GetAllCustomer(rttCd);

            if (list.Count > 0)
            {
                //来店者情報_最少の続柄で顧客IDを更新
                SetNearCustomer(kaisyaCd, tenpoCd, rttCd, list[0].cstmrCd);
            }
            else
            {
                //来店者情報_メインチップ更新
                SetMainCustomer(kaisyaCd, tenpoCd, rttCd);
            }

            Log.Trace(string.Format("SetMainChipCustomer End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }

        /// <summary>
        /// </summary>
        /// 来店者_店内情報テーブル更新
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="tareaCd"></param>
        private void UpdateMainChip(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, string tareaCd)
        {
            var ret = this.DbContext.VisitorRepository.UpdateMainChip(kaisyaCd, tenpoCd, rttCd, cstmrCd, tareaCd);
            if (ret == 0)
                //0件更新はエラー
                throw new ApplicationException("DB Update Err (AC9L30312 UpdateMainChip " +
                                                         " パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                         " tenpoCd:" + tenpoCd +
                                                         " rttCd:" + rttCd.ToString() +
                                                         " cstmrCd:" + cstmrCd.ToString() +
                                                         " tareaCd:" + tareaCd);
        }

        /// <summary>
        /// 顧客ID取得(0件有)
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        private List<VisitorCustomerInfoDTO> GetCustomersList(decimal rttCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetCustomersList");
            var ret = this.DbContext.VisitorRepository.GetCustomersList(rttCd);

            return ret;
        }

        /// <summary>
        /// 同伴者テーブルに新規顧客IDを追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        public void CreateCustomer(string kaisyaCd, string tenpoCd, decimal cstmrCd)
        {
            var ret = this.DbContext.VisitorRepository.CreateVisitor(kaisyaCd, tenpoCd, cstmrCd);
            if (ret == 0)
                //0件登録はエラー
                throw new ApplicationException("DB Insert Err (AC9L30312 CreateCustomer " +
                                                         " パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                         " tenpoCd:" + tenpoCd +
                                                         " cstmrCd:" + cstmrCd.ToString());
        }

        /// <summary>
        /// 来店目的名称変換マスタから店内エリアコード取得(null有)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public string GetTAreaCode(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetTAreaCode");
            var ret = this.DbContext.VisitorRepository.GetTAreaCode(kaisyaCd, tenpoCd, rttCd);

            return ret;
        }

        /// <summary>
        /// 外出のエリアコードを取得(null有)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public string GetOutTAreaCode(string kaisyaCd, string tenpoCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetTAreaCode");
            var ret = this.DbContext.VisitorRepository.GetOutTAreaCode(kaisyaCd, tenpoCd);

            return ret;
        }

        /// <summary>
        /// 来店者削除 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        private void DelUpdateVisitor(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            var ret = this.DbContext.VisitorRepository.UpdateVisitorDel(kaisyaCd, tenpoCd, rttCd, cstmrCd);
        }

        /// <summary>
        /// 来店客情報取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        private List<VisitorCustomerInfoDTO> GetAllCustomer(decimal rttCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetAllCustomer");
            List<VisitorCustomerInfoDTO> getDate = this.DbContext.VisitorRepository.GetCustomerData(rttCd);
            return getDate;
        }

        /// <summary>
        /// 来店者情報_最少の続柄で顧客IDを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        private void SetNearCustomer(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            var ret = this.DbContext.VisitorRepository.UpdateNearCustomer(kaisyaCd, tenpoCd, rttCd, cstmrCd);
            if (ret == 0)
                throw new ApplicationException("DB Update Err (AC9L30312 SetNearCustomer " +
                                                         " パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                         " tenpoCd:" + tenpoCd +
                                                         " rttCd:" + rttCd.ToString() +
                                                         " cstmrCd:" + cstmrCd.ToString());
        }

        /// <summary>
        /// 来店者情報_メインチップ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        private void SetMainCustomer(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            var ret = this.DbContext.VisitorRepository.UpdateMainChipCustomer(kaisyaCd, tenpoCd, rttCd);
            if (ret == 0)
                throw new ApplicationException("DB Update Err (AC9L30312 SetMainCustomer " +
                                                         "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                         " tenpoCd:" + tenpoCd +
                                                         " RttCd:" + rttCd.ToString());
        }

        #region 来店者作成
        /// <summary>
        /// 来店者作成
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public int CreateVisitor(string kaisyaCd, string tenpoCd, decimal[] cstmrCd)
        {
            Log.Trace(string.Format("CreateVisitor Begin. kaisyaCd:{0}, tenpoCd:{1}"
                , kaisyaCd, tenpoCd));
            var watch = Stopwatch.StartNew();

            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            if (cstmrCd == null ||
                cstmrCd.Length <= 0)
                throw new ArgumentException("Argment Err (cstmrCd)");

            //顧客IDの数だけループ開始
            foreach (var cs in cstmrCd)
            {
                // データチェック処理
                SqlTraceLog(LogDiv.SQL_START, "CountCustomer");
                int count = DbContext.VisitorRepository.CountCustomer(kaisyaCd, tenpoCd, cs);
                SqlTraceLog(LogDiv.SQL_END, "CountCustomer");

                // データが存在しない場合
                if (count == 0)
                {
                    // 未登録の顧客IDを同伴者テーブルに追加
                    CreateCustomer(kaisyaCd, tenpoCd, cs);
                }
            }

            Log.Trace(string.Format("CreateVisitor End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return (int)ErrCode.OK;
        }
        #endregion

        #region 来店者登録(初期ステータス登録用プライベート関数)

        /// <summary>
        /// 来店目的コードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public VisitorRaitenInfoDTO GetRaitenInfo(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetMokutekiCode");
            VisitorRaitenInfoDTO ret = this.DbContext.VisitorRepository.GetRaitenInfo(kaisyaCd, tenpoCd, rttCd);

            return ret;
        }

        /// <summary>
        /// 車両の作業ステータスの初期値一覧
        /// </summary>
        private static Dictionary<string, string> _workStatusCd = null;
        private static Dictionary<string, string> WorkStatusCd
        {
            get
            {
                if (_workStatusCd == null)
                {
                    _workStatusCd = new Dictionary<string, string>();
                    // 10: サービス
                    _workStatusCd.Add(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT);
                    // 20: 洗車
                    _workStatusCd.Add(L3Constant.DB_L2.CD_MOKUTEKI.WASH, L3Constant.DB.CD_STTSWORK.WASH_WAIT);
                    // 40: サービス飛込
                    _workStatusCd.Add(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT, L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT);
                    // 21: 洗車(内装清掃)
                    _workStatusCd.Add(L3Constant.DB_L2.CD_MOKUTEKI.CLEANING, L3Constant.DB.CD_STTSWORK.WASH_WAIT);
                }
                return _workStatusCd;
            }
        }

        /// <summary>
        /// 車両の作業ステータスの初期値取得
        /// </summary>
        /// <param name="purposeCode"></param>
        /// <returns></returns>
        private static string GetInitWorkStatus(string purposeCode)
        {
            if (purposeCode != null && WorkStatusCd.ContainsKey(purposeCode))
            {
                return WorkStatusCd[purposeCode];
            }
            else
            {
                return "";
            }
        }

        #endregion

        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string sqlName)
        {
            // 共通メッセージ
            string msg = "機能ID:" + (this.ProgramId == null ? "<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + sqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + sqlName + "]");
                    break;
            }
        }

        #endregion

        #endregion
    }
}
