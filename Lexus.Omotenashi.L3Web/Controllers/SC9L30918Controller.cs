using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30918Controller : BaseController<SC9L30918Model>
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30918Controller()
            : base(new SC9L30918Model())
        {
        }
        #endregion


        public ActionResult Index()
        {
            return View();
        }

    }
}
