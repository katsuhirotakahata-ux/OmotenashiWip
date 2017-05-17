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
using Lexus.Omotenashi.L0Biz.Models.Visitor;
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


        #region 初期ステータス登録

        /// <summary>
        /// デフォルトパラメータチェック
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        private string CheckCommonParameter(string kaisyaCd, string tenpoCd)
        {
            string ret = string.Empty;
            if (String.IsNullOrEmpty(kaisyaCd))
                ret = "kaisyaCd";

            if (String.IsNullOrEmpty(tenpoCd))
                ret = "tenpoCd";

            return ret;
        }

        /// <summary>
        /// ステータス初期化処理(詳細画面用)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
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
                    //tareaCd = GetOutTAreaCode(kaisyaCd, tenpoCd);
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

        /// <summary>
        /// ステータス初期化処理(ナンバー通知用)
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        public SetInitStatusResult SetInitStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, decimal? vehicleId, string pAreaCd = null)
        {
            Log.Trace(string.Format("SetInitStatus NumberNotify Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}"
                                   , kaisyaCd, tenpoCd, rttCd, cstmrCd));
            var watch = Stopwatch.StartNew();
            var ret = (int)ErrCode.OK;

            SetInitStatusResult SetinitStatuResult = new SetInitStatusResult();
            SetinitStatuResult.Result = (int)ErrCode.OK;
            
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            //チップ作成店内エリアコードの設定値を取得
            SettingMasterModel setting = this.ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.CHIP_CREATE_AREA);

            //取得設定値チェック
            if (setting == null)
            {
                throw new InvalidOperationException("InvalidOperation Err (AC9L30312  SettingMaster)");
            }
            if (string.IsNullOrEmpty(setting.SettingValue) || string.IsNullOrWhiteSpace(setting.SettingValue))
            {
                throw new InvalidOperationException("InvalidOperation Err (AC9L30312  SettingMaster setting.SettingValue)");
            }

            //チップ作成店内エリアコードのフロアを取得
            TAreaDTO TAreaDTO = this.DbContext.VisitorRepository.GetFloorCode(kaisyaCd, tenpoCd, setting.SettingValue);

            if (!GetMainChipStatus(kaisyaCd, tenpoCd, rttCd))
            {
                //お客様チップ登録APIを呼び出す
                var operationKb = L0Biz.Service.VisitorChipService.OPERATION.CREATE;
                ret = ServiceContext.VisitorChipService.SetVisitorChip(kaisyaCd, tenpoCd, operationKb, rttCd, cstmrCd, setting.SettingValue);
            }
            else
            {
                //既存のメインチップを更新
                UpdateMainChip(kaisyaCd, tenpoCd, rttCd, cstmrCd, setting.SettingValue);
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

            Log.Trace(string.Format("SetInitStatus End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            SetinitStatuResult.resultInitData = new ResultInitData();
            SetinitStatuResult.resultInitData.FloorCd = TAreaDTO != null ? TAreaDTO.cdTFloor : "";
            SetinitStatuResult.resultInitData.AreaCd = setting.SettingValue;
            return SetinitStatuResult;

        }

        /// <summary>
        /// ステータス初期化処理(受付完了用)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="Trigger">1:受付完了、2:詳細画面</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vehicleId">予約ID</param>
        /// <param name="WorkCompDate">null:予約なし、null以外:予約あり</param>
        /// <param name="WorkNo">null:予約なし、null以外:予約あり</param>
        /// <param name="pAreaCd">初期登録エリア</param>
        /// <returns></returns>
        public int SetInitStatusAcceptComp(string kaisyaCd, string tenpoCd
                                         , decimal rttCd, decimal cstmrCd, decimal? vehicleId
                                         , string pAreaCd = null, string WorkCompDate = null, int? WorkNo = null)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("SetInitStatusAcceptComp Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}", kaisyaCd, tenpoCd, rttCd, cstmrCd));
            var ret = (int)ErrCode.OK;

            // 必須項目エラー
            string paramErr = CheckCommonParameter(kaisyaCd, tenpoCd);
            if (string.IsNullOrEmpty(paramErr) == false)
                throw new ArgumentException("Argment Err (" + paramErr + ")");

            //初期店内エリアCDを取得
            string tareaCd = null;
            VisitorRaitenInfoDTO raitenInfo = GetRaitenInfo(kaisyaCd, tenpoCd, rttCd);

            // 外出優先
            if (raitenInfo.kbMatiGaisyutu == L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT)
            {
                //tareaCd = GetOutTAreaCode(kaisyaCd, tenpoCd);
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
            for (int i = 0; i < setCstmr.Count; i++)
            {
                //未登録の顧客IDを同伴者テーブルに追加
                CreateCustomer(kaisyaCd, tenpoCd, setCstmr[i].cstmrCd);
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

            // ナンバー通知時には車両情報は初期化しない
            if (vehicleId != null)
            {
                // 車両ID:0は何も処理をしない
                if (vehicleId == 0)
                    return ret;

                decimal vclid = (decimal)vehicleId;

                // 入出庫区分
                var AzukariDiv = new string[] { "21", "22", "23", "24" };

                // 預かり車両を受け取りに来たか
                if (raitenInfo.cdNyusyukko != null && AzukariDiv.Contains(raitenInfo.cdNyusyukko))
                {
                    // 車両ステータス、車両作業実績、洗車リストの来店通知IDを紐づけ直す
                    ret = ChangeRttVehicle(kaisyaCd, tenpoCd, rttCd, vclid);
                }
                // 新規入庫
                else 
                { 
                    // 受付時来店目的コードごとの車両の作業ステータスの初期値を設定
                    string initWorkStatusCd = GetInitWorkStatus(raitenInfo.cdUmokuteki);
                    if (initWorkStatusCd.Equals("")) 
                    {
                        initWorkStatusCd = L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT;
                    }

                    // 予約ID取得
                    decimal? cdYoyaku = DbContext.VisitorRepository.GetRaitenYoyakuInfo(kaisyaCd, rttCd);

                    // 予約がある時
                    if (cdYoyaku != null && cdYoyaku != 0)
                    {
                        // 当日洗車予約があるか
                        VehicleWashReservDTO plan = this.DbContext.VisitorRepository.GetWashPlanForYoyaku(kaisyaCd, vclid, (decimal)cdYoyaku);
                        plan.cdYoyaku = cdYoyaku;
                        plan.rttId = rttCd;
                        if (plan.ddWashplan != null)
                        {
                            // 洗車情報を紐づける
                            SetLinkVehicleStatus(kaisyaCd, tenpoCd, rttCd, vclid, cdYoyaku, initWorkStatusCd, plan);
                        }
                        else 
                        {
                            // 車両ステータスを初期化
                            ResetVehicleStatus(kaisyaCd, tenpoCd, rttCd, vclid, cdYoyaku, initWorkStatusCd);
                        }
                    }
                    // 予約がない時
                    else 
                    {
                        if (WorkCompDate != null && WorkNo != null)
                        {
                            // 洗車情報を紐づける
                            VehicleWashReservDTO plan = new VehicleWashReservDTO();
                            plan.cdYoyaku = cdYoyaku;
                            plan.rttId = rttCd;
                            plan.ddWashplan = WorkCompDate;
                            plan.noWash = (int)WorkNo;
                            SetLinkVehicleStatus(kaisyaCd, tenpoCd, rttCd, vclid, cdYoyaku, initWorkStatusCd, plan);

                        }
                        else
                        {
                            // 車両ステータスを初期化
                            ResetVehicleStatus(kaisyaCd, tenpoCd, rttCd, vclid, cdYoyaku, initWorkStatusCd);
                        }
                    }
                }
            }

            Log.Trace(string.Format("SetInitStatusAcceptComp End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }

        /// <summary>
        /// ステータス初期化処理(受付完了用：行先指定)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vehicleId">車両ID</param>
        /// <param name="floorCd">移動先フロアコード ※現在未使用 </param>
        /// <param name="pAreaCd">初期駐車エリアコード</param>
        /// <param name="WorkCompDate">洗車計画日</param>
        /// <param name="WorkNo">洗車No</param>
        /// <returns></returns>
        public SetinitStatusAcceptCompResult SetInitStatusAcceptComp(string kaisyaCd, string tenpoCd
                                                                   , decimal rttCd, decimal cstmrCd, decimal? vehicleId, string floorCd, string tAreaCd
                                                                   , string pAreaCd = null, string WorkCompDate = null, int? WorkNo = null)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("SetInitStatusAcceptComp(行先指定) Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}", kaisyaCd, tenpoCd, rttCd, cstmrCd));

            SetinitStatusAcceptCompResult SetinitStatuResult = new SetinitStatusAcceptCompResult();
            SetinitStatuResult.Result = (int)ErrCode.OK;

            // 必須項目エラー
            string paramErr = CheckCommonParameter(kaisyaCd, tenpoCd);
            if (string.IsNullOrEmpty(paramErr) == false)
                throw new ArgumentException("Argment Err (" + paramErr + ")");

            //初期店内エリアCDを取得
            //TAreaDTO TAreaDTO = new TAreaDTO();
            VisitorRaitenInfoDTO raitenInfo = GetRaitenInfo(kaisyaCd, tenpoCd, rttCd);

            //if (!string.IsNullOrEmpty(tAreaCd) && !string.IsNullOrWhiteSpace(tAreaCd))   // 行先の選択が有る場合
            //{
            //    // 行先は指定エリアの入口エリアとする
            //    TAreaDTO = GetEntranceTAreaCode(kaisyaCd, tenpoCd, tAreaCd);
            //}
            //else    // 行先の選択が無い場合
            //{
            //    // 行先は外出中エリアとする
            //    TAreaDTO = GetOutTAreaCode(kaisyaCd, tenpoCd);
            //}

            //if (TAreaDTO != null)
            //{
            string areaCd;
            areaCd = GetMainChipArea(kaisyaCd, tenpoCd, rttCd);
            if (areaCd == null)
                {
                    //チップ作成店内エリアコードの設定値を取得
                    SettingMasterModel setting = this.ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.CHIP_CREATE_AREA);

                    //取得設定値チェック
                    if (setting == null)
                    {
                        throw new InvalidOperationException("InvalidOperation Err (AC9L30312  SettingMaster)");
                    }
                    if (string.IsNullOrEmpty(setting.SettingValue) || string.IsNullOrWhiteSpace(setting.SettingValue))
                    {
                        throw new InvalidOperationException("InvalidOperation Err (AC9L30312  SettingMaster setting.SettingValue)");
                    }

                    areaCd = setting.SettingValue;

                    //お客様チップ登録APIを呼び出す
                    var operationKb = L0Biz.Service.VisitorChipService.OPERATION.CREATE;
                    SetinitStatuResult.Result = ServiceContext.VisitorChipService.SetVisitorChip(kaisyaCd, tenpoCd, operationKb, rttCd, cstmrCd, areaCd);
                }
                else
                {
                    //既存のメインチップを更新
                    UpdateMainChip(kaisyaCd, tenpoCd, rttCd, cstmrCd, null);
                }
            //}
            //else 
            //{
            //    Log.Trace(string.Format("SetInitStatusAcceptComp *** TAreaDTO==null *** elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            //}

            //エリアコードのフロアを取得
            TAreaDTO TAreaDTO = this.DbContext.VisitorRepository.GetFloorCode(kaisyaCd, tenpoCd, areaCd);

            //同伴者ステータステーブルに未登録の顧客IDを取得
            var setCstmr = GetCustomersList(rttCd);
            for (int i = 0; i < setCstmr.Count; i++)
            {
                //未登録の顧客IDを同伴者テーブルに追加
                CreateCustomer(kaisyaCd, tenpoCd, setCstmr[i].cstmrCd);
            }

            SetinitStatuResult.resultDetailData = new ResultDetailData();
            SetinitStatuResult.resultDetailData.FloorCd = TAreaDTO != null ? TAreaDTO.cdTFloor : "";

            // ナンバー通知時には車両情報は初期化しない
            if (vehicleId != null)
            {
                // 車両ID:0は何も処理をしない
                if (vehicleId == 0)
                    return SetinitStatuResult;

                decimal vclid = (decimal)vehicleId;

                // 入出庫区分
                var AzukariDiv = new string[] { "21", "22", "23", "24" };

                // 預かり車両を受け取りに来たか
                if (raitenInfo.cdNyusyukko != null && AzukariDiv.Contains(raitenInfo.cdNyusyukko))
                {
                    // 車両ステータス、車両作業実績、洗車リストの来店通知IDを紐づけ直す
                    SetinitStatuResult.Result = ChangeRttVehicle(kaisyaCd, tenpoCd, rttCd, vclid);
                }
                // 新規入庫
                else
                {
                    // 受付時来店目的コードごとの車両の作業ステータスの初期値を設定
                    string initWorkStatusCd = GetInitWorkStatus(raitenInfo.cdUmokuteki);
                    if (initWorkStatusCd.Equals(""))
                    {
                        initWorkStatusCd = L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT;
                    }

                    // 予約ID取得
                    decimal? cdYoyaku = DbContext.VisitorRepository.GetRaitenYoyakuInfo(kaisyaCd, rttCd);

                    // 受付時の通知ＩＤがあれば
                    if (WorkCompDate != null && WorkNo != null)
                    {
                        // 洗車情報を紐づける
                        VehicleWashReservDTO plan = new VehicleWashReservDTO();
                        plan.cdYoyaku = cdYoyaku;
                        plan.rttId = rttCd;
                        plan.ddWashplan = WorkCompDate;
                        plan.noWash = (int)WorkNo;
                        SetLinkVehicleStatus(kaisyaCd, tenpoCd, rttCd, vclid, cdYoyaku, initWorkStatusCd, plan);

                    }
                    else if (cdYoyaku != null && cdYoyaku != 0)
                    {
                        // 当日洗車予約があるか
                        VehicleWashReservDTO plan = this.DbContext.VisitorRepository.GetWashPlanForYoyaku(kaisyaCd, vclid, (decimal)cdYoyaku);
                        plan.cdYoyaku = cdYoyaku;
                        plan.rttId = rttCd;
                        if (plan.ddWashplan != null)
                        {
                            // 洗車情報を紐づける
                            SetLinkVehicleStatus(kaisyaCd, tenpoCd, rttCd, vclid, cdYoyaku, initWorkStatusCd, plan);
                        }
                        else
                        {
                            // 車両ステータスを初期化
                            ResetVehicleStatus(kaisyaCd, tenpoCd, rttCd, vclid, cdYoyaku, initWorkStatusCd);
                        }
                    }
                    else
                    {
                        // 車両ステータスを初期化
                        ResetVehicleStatus(kaisyaCd, tenpoCd, rttCd, vclid, cdYoyaku, initWorkStatusCd);
                    }
                }
            }

            Log.Trace(string.Format("SetInitStatusAcceptComp End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return SetinitStatuResult;
        }

        /// <summary>
        /// 車両ステータスを初期化する
        /// </summary>
        /// <returns></returns>
        private int ResetVehicleStatus(string kaisyaCd, string TenpoCd, decimal rttId, decimal vclId, decimal? cdYoyaku, string initWorkStatusCd) 
        {
            int result = 0;
            int setCnt = 0;

            // 作業実績番号を取得する
            int nextNoWorkAct = DbContext.VisitorRepository.CountMaxVehicleWorkJisseki(kaisyaCd, (decimal)vclId) + 1;

            // 車両ステータステーブルに当該車両IDのレコードが存在するか確認する
            decimal rttId306T = DbContext.VisitorRepository.IsRttCd(kaisyaCd, vclId);
            VehicleWashReservationDTO data = new VehicleWashReservationDTO();
            data.noWorkact = nextNoWorkAct;
            data.cdYoyaku = (cdYoyaku != null && cdYoyaku != 0 ? cdYoyaku.ToString() : null) ;

            // 車両ステータスを初期化する
            if (rttId306T == L3Constant.API_CONST.KB_ISPAREA.NO_RECORD)
            {
                setCnt = DbContext.VisitorRepository.CreateVehicle(kaisyaCd, TenpoCd, rttId, vclId, null,  data);
            }
            else
            {
                if (rttId306T == rttId) // 受付完了前に外出リストにて既に車両ステータスを更新済みの場合
                {
                    setCnt = DbContext.VisitorRepository.UpdateVehicleDataPart(kaisyaCd, TenpoCd, rttId, vclId, null, data);
                }
                else    // その他
                {
                    setCnt = DbContext.VisitorRepository.UpdateVehicleData(kaisyaCd, TenpoCd, rttId, vclId, null, data);
                }
            }
            if (setCnt == 0) result = 1;

            // 車両実績を登録する
            setCnt = DbContext.VisitorRepository.InsertVehicleWorkJisseki(kaisyaCd, TenpoCd, rttId, vclId, initWorkStatusCd, data);
            if (setCnt == 0) result = 2;

            // 登録失敗していたら例外を飛ばす
            if (result != 0)
            {
                throw new ApplicationException(string.Format("Vehicle Init Error Code:{0} param={kaisya:{1},tempo:{2},rtt:{3},vcl:{4},yoyaku:{5}"
                                                                                          , result, kaisyaCd, TenpoCd, rttId, vclId, cdYoyaku));
            }

            return result;
        }

        /// <summary>
        /// 車両ステータスを初期化/紐づけをする
        /// </summary>
        /// <returns></returns>
        private int SetLinkVehicleStatus(string kaisyaCd, string TenpoCd, decimal rttId, decimal vclId, decimal? cdYoyaku, string initWorkStatusCd, VehicleWashReservDTO plan)
        {
            int result = 0;
            int setCnt = 0;

            // 作業実績番号を取得する
            int nextNoWorkAct = DbContext.VisitorRepository.CountMaxVehicleWorkJisseki(kaisyaCd, (decimal)vclId) + 1;

            // 車両ステータステーブルに当該車両IDのレコードが存在するか確認する
            decimal rttId306T = DbContext.VisitorRepository.IsRttCd(kaisyaCd, vclId);

            VehicleWashReservationDTO data = new VehicleWashReservationDTO();
            data.noWorkact = nextNoWorkAct;
            data.cdYoyaku = (cdYoyaku != null && cdYoyaku != 0 ? cdYoyaku.ToString() : null);
            data.ddWashplan = plan.ddWashplan;
            data.noWash = plan.noWash;

            // 車両ステータスを初期化する
            if (rttId306T == L3Constant.API_CONST.KB_ISPAREA.NO_RECORD)
            {
                setCnt = DbContext.VisitorRepository.CreateVehicle(kaisyaCd, TenpoCd, rttId, vclId, null, data);
            }
            else
            {
                if (rttId306T == rttId) // 受付完了前に外出リストにて既に車両ステータスを更新済みの場合
                {
                    setCnt = DbContext.VisitorRepository.UpdateVehicleDataPart(kaisyaCd, TenpoCd, rttId, vclId, null, data);
                }
                else    // その他
                {
                    setCnt = DbContext.VisitorRepository.UpdateVehicleData(kaisyaCd, TenpoCd, rttId, vclId, null, data);
                }
            }
            if (setCnt == 0) result = 1;

            // 車両実績を登録する
            setCnt = DbContext.VisitorRepository.InsertVehicleWorkJisseki(kaisyaCd, TenpoCd, rttId, vclId, initWorkStatusCd, data);
            if (setCnt == 0) result = 2;

            // 洗車リスト更新
            setCnt = DbContext.VisitorRepository.SetReservID(kaisyaCd, vclId, plan);
            if (setCnt == 0) result = 3;

            // 登録失敗していたら例外を飛ばす
            if (result != 0)
            {
                throw new ApplicationException(string.Format("Vehicle Wash Link Error Code:{0} param=kaisya:{1},tempo:{2},rtt:{3},vcl:{4},yoyaku:{5},plan:{6},noWash:{7}"
                                                                                          , setCnt, kaisyaCd, TenpoCd, rttId, vclId, (cdYoyaku == null ? "<null>" : cdYoyaku.ToString()), plan.ddWashplan, plan.noWash));
            }

            return result;
        }

        /// <summary>
        /// 車両ステータスを初期化/紐づけをする
        /// </summary>
        /// <returns></returns>
        private int ChangeRttVehicle(string kaisyaCd, string tenpoCd, decimal rttId, decimal vclid)
        {
            int cnt = 0, result = 0;

            // 車両ステータス
            TVWL306TDTO dto = this.DbContext.VisitorRepository.GetVehicleStatusInfo(kaisyaCd, vclid);

            // 車両ステータスに紐づけ対象の情報が存在しない場合
            if (dto.rttId == null)
                return result;

            // 車両IDが変わってなかったら何もしない
            if (dto.rttId == rttId)
                return result;

            // 車両ステータスの来店通知IDの紐づけを変更する
            cnt = this.DbContext.VisitorRepository.SetVehicleStatusRttId(kaisyaCd, vclid, (decimal)dto.rttId, rttId);
            if (cnt == 0) result = 1;

            // 車両作業実績の来店通知IDの紐づけを変更する
            cnt = this.DbContext.VisitorRepository.SetVehicleWorkActualRttId(kaisyaCd, vclid, dto.noWorkAct, (decimal)dto.rttId, rttId);
            if (cnt == 0) result = 2;

            // 洗車リストの来店通知IDの紐づけを変更する
            if (dto.ddWashPlan != null && dto.noWash != null)
            {
                cnt = this.DbContext.VisitorRepository.SetVehicleWashPlanRttId(kaisyaCd, vclid, dto.ddWashPlan, (int)dto.noWash, rttId);
                if (cnt == 0) result = 3;
            }

            // 登録失敗していたら例外を飛ばす
            if (result != 0)
            {
                throw new ApplicationException(
                    string.Format("Vehicle Change rtt Error Code:{0} param={kaisya:{1},tempo:{2},befRtt:{3},aftrRtt:{4},vcl:{5},ddWashPlan:{6},noWash:{7}"
                                                            , result, kaisyaCd, tenpoCd, (decimal)dto.rttId, rttId, vclid, GetLogString(dto.ddWashPlan), GetLogString(dto.noWash)));
            }

            return result;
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
        /// 来店者_店内情報テーブルを確認（エリア）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public string GetMainChipArea(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            Log.Trace(string.Format("GetMainChipArea Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}"
                                  , kaisyaCd, tenpoCd, rttCd));
            string ret = this.DbContext.VisitorRepository.GetMainChipArea(kaisyaCd, tenpoCd, rttCd);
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
        public TAreaDTO GetOutTAreaCode(string kaisyaCd, string tenpoCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetTAreaCode");
            TAreaDTO ret = new TAreaDTO();
            ret = this.DbContext.VisitorRepository.GetOutTAreaCode(kaisyaCd, tenpoCd);

            return ret;
        }

        /// <summary>
        /// 入口のエリアコードを取得(null有)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public TAreaDTO GetEntranceTAreaCode(string kaisyaCd, string tenpoCd, string tAreaCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetEntranceTAreaCode");
            TAreaDTO ret = new TAreaDTO();
            ret = this.DbContext.VisitorRepository.GetEntranceTAreaCode(kaisyaCd, tenpoCd, tAreaCd);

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

        #region 外出エリア移動
        /// <summary>
        /// 外出エリア移動
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        public OutAreaModel SetOutArea(CommonParameter cp, decimal rttCd, decimal chipNo)
        {
            Log.Trace(cp.TraceStart(string.Format(" RttCd:{0}, ChipNo:{1}", rttCd, chipNo)));

            // 入力チェック
            IsCommonParameter(cp);

            // 現在の店内エリア情報を取得
            var cTArea = GetCurrentTAreaCode(cp, rttCd, chipNo);
            if (cTArea != null)
            {
                Log.Trace(string.Format("GetCurrentTAreaCode TFloorCd:{0}, TAreaCd:{1}", cTArea.cdTFloor, cTArea.cdTArea));
            }
            else
            {
                Log.Trace("GetCurrentTAreaCode TFloorCd:Null, TAreaCd:Null");
            }

            // 外出のエリアコードを取得
            var oTArea = GetOutTAreaCode(cp.cdKaisya, cp.cdTenpo);
            Log.Trace(string.Format("GetOutTAreaCode TFloorCd:{0} TAreaCd:{1}", oTArea.cdTFloor, oTArea.cdTArea));

            // 店内エリア情報登録APIを実行
            this.ServiceContext.TenpoAreaService.SetTenpoAreaInfo(cp.cdKaisya, cp.cdTenpo, rttCd, chipNo, oTArea.cdTArea, null);

            Log.Trace(cp.TraceEnd());

            // 外出エリア情報クラスを返す
            return new OutAreaModel
            {
                Result = (int)ErrCode.OK,
                RttCd = rttCd,
                ChipNo = chipNo,
                prevTFloorCd = cTArea.cdTFloor,
                prevTAreaCd = cTArea.cdTArea,
                nextTFloorCd = oTArea.cdTFloor,
                nextTAreaCd = oTArea.cdTArea
            };
        }

        #region 入力チェック
        /// <summary>
        /// 共通キークラスの入力チェック
        /// </summary>
        /// <param name="cp"></param>
        private void IsCommonParameter(CommonParameter cp)
        {
            if (cp == null)
            {
                throw new ArgumentException("Argument Exception(AC9L30312) CommonParameter");
            }
            if (string.IsNullOrEmpty(cp.cdKaisya))
            {
                throw new ArgumentException("Argument Exception(AC9L30312) cdKaisya");
            }
            if (string.IsNullOrEmpty(cp.cdTenpo))
            {
                throw new ArgumentException("Argument Exception(AC9L30312) cdTenpo");
            }
        }
        #endregion

        /// <summary>
        /// 現在の店内情報の取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        private TAreaDTO GetCurrentTAreaCode(CommonParameter cp, decimal rttCd, decimal chipNo)
        {
            Log.Trace(cp.TraceProgress());
            return this.DbContext.VisitorRepository.GetCurrentTAreaCode(cp.cdKaisya, cp.cdTenpo, rttCd, chipNo);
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

        /// <summary>
        /// log出力用にデータを変換する
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        private string GetLogString(object val)
        {
            return val != null ? val.ToString() : "null";
        }

        #endregion

        #endregion
    }
}
