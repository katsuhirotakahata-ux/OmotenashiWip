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
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30334;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30334Service _SC9L30334 = null;

        public ISC9L30334Service SC9L30334
        {
            get { return _SC9L30334 ?? (_SC9L30334 = new SC9L30334Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public class SC9L30334Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30334Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30334Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30334";
        #endregion

        #region メンバ変数


        #endregion

        #region 共通処理
        /// <summary>
        /// 共通パラメータのチェック
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        private void IsParameter(CommonKey cmnkey)
        {
            // 会社コード
            if (Util.IsNullOrEmpty(cmnkey.KaisyaCd, true))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // 店舗コード
            if (Util.IsNullOrEmpty(cmnkey.TenpoCd, true))
                throw new ArgumentException("Argment Err (tenpoCd)");
        }
        #endregion


        #region メソッド

        /// <summary>
        /// 飲み物マスタを取得する(表示用)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>表示飲み物マスタリスト</returns>
        public L30313_DrinkData_noda GetTeicyaMasterDisp_noda(CommonKey cmnkey)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 表示用の飲み物マスタを取得する
            L30313_DrinkData_noda drinkList = GetTeicyaMaster_noda(cmnkey, false);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return drinkList;
        }

        /// <summary>
        /// 飲み物マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>表示飲み物マスタリスト</returns>
        private L30313_DrinkData_noda GetTeicyaMaster_noda(CommonKey cmnkey, bool scopeAll)
        {
            // 必須項目の確認
            IsParameter(cmnkey);

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, "GetTeicyaMaster", (scopeAll == true ? "All" : "Part")));
            //List<SC9L30334_DTO> List = this.DbContext.SC9L30313.GetTeicyaMaster(cmnkey.KaisyaCd, cmnkey.TenpoCd, scopeAll);
            List<SC9L30313_DTO> List = this.DbContext.SC9L30313.GetTeicyaMaster(cmnkey.KaisyaCd, cmnkey.TenpoCd, scopeAll);

            // データをモデル詰め替える
            L30313_DrinkData_noda drinkList = new L30313_DrinkData_noda();
            drinkList.SetRepository(List);

            return drinkList;
        }


        /// <summary>
        /// 退店情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public SC9L30334Model GetViewInfo(string cdKaisya, string cdTenpo)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30305:GetViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30305:GetViewInfo  cdTenpo)");
            }

            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30334_Visitor_DTO> customerList = this.DbContext.SC9L30334.GetAllClosedCustomer(cdKaisya, cdTenpo);


            //// 顔写真リストを取得
            //Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetImgList"));
            //List<SC9L30334_VisitorImg_DTO> customerImgList = this.DbContext.ISC9L30305.GetAllCustomerImgList(cdKaisya, cdTenpo);
            List<SC9L30334_VisitorImg_DTO> customerImgList = new List<SC9L30334_VisitorImg_DTO>();

            SC9L30334Model ResultData = new SC9L30334Model();
            ResultData.setParameter(cdKaisya, cdTenpo, customerList, customerImgList);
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
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetPushNofityNo()
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            Dictionary<string, string> ret = new Dictionary<string, string>();

            ret.Add(PushNotify.ID.VISITOR_TENPO_OUT_TAITEN.ToInt32().ToString(), "VISITOR_TENPO_OUT_TAITEN"); //To:退店リスト[SC9L30305] 4190
            ret.Add(PushNotify.ID.WASH_STATUS_UPDATE.ToInt32().ToString(), PushNotify.ID.WASH_STATUS_UPDATE.ToString());
            ret.Add(PushNotify.ID.WASH_WAIT_TIME_UPDATE.ToInt32().ToString(), PushNotify.ID.WASH_WAIT_TIME_UPDATE.ToString());
            ret.Add(PushNotify.ID.WORK_STATUS_UPDATE.ToInt32().ToString(), PushNotify.ID.WORK_STATUS_UPDATE.ToString());
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        #endregion
    }
}
