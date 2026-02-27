using System;
using System.Globalization;
using System.Reflection;
using System.Web.Mvc;
using System.Web.UI;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30334Controller : BaseController<SC9L30334Model>
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30334Controller()
            : base(new SC9L30334Model())
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30334";

        /// <summary>
        /// 定義値
        /// </summary>

        #endregion

        private CommonParameter _cp = null;
        private CommonParameter CommonParam
        {
            get
            {
                if (_cp == null)
                {
                    _cp = new CommonParameter(FUNC_ID, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
                }
                return _cp;
            }
        }

        //
        // GET: /SC9L30334/
        public ActionResult Index()
        {
            Log.Trace(CommonParam.TraceStart("Index"));

            var model = new SC9L30334Model();

            try
            {
                // アプリケーションパス
                ViewBag.BaseUrl = "https://" + Request.Url.Authority +
                    Request.ApplicationPath.TrimEnd('/');

                // リクエストパラメータより表示対象日を取得
                string displayDate = Request["displayDate"];

                if (string.IsNullOrEmpty(displayDate))
                {
                    // パラメータ未設定時
                    // 表示対象日を本日とする。
                    this.Model.DtDisplay = DateTime.Now.ToString("yyyy/MM/dd");
                }
                else
                {
                    this.Model.DtDisplay = displayDate;
                }

                // 会社コード、店舗コード取得
                ViewBag.HanbaitenCd = UserInfo.CdHanbaiten;
                ViewBag.CdKaisya = CommonParam.cdKaisya;
                ViewBag.CdTenpo = CommonParam.cdTenpo;

                // 各種設定値取得
                this.Model.CalendarNotSelectDate = GetSetteingMasterValue(L0Constant.TVWL003MConst.L3.CdGmBlock,
                       L0Constant.TVWL003MConst.L3.CalendarNotSelectDate.CdSetting, "30");

                // メッセージマスタからメッセージを取得
                this.Model.GyakutenMessage = Message[Msg.MSG30334001];

                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                var data = l0Context.GetRiyouHanbaitenMasterService.GetConfigValue("MJ_COMMONSVNAME");
                ViewBag.commonSvName = data["MJ_COMMONSVNAME"].ToString();

            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(CommonParam.TraceEnd());
            return View(this.Model);
        }

        /// <summary>
        /// 退店客リストデータ取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetClosedCustomerData(string sortTarget, string order, string dateFrom, string dateTo, int page)
        {
            Log.Trace(CommonParam.TraceStart("GetClosedCustomerData"));

            var ret = new SC9L30334Model();

            try
            {
                Log.Trace(CommonParam.TraceProgress("GetViewInfo"));

                DateTime stDate;
                DateTime.TryParseExact(dateFrom, "yyyy/MM/dd", null, DateTimeStyles.None, out stDate);

                // 取得終了日付
                DateTime edDate;
                DateTime.TryParseExact(dateTo, "yyyy/MM/dd", null, DateTimeStyles.None, out edDate);
                edDate = new DateTime(edDate.Year, edDate.Month, edDate.Day, 23, 59, 59);

                ret = this.Context.SC9L30334.GetViewInfo(CommonParam.cdKaisya, CommonParam.cdTenpo, sortTarget, order, stDate, edDate, page);
                return PartialView("_CustomerList", ret);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(CommonParam.TraceEnd());

            return null;
        }

        /// <summary>
        /// 退店客リストデータ検索取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetSearchClosedCustomerData(string sortTarget, string order, int searchTarget, string word, string dateFrom, string dateTo, int page)
        {
            Log.Trace(CommonParam.TraceStart("GetSearchClosedCustomerData"));

            var ret = new SC9L30334Model();

            try
            {

                DateTime stDate;
                DateTime.TryParseExact(dateFrom, "yyyy/MM/dd", null, DateTimeStyles.None, out stDate);

                // 取得終了日付
                DateTime edDate;
                DateTime.TryParseExact(dateTo, "yyyy/MM/dd", null, DateTimeStyles.None, out edDate);
                edDate = new DateTime(edDate.Year, edDate.Month, edDate.Day, 23, 59, 59);

                Log.Trace(CommonParam.TraceProgress("GetSearchViewInfo"));
                ret = this.Context.SC9L30334.GetViewInfo(CommonParam.cdKaisya, CommonParam.cdTenpo, sortTarget, order, searchTarget, word, stDate, edDate, page);
                return PartialView("_CustomerList", ret);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(CommonParam.TraceEnd());

            return null;
        }

        /// <summary>
        /// 退店客リストデータ検索取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetAssignClosedCustomerData(string sortTarget, string order, int searchTarget, string word, decimal rttId, decimal chipNo, int page)
        {
            Log.Trace(CommonParam.TraceStart("GetSearchClosedCustomerData"));

            var ret = new SC9L30334Model();

            try
            {

                // 取得開始日付（今日の 00:00:00）
                DateTime stDate = DateTime.Today;
                // 取得終了日付（今日の 23:59:59）
                DateTime edDate = new DateTime(stDate.Year, stDate.Month, stDate.Day, 23, 59, 59);


                Log.Trace(CommonParam.TraceProgress("GetSearchViewInfo"));
                DateTime today = DateTime.Today;
                ret = this.Context.SC9L30334.GetViewInfo(CommonParam.cdKaisya, CommonParam.cdTenpo, sortTarget, order, searchTarget, word, rttId, chipNo, stDate, edDate, page);
                return PartialView("_CustomerList", ret);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(CommonParam.TraceEnd());

            return null;
        }


        /// <summary>
        /// 退店キャンセル
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistInside(string id, string chipNo, string cstmrId)
        {
            Log.Trace(CommonParam.TraceStart("RegistInside"));

            var outsideInfo = new RegistOutside();
            outsideInfo.RttCd = Decimal.Parse(id);
            outsideInfo.ExistKbn = VisitorTenpoOutService.KB_TAITEN.CANCEL;
            outsideInfo.ChipNo = Decimal.Parse(chipNo);
            outsideInfo.CstmrCd = Decimal.Parse(cstmrId);

            var ret = ReturnCode.SUCCESS;
            try
            {
                var l0context = new L0ServiceContext(FUNC_ID, Context);

                // トランザクション処理の開始
                this.Context.Start();

                // 退店取消
                Log.Trace(CommonParam.TraceProgress("RegistOutside"));
                ret = this.Context.SC9L30334.RegistOutside(CommonParam, outsideInfo);
                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, Context.UserId, "TenpoOut Cancel parms[rtt:" + id + " chipNo:" + chipNo + " cstmr:" + cstmrId + "]"));

                // 退店キャンセル登録
                Log.Trace(CommonParam.TraceProgress("Leave"));
                l0context.NotifyVisitInfomationService.Leave(decimal.Parse(id), null, PgConst.UketsukeTaitenCancel.TAITEN_CANCEL);

                // 待ち外出区分を元に戻す
                l0context.NotifyVisitInfomationService.UpdateMatiGaisyutu(decimal.Parse(id), "1", "", "");

                // コミット
                this.Context.Success();

                // 退店通知
                L3ServiceContext cont = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                cont.L3PushNotify.SendNotifyVisitorTenpoOutCancel(FUNC_ID, CommonParam, Decimal.Parse(id), Decimal.Parse(chipNo), outsideInfo.ExistKbn);

                // 顧客情報更新通知
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(CommonParam.cdKaisya, CommonParam.cdTenpo, decimal.Parse(id), true);

                // ReservationBoard_Push
                l0context.SendNotifyUpdateReservationInfo.LeaveCancel(CommonParam.cdKaisya, CommonParam.cdTenpo);

            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }

            Log.Trace(CommonParam.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetPushNofityNo()
        {
            Log.Trace(CommonParam.TraceStart("GetPushNofityNo"));

            Log.Trace(CommonParam.TraceProgress("GetPushNofityNo"));
            var ret = this.Context.SC9L30334.GetPushNofityNo();

            Log.Trace(CommonParam.TraceEnd());

            return Json(ret, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string cdGmBlock, string cdSetting, string defaultValue)
        {
            var l0SvcCon = new L0ServiceContext(FUNC_ID);
            var settingData = l0SvcCon.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdGmBlock, cdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK={1}, CD_SETTING={2}]",
                    MethodBase.GetCurrentMethod().Name, cdGmBlock, cdSetting));

                return defaultValue;
            }

            return settingData.SettingValue.Trim();
        }
    }
}
