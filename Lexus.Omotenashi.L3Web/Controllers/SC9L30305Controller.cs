using System;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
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

        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        private L3ServiceContext _serviceContext = null;

        #endregion


        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30305Controller()
            : base(new SC9L30305Model())
        {
            _serviceContext = new L3ServiceContext(FUNC_ID);
            _serviceContext.SetUserIdFunc(new Func<string>(() =>
            {
                var userId = Request.Cookies["L3Omotenashi.UserId"];
                if (userId != null)
                    return userId.Value;
                else
                    return "unknown";
            }));
        }

        #endregion
        //
        // GET: /SC9L30305/


        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CreateCommonKey()
        {
            var ck = new CommonKey();
            ck.KaisyaCd = UserInfo.CdKaisya; // TODO: 会社コード取得
            ck.TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' '); // TODO: 店舗コード取得
//            ck.TanmatuID = "1"; // TODO: 端末ID取得
            return ck;
        }
        #region ActionResult
        
        /// <summary>
        /// Index()
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {

            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                Request.ApplicationPath.TrimEnd('/');

            // TODO: 会社コード、店舗コード取得
            //ViewBag.CdKaisya = UserInfo.CdKaisya;
            //ViewBag.CdTenpo = UserInfo.CdSyozoTen.PadRight(3, ' ');
            ViewBag.CdKaisya = "01";
            ViewBag.CdTenpo = "001";

            return View();
        }


        /// <summary>
        /// 退店客リストデータ取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetClosedCustomerData()
        {
            var ck = CreateCommonKey();

            var ret = new SC9L30305Model();

            Log.Info(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            try
            {
                ret = _serviceContext.SC9L30305.GetViewInfo(ck.KaisyaCd, ck.TenpoCd);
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

            Log.Info(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Json(ret, JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistInside(string id, string chipNo)
        {
            var ck = CreateCommonKey();

            var outsideInfo = new RegistOutside();
            outsideInfo.RttCd = Int32.Parse(id);
            outsideInfo.ExistKbn = VisitorTenpoOutService.KB_TAITEN.CANCEL;
            outsideInfo.ChipNo = Decimal.Parse(chipNo);

            var ret = ReturnCode.SUCCESS;
            try
            {
                // トランザクション処理の開始
                this.Context.Start();

                // 退店取消
                ret = _serviceContext.SC9L30305.RegistOutside(ck, outsideInfo);

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            
            return Json(ret);
        }

        
        
        /// <summary>
        /// 退店登録取り消し通知
        /// </summary>
        /// <param name="cdRtt"></param>
        /// <param name="panousya"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult PushVisitor(string cdRtt, string panousya)
        {
            var ck = CreateCommonKey();

            // 店内お客様位置登録API呼び出し
            var ret = _serviceContext.SC9L30305.PushVisitor(ck, cdRtt, panousya);

            return Json(ret, JsonRequestBehavior.AllowGet);
        }



        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetPushNofityNo()
        {
            var ret = _serviceContext.SC9L30305.GetPushNofityNo();
            return Json(ret, JsonRequestBehavior.AllowGet);
        }


        #endregion
    }
}
