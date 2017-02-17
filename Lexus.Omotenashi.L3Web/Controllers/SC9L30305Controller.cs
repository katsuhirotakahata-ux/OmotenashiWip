using System;
using System.Configuration;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30305Controller : BaseController<SC9L30305Model>
    {

        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30305";

        #endregion


        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30305Controller()
            : base(new SC9L30305Model())
        {
        }

        #endregion
        //
        // GET: /SC9L30305/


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
        #region ActionResult
        
        /// <summary>
        /// Index()
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                Request.ApplicationPath.TrimEnd('/');

            // 会社コード、店舗コード取得
            ViewBag.CdKaisya = CommonKey.KaisyaCd;
            ViewBag.CdTenpo = CommonKey.TenpoCd;

            // エラーメッセージ
            ViewBag.ErrMsg = Message[Msg.MSG30305001];

            try
            {
                ViewBag.FaceCameraImagePathBase =
                    ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE];
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ViewBag.FaceCameraImagePathBase = "~/";
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
            return View();
        }


        /// <summary>
        /// 退店客リストデータ取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetClosedCustomerData()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

            var ret = new SC9L30305Model();

            try
            {
                ret = this.Context.SC9L30305.GetViewInfo(CommonKey.KaisyaCd, CommonKey.TenpoCd);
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

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
            return Json(ret, JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// 退店キャンセル
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistInside(string id, string chipNo, string cstmrId)
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd, id, chipNo));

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
                ret = this.Context.SC9L30305.RegistOutside(CommonKey, outsideInfo);
                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, Context.UserId, "TenpoOut Cancel parms[rtt:" + id + " chipNo:" + chipNo + " cstmr:" + cstmrId + "]"));

                // 顧客情報更新通知
                var l0context = new L0ServiceContext(FUNC_ID, Context);
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(CommonKey.KaisyaCd, CommonKey.TenpoCd, decimal.Parse(id), true);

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

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd, id, chipNo));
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
            var ret = this.Context.SC9L30305.GetPushNofityNo();
            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, FUNC_ID));

            return Json(ret, JsonRequestBehavior.AllowGet);
        }


        #endregion
    }
}
