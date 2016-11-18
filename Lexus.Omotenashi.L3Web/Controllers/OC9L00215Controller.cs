using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class OC9L00215Controller : BaseController<CustomerDetailsVisitorMemoModel>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00215Controller()
            : base(new CustomerDetailsVisitorMemoModel())
        {
        }

        //
        // GET: /OC9L00213/

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 来店者情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        [HttpPost]
        public object Load(string KaisyaCode, string TenpoCode, decimal RaitenTutiId)
        {
            return PartialView("_OC9L00213");
        }
    }
}
