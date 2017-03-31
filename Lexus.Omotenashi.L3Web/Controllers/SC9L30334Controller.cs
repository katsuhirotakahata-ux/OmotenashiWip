<<<<<<< HEAD
﻿using System;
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
        private readonly string TAB_TAITEN = "04";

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

            try
            {
                // アプリケーションパス
                ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                    Request.ApplicationPath.TrimEnd('/');

                // 会社コード、店舗コード取得
                ViewBag.CdKaisya = CommonParam.cdKaisya;
                ViewBag.CdTenpo = CommonParam.cdTenpo;

                // エラーメッセージ
                ViewBag.ErrMsg = Message[Msg.MSG30303341];

                // タブ生成処理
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

            Log.Trace(CommonParam.TraceEnd());
            return View();
        }

        /// <summary>
        /// 退店客リストデータ取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetClosedCustomerData()
        {
            Log.Trace(CommonParam.TraceStart("GetClosedCustomerData"));

            var ret = new SC9L30334Model();

            try
            {
                Log.Trace(CommonParam.TraceProgress("GetViewInfo"));
                ret = this.Context.SC9L30334.GetViewInfo(CommonParam.cdKaisya, CommonParam.cdTenpo);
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
                l0context.NotifyVisitInfomationService.Leave(decimal.Parse(id), null, PgConst.UketsukeTaitenCalcel.TAITEN_CANCEL);

                // コミット
                this.Context.Success();

                // 退店通知
                L3ServiceContext cont = new L3ServiceContext(FUNC_ID);
                cont.L3PushNotify.SendNotifyVisitorTenpoOutCancel(FUNC_ID, CommonParam, Decimal.Parse(id), Decimal.Parse(chipNo), outsideInfo.ExistKbn);

                // 顧客情報更新通知
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(CommonParam.cdKaisya, CommonParam.cdTenpo, decimal.Parse(id), true);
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
    }
}
=======
﻿using System;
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
        private readonly string TAB_TAITEN = "04";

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

            try
            {
                // アプリケーションパス
                ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                    Request.ApplicationPath.TrimEnd('/');

                // 会社コード、店舗コード取得
                ViewBag.CdKaisya = CommonParam.cdKaisya;
                ViewBag.CdTenpo = CommonParam.cdTenpo;

                // エラーメッセージ
                ViewBag.ErrMsg = Message[Msg.MSG30303341];

                // タブ生成処理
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

            Log.Trace(CommonParam.TraceEnd());
            return View();
        }

        /// <summary>
        /// 退店客リストデータ取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetClosedCustomerData()
        {
            Log.Trace(CommonParam.TraceStart("GetClosedCustomerData"));

            var ret = new SC9L30334Model();

            try
            {
                Log.Trace(CommonParam.TraceProgress("GetViewInfo"));
                ret = this.Context.SC9L30334.GetViewInfo(CommonParam.cdKaisya, CommonParam.cdTenpo);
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
                l0context.NotifyVisitInfomationService.Leave(decimal.Parse(id), null, PgConst.UketsukeTaitenCalcel.TAITEN_CANCEL);

                // コミット
                this.Context.Success();

                // 退店通知
                L3ServiceContext cont = new L3ServiceContext(FUNC_ID);
                cont.L3PushNotify.SendNotifyVisitorTenpoOutCancel(FUNC_ID, CommonParam, Decimal.Parse(id), Decimal.Parse(chipNo), outsideInfo.ExistKbn);

                // 顧客情報更新通知
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(CommonParam.cdKaisya, CommonParam.cdTenpo, decimal.Parse(id), true);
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
    }
}
>>>>>>> master
