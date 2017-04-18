using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30341Service _SC9L30341 = null;

        public ISC9L30341Service SC9L30341
        {
            get { return _SC9L30341 ?? (_SC9L30341 = new SC9L30341Service((L3ServiceContext)this)); }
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
            List<SC9L30341_Visitor_DTO> customerList = this.DbContext.SC9L30341.GetAllClosedCustomer(cdKaisya, cdTenpo);

#if true    //test
            SC9L30341_Visitor_DTO testData = new SC9L30341_Visitor_DTO();

            testData.CdRtt = 123;
            testData.NoRchip = 1;
            testData.CdCstmr = 100;
            testData.DtUketsike = DateTime.Now;
            testData.KbOnaji = "1";
            testData.KnOkyakuse = "ﾉﾀﾞ";
            testData.KnOkyakume = "ﾋﾛｱｷ";
            testData.KjOkyaku = "野田 浩晶";
            testData.KnSiyosei = "ﾉﾀﾞ";
            testData.KnSiyomei = "ﾋﾛｱｷ";
            testData.KjSiyo = "野田浩晶";
            testData.FgNew = "0";
            testData.KjTanscmei = "齋藤";
            testData.MjSyasyu = "LS";
            testData.MjColor = "白";
            testData.KjRikusim = "名古屋";
            testData.KbnNouSyasyu = "530";
            testData.CdNoGyotai = "ｱ";
            testData.NoNoseiri = "0809";
            testData.MjUmokuteki = "車検";
            testData.DdTaiten = DateTime.Now;

            customerList.Add(testData);
#endif

            SC9L30341Model ResultData = new SC9L30341Model();
            ResultData.setParameter(cdKaisya, cdTenpo, customerList);
            ResultData.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="ro">退店登録クラス</param>
        /// <returns>処理結果</returns>
        public int RegistOutside(CommonKey ck, RegistOutside ro)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            var ret = ServiceContext.visitorTenpoOut.Set(ck, ro);
            if (ret == ReturnCode.SUCCESS)
            {
                ServiceContext.L3PushNotify.SendNotifyVisitorTenpoOutCancel(FUNC_ID, ck, ro.RttCd, ro.CstmrCd, ro.ExistKbn);
                return ReturnCode.SUCCESS;
            }
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="ro">退店登録クラス</param>
        /// <returns>処理結果</returns>
        public int RegistOutside(CommonParameter cp, RegistOutside ro)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            var ret = ServiceContext.visitorTenpoOut.Set(cp, ro);
            if (ret == ReturnCode.SUCCESS)
            {
                return ReturnCode.SUCCESS;
            }
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetPushNofityNo()
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            Dictionary<string, string> ret = new Dictionary<string, string>();

            ret.Add(PushNotify.ID.VISITOR_TENPO_OUT_TAITEN.ToInt32().ToString(), "VISITOR_TENPO_OUT_TAITEN"); //To:退店リスト[SC9L30341] 4190
            ret.Add(PushNotify.ID.WASH_STATUS_UPDATE.ToInt32().ToString(), PushNotify.ID.WASH_STATUS_UPDATE.ToString());
            ret.Add(PushNotify.ID.WASH_WAIT_TIME_UPDATE.ToInt32().ToString(), PushNotify.ID.WASH_WAIT_TIME_UPDATE.ToString());
            ret.Add(PushNotify.ID.WORK_STATUS_UPDATE.ToInt32().ToString(), PushNotify.ID.WORK_STATUS_UPDATE.ToString());
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        #endregion
    }
}
