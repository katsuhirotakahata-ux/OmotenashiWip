using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class OC9L00102Controller : BaseController<UserInfo>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00102Controller()
            : base(new UserInfo())
        {
        }

        public ActionResult Index()
        {
            this.Model = this.UserInfo;
            return View(this.Model);
        }

    }
}
