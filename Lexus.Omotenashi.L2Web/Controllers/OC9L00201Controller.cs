using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class OC9L00201Controller : Controller
    {
        //
        // GET: /OC9L00201/

        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public int UploadLog(string logs)
        {
            if (!string.IsNullOrEmpty(logs))
            {
                OC9L00201Service.WebSocket(logs);
            }
            return 0;
        }
    }
}
