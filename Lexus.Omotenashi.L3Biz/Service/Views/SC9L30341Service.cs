using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30341Service _SC9L30341 = null;

        public ISC9L30341Service SC9L30341
        {
            get { return _SC9L30341 ?? (_SC9L30341 = BizProxy<ISC9L30341Service>.Create(new SC9L30341Service((L3ServiceContext)this))); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public class SC9L30341Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30341Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30341Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30341";
        #endregion

        #region メンバ変数


        #endregion

        #region 共通処理

        #endregion


        #region メソッド
        /// <summary>
        /// 退店情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public SC9L30341Model GetViewInfo(string cdKaisya, string cdTenpo)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdTenpo)");
            }

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30341_Visitor_DTO> customerList = this.DbContext.SC9L30341.GetAllTenpoOutCustomer(cdKaisya, cdTenpo);

            SC9L30341Model ResultData = new SC9L30341Model();
            ResultData.setParameter(cdKaisya, cdTenpo, customerList);
            ResultData.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 外出客リスト取得(検索)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <returns></returns>
        public SC9L30341Model GetViewInfo(string cdKaisya, string cdTenpo, int target, string word)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdTenpo)");
            }

            //検索条件漢字チェック
            bool isKanji = IsKanji(word);

            if (isKanji == false)
            {
                //検索条件がかな・カナだったとき、ｶﾅに変換する
                word = ConvertKana(word);
            }

            //検索条件
            word = (!string.IsNullOrEmpty(word)) ? "%" + word + "%" : word;

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30341_Visitor_DTO> customerList = this.DbContext.SC9L30341.GetAllTenpoOutCustomer(cdKaisya, cdTenpo, target, word, isKanji);

            SC9L30341Model ResultData = new SC9L30341Model();
            ResultData.setParameter(cdKaisya, cdTenpo, customerList);
            ResultData.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 外出客リスト取得(お客様指定)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <returns></returns>
        public SC9L30341Model GetViewInfo(string cdKaisya, string cdTenpo, int target, string word, decimal rttId, decimal chipNo)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30341:GetViewInfo  cdTenpo)");
            }

            //検索条件漢字チェック
            bool isKanji = IsKanji(word);

            if (isKanji == false)
            {
                //検索条件がかな・カナだったとき、ｶﾅに変換する
                word = ConvertKana(word);
            }

            //検索条件
            word = (!string.IsNullOrEmpty(word)) ? "%" + word + "%" : word;

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30341_Visitor_DTO> customerList = this.DbContext.SC9L30341.GetAllTenpoOutCustomer(cdKaisya, cdTenpo, target, word, rttId, chipNo, isKanji);

            SC9L30341Model ResultData = new SC9L30341Model();
            ResultData.setParameter(cdKaisya, cdTenpo, customerList);
            ResultData.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 洗車No取得処理
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns>洗車Noリスト</returns>
        public List<decimal> GetFreeWash(CommonParameter cp, List<TaitenCustomer> tList)
        {
            List<decimal> rttList = new List<decimal>();

            foreach (TaitenCustomer item in tList)
            {
                rttList.Add(item.CdRtt);
            }

            var dto = DbContext.Visitor.GetFreeWash(cp.cdKaisya, cp.cdTenpo, rttList);

            List<decimal> ret = new List<decimal>();
            if (dto != null)
            {
                foreach (var item in dto)
                {
                    ret.Add(item.CdRtt);
                }

            }

            return ret;
            
        }

        /// <summary>
        /// 洗車枠キャンセル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <returns></returns>
        public int CancelWash(CommonParameter cp, List<TaitenCustomer> tList)
        {
            int result = 0;
            foreach (TaitenCustomer item in tList)
            {
                var dto = DbContext.Visitor.GetFreeWash(cp.cdKaisya, cp.cdTenpo, item.CdRtt);

                var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
                result = l0context.VehicleWash.SetReservWashCancel(cp.cdKaisya, cp.cdTenpo, dto.CdVcl, dto.DdWashPlan, decimal.ToInt32(dto.NoWash));

                if (result != ReturnCode.SUCCESS)
                {
                    Log.Error(string.Format("洗車枠の解放に失敗  CdVcl:{0} DdWashPlan:{1} NoWash:{2}", dto.CdVcl, dto.DdWashPlan, dto.NoWash));
                    throw new Exception("洗車枠の解放に失敗しました");
                }
            }

            return result;
        }

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="ro">退店登録クラス</param>
        /// <returns>処理結果</returns>
        public int RegistOutside(CommonParameter cp, List<TaitenCustomer> tList)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            foreach (TaitenCustomer item in tList)
            {
                var ro = new RegistOutside();
                ro.RttCd = item.CdRtt;
                ro.ChipNo = item.NoRchip;
                ro.CstmrCd = item.CdCstmr;
                ro.ExistKbn = "1";

                var ret = ServiceContext.visitorTenpoOut.Set(cp, ro);
                if (ret != ReturnCode.SUCCESS)
                {
                    Log.Error(string.Format("退店登録に失敗  RttCd:{0} ChipNo:{1} CstmrCd:{2}", ro.RttCd, ro.ChipNo, ro.CstmrCd));
                    throw new Exception("退店登録に失敗しました");
                }
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 外出戻り客　エリア移動
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="va">外出戻り客情報</param>
        /// <returns>処理結果</returns>
        public int ReturnVisitor(CommonParameter cp, VisitorAreaInfo va)
        {
            CommonKey ck = new CommonKey();
            ck.KaisyaCd = cp.cdKaisya;
            ck.TenpoCd = cp.cdTenpo;

            cp.TraceProgress("MoveVisitorSet");
            var ret = ServiceContext.VisitorAreaSetPosi.Set(ck, va);

            return ret;
        }

        /// <summary>
        /// 応対SC解除
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="ro">退店登録クラス</param>
        /// <returns>処理結果</returns>
        public int SetScOutaiCancel(CommonParameter cp, List<TaitenCustomer> tList)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            foreach (TaitenCustomer item in tList)
            {
                var ret = ServiceContext.scStaff.SetScOutaiCancel(cp, item.CdRtt);

                if (ret != ReturnCode.SUCCESS)
                {
                    Log.Error(string.Format("応対SC解除に失敗  RttCd:{0}", item.CdRtt));
                    throw new Exception("応対SC解除に失敗しました");
                }
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 戻り先フロア取得
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="tAreaCd">戻り先</param>
        /// <returns>処理結果</returns>
        public OutTAreaCode GetReturnTFloorCd(CommonParameter cp, string tAreaCd)
        {
            OutTAreaCode outTenpoData = new OutTAreaCode();

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetReturnTAreaCd"));
            SC9L30341_TENPO_OUT_DTO outTenpoDTO = this.DbContext.SC9L30341.GetReturnTFloorCd(cp.cdKaisya, cp.cdTenpo, tAreaCd);

            outTenpoData.CdTArea = tAreaCd;
            outTenpoData.CdTFloor = outTenpoDTO.CdTFloor;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return outTenpoData;
        }

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetPushNofityNo()
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            Dictionary<string, string> ret = new Dictionary<string, string>();

            //　退店通知
            ret.Add(PushNotify.ID.VISITOR_TENPO_OUT_VISITOR.ToInt32().ToString(), "VISITOR_TENPO_OUT_TAITEN"); 

            // 来店受付
            ret.Add(PushNotify.ID.VISITOR_RECEPTION.ToInt32().ToString(), PushNotify.ID.WASH_STATUS_UPDATE.ToString());

            // 人エリア移動
            ret.Add(PushNotify.ID.VISITOR_TENPO_POSITION.ToInt32().ToString(), PushNotify.ID.WASH_WAIT_TIME_UPDATE.ToString());

            // 作業状況通知
            ret.Add(PushNotify.ID.WORK_STATUS_UPDATE.ToInt32().ToString(), PushNotify.ID.WORK_STATUS_UPDATE.ToString());

            // 洗車待ち
            ret.Add(PushNotify.ID.VISTOR_CARWASH_WAIT.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 洗車中
            ret.Add(PushNotify.ID.VISTOR_CARWASH_START.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 洗車完了
            ret.Add(PushNotify.ID.VISTOR_CARWASH_COMPLETE.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 拭上待ち
            ret.Add(PushNotify.ID.VISTOR_WIPEUP_WAIT.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 拭上中
            ret.Add(PushNotify.ID.VISTOR_WIPEUP_START.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 拭上完了
            ret.Add(PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToInt32().ToString(), PushNotify.ID.VISTOR_WIPEUP_COMPLETE.ToString());

            // 来店目的変更
            ret.Add(PushNotify.ID.CHANGE_PURPOSE.ToInt32().ToString(), PushNotify.ID.CHANGE_PURPOSE.ToString());

            // 受付詳細情報変更
            ret.Add(PushNotify.ID.VISITOR_MODIFY_PERSON.ToInt32().ToString(), PushNotify.ID.VISITOR_MODIFY_PERSON.ToString());

            // 外出エリア変更通知
            ret.Add(PushNotify.ID.TENPO_OUT_UPDATE.ToInt32().ToString(), PushNotify.ID.TENPO_OUT_UPDATE.ToString());

            // メモ変更通知
            ret.Add(PushNotify.ID.MEMO_UPDATE.ToInt32().ToString(), PushNotify.ID.MEMO_UPDATE.ToString());
            
            // 戻時間変更通知
            ret.Add(PushNotify.ID.RETURN_TIME_UPDATE.ToInt32().ToString(), PushNotify.ID.RETURN_TIME_UPDATE.ToString());

            // 来店通知の削除操作
            ret.Add(PushNotify.ID.VISITOR_INCOMING.ToInt32().ToString(), PushNotify.ID.VISITOR_INCOMING.ToString());

            // 非通知設定の解除操作
            ret.Add(PushNotify.ID.VISITOR_NOT_NOTIFY.ToInt32().ToString(), PushNotify.ID.VISITOR_NOT_NOTIFY.ToString());

            // 顔写真紐づけ通知
            ret.Add(PushNotify.ID.FACE_PHOTO_BIND.ToInt32().ToString(), PushNotify.ID.FACE_PHOTO_BIND.ToString());

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// 外出エリアのエリアコード、フロアコード取得
        /// </summary>
        /// <returns></returns>
        public OutTAreaCode GetOutTenpo(CommonParameter cp) 
        {
            OutTAreaCode outTenpoData = new OutTAreaCode();

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetOutTenpo"));
            SC9L30341_TENPO_OUT_DTO outTenpoDTO = this.DbContext.SC9L30341.GetOutTenpo(cp.cdKaisya, cp.cdTenpo);

            outTenpoData.CdTArea = outTenpoDTO.CdTArea;
            outTenpoData.CdTFloor = outTenpoDTO.CdTFloor;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));


            return outTenpoData;
        }

        /// <summary>
        /// 駐車エリアマスタ取得
        /// </summary>
        /// <returns></returns>
        public List<PAreaMasterCode> GetPAreaMaster(CommonParameter cp)
        {
            List<PAreaMasterCode> DispLocData = new List<PAreaMasterCode>();

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetOutTenpo"));

            //List<SC9L30341_PAREA_DTO> outTenpoDTO = null;
            List<SC9L30341_PAREA_DTO> AreaMasterDTO = this.DbContext.SC9L30341.GetPAreaMaster(cp.cdKaisya, cp.cdTenpo);

            if (AreaMasterDTO != null)
            {
                // リクエストの件数だけ結果をセットする
                foreach (SC9L30341_PAREA_DTO info in AreaMasterDTO)
                {
                    DispLocData.Add(new PAreaMasterCode()
                    {
                        CdPArea = info.CdPArea,
                        MjPArea = info.MjPArea,
                    });
                }
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return DispLocData;
        }

        /// <summary>
        /// 検索条件漢字判別
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        private bool IsKanji(string keyword)
        {
            bool isKanji = false;
            //漢字が含まれていないか調べる
            if (System.Text.RegularExpressions.Regex.IsMatch(keyword,
                @"[\p{IsCJKUnifiedIdeographs}" +
                @"\p{IsCJKCompatibilityIdeographs}" +
                @"\p{IsCJKUnifiedIdeographsExtensionA}]|" +
                @"[\uD840-\uD869][\uDC00-\uDFFF]|\uD869[\uDC00-\uDEDF]"))
            {
                isKanji = true;
            }

            return isKanji;
        }

        /// <summary>
        /// 検索条件かな・カナ→ｶﾅ変換
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        private string ConvertKana(string keyword)
        {
            return Microsoft.VisualBasic.Strings.StrConv(keyword, Microsoft.VisualBasic.VbStrConv.Katakana | Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
        }
        #endregion

        #region カギ、駐車エリアコード更新

        /// <summary>
        /// 車両ステータスデータ存在確認
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="vclCd">車両ID</param>
        /// <returns></returns>
        public decimal SelectVehicleData(CommonParameter cp, decimal vclCd)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-SelectVehicleData"));

            decimal ret = this.DbContext.SC9L30341.SelectVehicleData(cp.cdKaisya, cp.cdTenpo, vclCd);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ret;
        }

        /// <summary>
        /// カギ、駐車エリアコード更新
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        public int UpdateVehicleData(CommonParameter cp, decimal rttId, int updateClm, string param)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-UpdateVehicleData"));

            var ret = this.DbContext.SC9L30341.UpdateVehicleData(cp.cdKaisya, cp.cdTenpo, rttId, updateClm, param);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ret;
        }


        /// <summary>
        /// 車両ステータス登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="SetClm">設定対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">設定値</param>
        /// <returns></returns>
        public int InsertVehicleData(CommonParameter cp, decimal vclCd, decimal rttId, int SetClm, string param)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-InsertVehicleData"));

            var ret = this.DbContext.SC9L30341.InsertVehicleData(cp.cdKaisya, cp.cdTenpo, vclCd, rttId, SetClm, param);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ret;
        }


        /// <summary>
        /// 車両ステータス初期化
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        public int ResetVehicleData(CommonParameter cp, decimal vclCd, decimal rttId, int updateClm, string param)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-ResetVehicleData"));

            var ret = this.DbContext.SC9L30341.ReSetVehicleData(cp.cdKaisya, cp.cdTenpo, vclCd, rttId, updateClm, param);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ret;
        }
        #endregion
    }
}
