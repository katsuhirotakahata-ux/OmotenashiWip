using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class OC9L00214Controller : BaseController<OC9L00214Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00214Controller()
            : base(new OC9L00214Model())
        {
        }

        //
        // GET: /OC9L00213/

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 作業状況を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        public object Load(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rrtId:{2}", kaisyaCd, tenpoCd, rttId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00214", this.Context);
            var car = l0Context.OC9L00214Service.GetWorkStatus(kaisyaCd, tenpoCd, rttId);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return Json(car);
        }

        /// <summary>
        /// 作業状況を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        public OC9L00214Model GetModel(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rrtId:{2}", kaisyaCd, tenpoCd, rttId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00214", this.Context);
            OC9L00214Model model = l0Context.OC9L00214Service.GetWorkStatus(kaisyaCd, tenpoCd, rttId);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return model;
        }

    }
}
