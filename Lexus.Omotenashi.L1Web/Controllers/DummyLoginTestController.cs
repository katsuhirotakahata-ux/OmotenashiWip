using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.DTO;

namespace Lexus.Omotenashi.L1Web.Controllers
{
    public class DummyLoginTestController : BaseController<UserInfo>
    {
        public DummyLoginTestController()
            : base(new UserInfo())
        {
        }

        //
        // GET: /DummyLoginTest/

        public ActionResult Index()
        {
            Model.Login = this.UserInfo;
            return View(Model);
        }
    }
}
