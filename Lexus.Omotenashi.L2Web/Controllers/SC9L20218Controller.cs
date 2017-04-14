using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class SC9L20218Controller : BaseController<SC9L20218Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20218Controller()
            : base(new SC9L20218Model())
        {
        }

        public ActionResult Index(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo)
        {
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, knOkyakuseum:{2}, noSeiriNo:{3}",
                kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo));
            var watch = Stopwatch.StartNew();

            if (string.IsNullOrEmpty(kaisyaCd))
            {
                kaisyaCd = UserInfo.CdKaisya;
            }
            if (string.IsNullOrEmpty(tenpoCd))
            {
                tenpoCd = UserInfo.CdSyozoTen;
            }

            L0ServiceContext l0Context = new L0ServiceContext("SC9L20218");

            Model.KaisyaCd = kaisyaCd;
            Model.TenpoCd = tenpoCd;
            Model.KnOkyakuseum = knOkyakuseum;
            Model.NoSeiriNo = noSeiriNo;
            Model.VehicleWashNumber = l0Context.VehicleWash.GetVehicleWashNumber(kaisyaCd, tenpoCd);
            Model.Details = Context.SC9L20218Service.GetWashCarList(kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return View(Model);
        }

    }
}
