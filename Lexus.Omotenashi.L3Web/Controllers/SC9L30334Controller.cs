using System;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30334Controller : BaseController<SC9L30334Model>
    {

        private const string FUNC_ID = "SC9L30334";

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
        private readonly string TAB_TAITEN = "04";

        //キャンセルフラグ(0:退店、1:退店キャンセル)
        private readonly string TAITEN = "0";
        private readonly string TAITEN_CANCEL = "1";

        #endregion

        private CommonKey _ck = null;
        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CommonKey
        {
            get
            {
                if (_ck == null)
                {
                    _ck = new CommonKey();
                    _ck.KaisyaCd = UserInfo.CdKaisya;
                    _ck.TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ');
                }
                return _ck;
            }
        }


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
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonParam.cdKaisya, CommonParam.cdTenpo));

            try
            {
                // アプリケーションパス
                ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                    Request.ApplicationPath.TrimEnd('/');

                // 会社コード、店舗コード取得
                ViewBag.CdKaisya = CommonParam.cdKaisya;
                ViewBag.CdTenpo = CommonParam.cdTenpo;

                // エラーメッセージ
                ViewBag.ErrMsg = Message[Msg.MSG30305001];

                // タブ  ↓↓↓↓このあたりが処理不要になる予定らしい
                ViewBag.SC9L30336Model = Context.SC9L30333.GetTabMaster(CommonParam);
                foreach (var t in ViewBag.SC9L30336Model.Tabs)
                {
                    // 退店タブをアクティブ
                    if (this.TAB_TAITEN == t.Id)
                    {
                        t.IsActive = true;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonParam.cdKaisya, CommonParam.cdTenpo));
            return View();
        }

        /// <summary>
        /// 退店客リストデータ取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetClosedCustomerData()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonParam.cdKaisya, CommonParam.cdTenpo));

            var ret = new SC9L30334Model();

            try
            {
                ret = this.Context.SC9L30334.GetViewInfo(CommonParam.cdKaisya, CommonParam.cdTenpo);
                return PartialView("_CustomerList", ret);
            }
            catch (ArgumentException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            catch (ApplicationException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonParam.cdKaisya, CommonParam.cdTenpo));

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
           //LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonParam.cdKaisya, CommonParam.cdTenpo, id, chipNo);
            Log.Trace(CommonParam.TraceStart("RegistInside"));

            var outsideInfo = new RegistOutside();
            outsideInfo.RttCd = Decimal.Parse(id);
            outsideInfo.ExistKbn = VisitorTenpoOutService.KB_TAITEN.CANCEL;
            outsideInfo.ChipNo = Decimal.Parse(chipNo);
            outsideInfo.CstmrCd = Decimal.Parse(cstmrId);

            var ret = ReturnCode.SUCCESS;
            try
            {
                // トランザクション処理の開始
                this.Context.Start();

                // 退店取消
                ret = this.Context.SC9L30334.RegistOutside(CommonKey, outsideInfo);
                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, Context.UserId, "TenpoOut Cancel parms[rtt:" + id + " chipNo:" + chipNo + " cstmr:" + cstmrId + "]"));
                CommonParam.TraceProgress("RegistInside");

                // 顧客情報更新通知
                var l0context = new L0ServiceContext(FUNC_ID, Context);
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(CommonParam.cdKaisya, CommonParam.cdTenpo, decimal.Parse(id), true);

                // 退店キャンセル登録
                l0context.NotifyVisitInfomationService.Leave(decimal.Parse(id), null, TAITEN_CANCEL);

                // コミット
                this.Context.Success();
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
            LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonParam.cdKaisya, CommonParam.cdTenpo, id, chipNo);
            return Json(ret);
        }

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetPushNofityNo()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, FUNC_ID));
            var ret = this.Context.SC9L30334.GetPushNofityNo();
            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, FUNC_ID));

            return Json(ret, JsonRequestBehavior.AllowGet);
        }
    }
}
