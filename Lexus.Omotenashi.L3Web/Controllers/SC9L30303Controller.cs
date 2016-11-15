using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30303;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30303Controller : BaseController<SC9L30303Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30303";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30303Controller()
            : base(new SC9L30303Model())
        {
        }

        public ActionResult Index()
        {
            return View();
        }
    }
}
