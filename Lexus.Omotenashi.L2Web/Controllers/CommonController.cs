using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class CommonController : Controller
    {
        [HttpPost]
        public ActionResult WriteClientLog(int level, string message)
        {
            int statusCode = 200;
            string description = "Success";

            if (level == 0)
            {
                Log.Trace(message);
            }
            else if (level == 1)
            {
                Lexus.Omotenashi.Common.Util.Log.Info(message);
            }
            else if (level == 2)
            {
                Lexus.Omotenashi.Common.Util.Log.Error(message);
            }
            else if (level == 3)
            {
                Lexus.Omotenashi.Common.Util.Log.Warn(message);
            }
            else
            {
                statusCode = 400;
                description = "Error. level.." + level;
            }
            return new HttpStatusCodeResult(statusCode, description);
        }

    }
}
