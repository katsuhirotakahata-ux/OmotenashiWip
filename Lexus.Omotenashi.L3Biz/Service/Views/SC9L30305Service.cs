using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;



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
        /// 退店時の車両の処理
        /// </summary>
        public enum TaitenNousya
        {
            None = 0,           // 何も処理しない
            Do = 1              // 自動納車
        }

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

            // 顔写真リストを取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetImgList"));
            List<SC9L30305_VisitorImg_DTO> customerImgList = this.DbContext.ISC9L30305.GetAllCustomerImgList(cdKaisya, cdTenpo);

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

        /// <summary>
        /// 納車ポップアップを表示するか判定する
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public int GetVehicleNousyaStatus(CommonKey ck, decimal rtt, decimal? vcl)
        {
            // 車両IDがnullであればポップアップを表示しない
            if (vcl == null)
            {
                return (int)TaitenNousya.None;
            }

            // 車両ステータスを取得する
            SC9L30305_vehicleDeliveryInfo_DTO dto = this.DbContext.ISC9L30305.GetVehicleNousyaStatus(ck.KaisyaCd, rtt, (decimal)vcl);

            // 対象車両がなし、未納車
            if (dto.cdVcl == null || dto.dtDelivery == null)
            {
                return (int)TaitenNousya.None;
            }

            // 当日納車
            DateTime delivry = (DateTime)dto.dtDelivery;
            if (DateTime.Now.ToString("yyyyMMdd") == delivry.ToString("yyyyMMdd"))
            {
                return (int)TaitenNousya.Do;
            }
            else
            {
                return (int)TaitenNousya.None;
            }
        }

        #endregion
    }
}
