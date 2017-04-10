using System;
using System.Configuration;
using System.Diagnostics;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class OC9L00216Controller : BaseController<OC9L00216Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00216Controller()
            : base(new OC9L00216Model())
        {
        }

        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "OC9L00216";

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Index(string cdKaisya, string cdTenpo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}", cdKaisya, cdTenpo));

            try
            {
                // 顔画像パス基準位置設定取得
                ViewBag.FaceCameraImagePathBase = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE];
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return View(Model);
        }

        /// <summary>
        /// 呈茶マスタ情報取得
        /// </summary>
        /// <returns>View</returns>
        public ActionResult GetTeityaMasterInfo(string cdKaisya, string cdTenpo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}", cdKaisya, cdTenpo));

            try
            {
                var cp = new CommonParameter(FUNC_ID)
                {
                    cdKaisya = cdKaisya,
                    cdTenpo = cdTenpo.PadRight(3, ' ')
                };
                // 呈茶マスタ情報を取得する
                L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.Context);
                Model = L0Service.OC9L00216.GetTeicyaMasterInfo(cp);
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(Model.DrinkData, JsonRequestBehavior.AllowGet);
        }
    }
}
