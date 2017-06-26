using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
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
            //if (string.IsNullOrEmpty(kaisyaCd))
            //{
            //    kaisyaCd = UserInfo.CdKaisya;
            //}
            //if (string.IsNullOrEmpty(tenpoCd))
            //{
            //    tenpoCd = UserInfo.CdSyozoTen;
            //}

            //Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, knOkyakuseum:{2}, noSeiriNo:{3}",
            //    kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo));
            //var watch = Stopwatch.StartNew();

            //L0ServiceContext l0Context = new L0ServiceContext("SC9L20218");

            //Model.KaisyaCd = kaisyaCd;
            //Model.TenpoCd = tenpoCd;
            //Model.KnOkyakuseum = knOkyakuseum;
            //Model.NoSeiriNo = noSeiriNo;
            //Model.VehicleWashNumber = l0Context.VehicleWash.GetVehicleWashNumber(kaisyaCd, tenpoCd);
            //Model.Details = Context.SC9L20218Service.GetWashCarList(kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo);

            //Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return View(Model);
        }


        public ActionResult Csv(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo)
        {
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                kaisyaCd = UserInfo.CdKaisya;
            }
            if (string.IsNullOrEmpty(tenpoCd))
            {
                tenpoCd = UserInfo.CdSyozoTen;
            }

            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, knOkyakuseum:{2}, noSeiriNo:{3}",
                kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo));
            var watch = Stopwatch.StartNew();

            var fileName = string.Format("{0:yyyyMMddHHmmssffff}.csv", DateTime.Now);
            var csv = Context.SC9L20218Service.GetWashCarCsv(kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo);
            var data = Encoding.GetEncoding("Shift-jis").GetBytes(csv);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return File(data, "text/csv", fileName);
        }

        public PartialViewResult ReloadAndon(string kaisyaCd, string tenpoCd)
        {
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                kaisyaCd = UserInfo.CdKaisya;
            }
            if (string.IsNullOrEmpty(tenpoCd))
            {
                tenpoCd = UserInfo.CdSyozoTen;
            }

            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}",
                kaisyaCd, tenpoCd));
            var watch = Stopwatch.StartNew();

            L0ServiceContext l0Context = new L0ServiceContext("SC9L20218");

            Model.KaisyaCd = kaisyaCd;
            Model.TenpoCd = tenpoCd;
            Model.VehicleWashNumber = l0Context.VehicleWash.GetVehicleWashNumber(kaisyaCd, tenpoCd);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return PartialView("_Andon", Model);
        }

        public PartialViewResult ReloadList(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo)
        {
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                kaisyaCd = UserInfo.CdKaisya;
            }
            if (string.IsNullOrEmpty(tenpoCd))
            {
                tenpoCd = UserInfo.CdSyozoTen;
            }

            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, knOkyakuseum:{2}, noSeiriNo:{3}",
                kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo));
            var watch = Stopwatch.StartNew();

            L0ServiceContext l0Context = new L0ServiceContext("SC9L20218");

            Model.KaisyaCd = kaisyaCd;
            Model.TenpoCd = tenpoCd;
            Model.KnOkyakuseum = knOkyakuseum;
            Model.NoSeiriNo = noSeiriNo;
            Model.Details = Context.SC9L20218Service.GetWashCarList(kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return PartialView("_Detail", Model);
        }

        public string Express(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal rttId)
        {
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, cdVcl:{2}, rttId:{3}",
                kaisyaCd, tenpoCd, cdVcl, rttId));
            var watch = Stopwatch.StartNew();

            string message = "OK";
            L0ServiceContext l0Context = new L0ServiceContext("SC9L20218");

            try
            {
                l0Context.Start();
                var re = l0Context.VehicleWash.SetExpressVehicleWash(kaisyaCd, tenpoCd, rttId, cdVcl);
                if (re != 0)
                {
                    message = string.Format("SetExpressVehicleWash Result: {0}", re);
                    Log.Error(message);
                    l0Context.Abort();
                }
                else
                {
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters["kaisyaCd"] = kaisyaCd;
                    parameters["tenpoCd"] = tenpoCd;
                    parameters["rttCd"] = rttId.ToString();
                    l0Context.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, "3300", parameters);

                    l0Context.Success();
                }
                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                message = ex.Message;
                l0Context.Abort();
            }

            return message;
        }
    }
}
