using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30402Controller : BaseController<SC9L30402Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30402Controller()
            : base(new SC9L30402Model())
        {
        }

        //
        // GET: /SC9L30402/
        public ActionResult Index()
        {
            ViewBag.CdKaisya = UserInfo.CdKaisya;
            ViewBag.CdTenpo = UserInfo.CdSyozoTen.PadRight(3, ' ');
            ViewBag.FixedAreaCode = "02";   // TODO: 固定エリアの表示対象駐車場エリアコード取得

            return View();
        }

        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CreateCommonKey()
        {
            var ck = new CommonKey();
            ck.KaisyaCd = UserInfo.CdKaisya;
            ck.TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ');
            return ck;
        }

        [HttpPost]
        public ActionResult GetAreaInfo()
        {
            var ck = CreateCommonKey();
            return Json(Context.SC9L30402.GetAreaInfo(ck));
        }

        [HttpPost]
        public ActionResult GetAreaData(string[] areaCds)
        {
            var ck = CreateCommonKey();
            return Json(Context.SC9L30402.GetAreaData(ck, areaCds));
        }

        [HttpPost]
        public ActionResult GetKaisoList()
        {
            var ck = CreateCommonKey();
            return Json(Context.SC9L30402.GetKaisoList(ck));
        }

        [HttpPost]
        public ActionResult SearchVehicle(string noSeiri)
        {
            var ck = CreateCommonKey();

            var res = Context.SC9L30402.SearchVehicle(ck, noSeiri);

            return Json(res);
        }
    }
}
