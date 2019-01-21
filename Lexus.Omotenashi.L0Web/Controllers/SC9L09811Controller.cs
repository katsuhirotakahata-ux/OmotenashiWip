using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class SC9L09811Controller : Controller
    {
        //
        // GET: /SC9L09811/

        public ActionResult Index()
        {

            SC9L00225Model model = new SC9L00225Model();
            model.displayMode = "11";
            return View(model);
        }

    }
}
