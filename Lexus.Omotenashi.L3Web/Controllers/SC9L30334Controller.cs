using System;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3Biz.Interface.Views;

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

        //
        // GET: /SC9L30334/

        public ActionResult Index()
        {
#if true
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                Request.ApplicationPath.TrimEnd('/');

            // 会社コード、店舗コード取得
            ViewBag.CdKaisya = CommonKey.KaisyaCd;
            ViewBag.CdTenpo = CommonKey.TenpoCd;

            // エラーメッセージ
            //ViewBag.ErrMsg = Message[Msg.MSG30305001];

            try
            {
//                ViewBag.FaceCameraImagePathBase =
//                    ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE];
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ViewBag.FaceCameraImagePathBase = "~/";
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
            return View(Model);
#else
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId));

            CommonKey cmnKey = new CommonKey
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
            };

            try
            {
                // 表示項目を取得する
                Model.DrinkData = this.Context.SC9L30334.GetTeicyaMasterDisp_noda(cmnKey);
            }
            catch (Exception ex)
            {
                // エラーコードを登録
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId));

            return View(Model);
#endif
        }

        /// <summary>
        /// 退店客リストデータ取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetClosedCustomerData()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

            var ret = new SC9L30334Model();

            try
            {
                ret = this.Context.SC9L30334.GetViewInfo(CommonKey.KaisyaCd, CommonKey.TenpoCd);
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

            return PartialView("_CustomerList", ret);
            //return Json(ret, JsonRequestBehavior.AllowGet);
            //return new EmptyResult();
            //return null;      // js側で""に変換されるためNULL判定が出来ない問題有り


#if false
            // 対象エリアのチップデータを取得する
            SC9L20115AreaData areaData = this.Context.SC9L20115Service.GetAreaData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, areaCode, searchType, searchValue, cameraList);

            switch (areaCode)
            {
                case "1":
                    this.Model.VisitAreaData = areaData;
                    return PartialView("_NotifyVisitList", this.Model);

                case "2":
                    this.Model.ComingStoreAreaData = areaData;
                    return PartialView("_ComingStoreList", this.Model);

                case "3":
                    this.Model.ClosedAreaData = areaData;
                    return PartialView("_ClosedList", this.Model);

                case "4":
                    this.Model.DeleteAreaData = areaData;
                    return PartialView("_DeleteList", this.Model);
                
                default:
                    return new EmptyResult();
#endif
        }

    }
}
