using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;



namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30305Service _SC9L30305 = null;

        public ISC9L30305Service SC9L30305
        {
            get { return _SC9L30305 ?? (_SC9L30305 = new SC9L30305Service((L3ServiceContext)this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    public class SC9L30305Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30305Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30305Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion


        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30305";

        /// <summary>
        /// 
        /// </summary>
        //public static readonly string TAITEN = L3Constant.DB.KB_ZAITEN.STAY;

        #endregion


        #region メソッド

        /// <summary>
        /// 退店情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public SC9L30305Model GetViewInfo(string cdKaisya, string cdTenpo)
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
            List<SC9L30305_Visitor_DTO> customerList = this.DbContext.ISC9L30305.GetAllClosedCustomer(cdKaisya, cdTenpo);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));

            // 顔写真リストを取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetImgList"));
            List<SC9L30305_VisitorImg_DTO> customerImgList = this.DbContext.ISC9L30305.GetAllCustomerImgList(cdKaisya, cdTenpo);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetImgList"));

            SC9L30305Model ResultData = new SC9L30305Model();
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
            var ret = ServiceContext.visitorTenpoOut.Set(ck, ro);
            if (ret == ReturnCode.SUCCESS)
            {
                ServiceContext.L3PushNotify.SendNotifyVisitorTenpoOutCancel(FUNC_ID, ck, ro.RttCd, ro.ExistKbn);
                return ReturnCode.SUCCESS;
            }
            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck">Commonkey</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="param">ハッシュパラメータ</param>
        /// <returns></returns>
        private int PushData(L0ServiceContext context, CommonKey ck, string tutiCd, Dictionary<string, string> param)
        {
            try
            {
                context.GeneralPurposeNotification.Notify(ck.KaisyaCd, ck.TenpoCd, tutiCd, param);
                return ReturnCode.SUCCESS;
            }
            catch (ArgumentException)
            {
                Log.Error(LogUtil.CraetePushFailErrMsg(FUNC_ID, UserId));
                return ReturnCode.ERR_SEQUENCE;
            }
            catch (InvalidOperationException)
            {
                Log.Error(LogUtil.CraetePushFailErrMsg(FUNC_ID, UserId));
                return ReturnCode.ERR_SEQUENCE;
            }
            catch (ApplicationException)
            {
                Log.Error(LogUtil.CraetePushFailErrMsg(FUNC_ID, UserId));
                return ReturnCode.ERR_SEQUENCE;
            }
            catch (Exception)
            {
                Log.Error(LogUtil.CraetePushFailErrMsg(FUNC_ID, UserId));
                return ReturnCode.ERR_SEQUENCE;
            }
        }



        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetPushNofityNo()
        {
            Dictionary<string, string> ret = new Dictionary<string, string>();

            ret.Add(((int)PushNotify.ID.VISITOR_TENPO_OUT_TAITEN).ToString(), "VISITOR_TENPO_OUT_TAITEN"); //To:退店リスト[SC9L30305] 4190

            return ret;
        }


        #endregion
    }
}
