using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;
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


        /// <summary>
        /// 通知ID定義
        /// </summary>
        public static class PushNotificationID
        {
            /// <summary>
            /// 駐車エリア管理へ通知
            /// </summary>
            public const string PARKING = "4110";
            /// <summary>
            /// お客様行先管理へ通知
            /// </summary>
            public const string CUSTOMER = "4120";
            /// <summary>
            /// 退店リストへ通知
            /// </summary>
            public const string OUTSIDE = "4130";
        }

        #endregion


        #region メソッド

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<SC9L30305Model> GetViewInfo(string cdKaisya, string cdTenpo)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (Util.IsNullOrEmpty(cdKaisya, true) ||
                Util.IsNullOrEmpty(cdTenpo, true))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG));
                return new List<SC9L30305Model>();
            }

            //var ResultData = new SC9L30305Model();
            List<SC9L30305Model> ResultData = new List<SC9L30305Model>();
            try
            {
                // 顧客・車両Noを検索
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
                DataTable dt = this.DbContext.ISC9L30305.GetAllClosedCustomer(cdKaisya, cdTenpo);
                Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));

                // DataTableから詰め替える
                if (dt.Rows.Count >= 1)
                {
                    //Util.SetDTOValueFromDataTable(ResultData, dt);
                    CommonUtil.SetDTOListValueFromDataTable(ResultData, dt);
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
                return new List<SC9L30305Model>();
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck">共通Commonkey</param>
        /// <param name="cdRtt">通知ID</param>
        /// <param name="panousya">納車時駐車エリアコード [直前の駐車エリアコード]</param>
        /// <returns></returns>
        public int PushVisitor(CommonKey ck, string cdRtt, string panousya)
        {
            int ret = 0;
            var context = new L0ServiceContext("SC9L30305");
            var param = new Dictionary<string, string>();
            param[PushNotify.KAISYA_CD] = ck.KaisyaCd;
            param[PushNotify.TENPO_CD] = ck.TenpoCd;
            param[PushNotify.RTT_CD] = cdRtt;
            param[PushNotify.VISITOR_ZAITEN_KB] = 
            param[PushNotify.DELIVERY_PARKING_AREA] = panousya;


            //3042
            //ret = this.PushData(context, ck, ((int)PushNotify.ID.TENPO_OUT_CANCEL_CUSTOMER).ToString(), param);

            //To:お客様行先管理[SC9L30302] 4120
            ret = this.PushData(context, ck, ((int)PushNotify.ID.VISITOR_TENPO_OUT_VISITOR).ToString(), param);
            if (ret != ReturnCode.SUCCESS) return ret;

            //To:退店リスト[SC9L30305] 4190
            ret = this.PushData(context, ck, ((int)PushNotify.ID.VISITOR_TENPO_OUT_TAITEN).ToString(), param);
            if (ret != ReturnCode.SUCCESS) return ret;

            //To:来店表示(管理モニター)[SC9L20115] 2250
            ret = this.PushData(context, ck, ((int)PushNotify.ID.VISITOR_TENPO_OUT_CANCEL_RAITEN).ToString(), param);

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

            //ret.Add(((int)PushNotify.ID.NOSYA_REGISTER_PARKING).ToString(), "NOSYA_REGISTER_PARKING");  //3035
            //ret.Add(((int)PushNotify.ID.NOSYA_REGISTER_CUSTOMER).ToString(), "NOSYA_REGISTER_CUSTOMER");    //3036
            //ret.Add(((int)PushNotify.ID.NOSYA_CANCEL_PARKING).ToString(), "NOSYA_CANCEL_PARKING");    //3037
            //ret.Add(((int)PushNotify.ID.NOSYA_CANCEL_CUSTOMER).ToString(), "NOSYA_CANCEL_CUSTOMER");    //3038
            //ret.Add(((int)PushNotify.ID.TENPO_OUT_REGISTER_PARKING).ToString(), "TENPO_OUT_REGISTER_PARKING");    //3039
            //ret.Add(((int)PushNotify.ID.TENPO_OUT_REGISTER_CUSTOMER).ToString(), "TENPO_OUT_REGISTER_CUSTOMER");    //3040
            //ret.Add(((int)PushNotify.ID.TENPO_OUT_CANCEL_PARKING).ToString(), "TENPO_OUT_CANCEL_PARKING");    //3041
            //ret.Add(((int)PushNotify.ID.TENPO_OUT_CANCEL_CUSTOMER).ToString(), "TENPO_OUT_CANCEL_CUSTOMER");    //3042
            return ret;
        }


        #endregion
    }
}
