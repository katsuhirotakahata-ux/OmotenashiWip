using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// 洗車一覧ボードコントローラ
    /// </summary>
    public class SC9L20218Controller : BaseController<SC9L20218Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20218Controller()
            : base(new SC9L20218Model())
        {
        }

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L20218";

        /// <summary>
        /// 初期表示
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="knOkyakuseum">お客様名</param>
        /// <param name="noSeiriNo">車番</param>
        /// <returns>View</returns>
        public ActionResult Index(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo)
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
            // おもてなし-1219 2019/11/21 sh.ka START
            //Model.VehicleWashNumber = l0Context.VehicleWash.GetVehicleWashNumber(kaisyaCd, tenpoCd);
            //Model.CarWashWaitTime = GetCarWashWaitTime();
            //Model.WorkerNumber = GetWorkerNumber(kaisyaCd, tenpoCd);
            // おもてなし-1219 2019/11/21 sh.ka END
            Model.Details = Context.SC9L20218Service.GetWashCarList(kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return View(Model);
        }

        /// <summary>
        /// CSV出力
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="knOkyakuseum">お客様名</param>
        /// <param name="noSeiriNo">車番</param>
        /// <returns>CSVファイル</returns>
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

        /// <summary>
        /// 洗車あんどんリロード
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>あんどんView</returns>
        public PartialViewResult ReloadAndonVehicleWashNumber(string kaisyaCd, string tenpoCd)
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

            return PartialView("_AndonVehicleWashNumber", Model);
        }

        /// <summary>
        /// 洗車待ち時間リロード
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>あんどんView</returns>
        public PartialViewResult ReloadAndonCarWashWaitTime(string kaisyaCd, string tenpoCd)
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
            Model.CarWashWaitTime = GetCarWashWaitTime();

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return PartialView("_AndonCarWashWaitTime", Model);
        }

        /// <summary>
        /// 作業人数リロード
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>あんどんView</returns>
        public PartialViewResult ReloadAndonWorkerNumber(string kaisyaCd, string tenpoCd)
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
            Model.WorkerNumber = GetWorkerNumber(kaisyaCd, tenpoCd);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return PartialView("_AndonWorkerNumber", Model);
        }

        /// <summary>
        /// 洗車一覧リロード
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="knOkyakuseum">お客様名</param>
        /// <param name="noSeiriNo">車番</param>
        /// <returns>洗車一覧View</returns>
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

        /// <summary>
        /// 特急ボタン押下
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdVcl">車両コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <returns>処理結果</returns>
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
                    Log.Error(string.Format("洗車一覧特急失敗: kaisyaCd:{0}, tenpoCd:{1}, cdVcl:{2}, rttId:{3} ", kaisyaCd, tenpoCd, cdVcl, rttId));
                    Log.Error(string.Format("SetExpressVehicleWash Result: {0}", re));
                    message = WebUtil.GetErrorMessage(2, "洗車情報", string.Empty);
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
                Log.Error(string.Format("洗車一覧特急失敗: kaisyaCd:{0}, tenpoCd:{1}, cdVcl:{2}, rttId:{3} ", kaisyaCd, tenpoCd, cdVcl, rttId));
                message = WebUtil.GetErrorMessage(2, "洗車情報", string.Empty);
                l0Context.Abort();
            }

            return message;
        }

        /// <summary>
        /// 洗車なしボタン押下
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="washplan">洗車計画</param>
        /// <param name="washNo">洗車No</param>
        /// <param name="rttId">来店通知ID</param>
        /// <returns>処理結果</returns>
        public string Cancel(string kaisyaCd, string tenpoCd, string washplan, string washNo, decimal rttId)
        {
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, washplan:{2}, washNo:{3}",
                kaisyaCd, tenpoCd, washplan, washNo));
            var watch = Stopwatch.StartNew();

            string message = "OK";
            L0ServiceContext l0Context = new L0ServiceContext("SC9L20218");

            try
            {
                l0Context.Start();
                if (string.IsNullOrEmpty(washplan))
                {
                    washplan = DateTime.Now.ToString("yyyyMMdd");
                }
                var re = l0Context.VehicleWash.SetReservWashDisable(kaisyaCd, tenpoCd, washplan, int.Parse(washNo), true);
                if (re != 1)
                {
                    Log.Error(string.Format("SetReservWashDisable Result: {0}", re));
                    Log.Error(string.Format("洗車一覧洗車なし失敗: kaisyaCd:{0}, tenpoCd:{1}, washplan:{2}, washNo:{3}, rttId:{4} ", kaisyaCd, tenpoCd, washplan, washNo, rttId));
                    message = WebUtil.GetErrorMessage(2, "洗車情報", string.Empty);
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
                Log.Error(string.Format("洗車一覧洗車なし失敗: kaisyaCd:{0}, tenpoCd:{1}, washplan:{2}, washNo:{3}, rttId:{4} ", kaisyaCd, tenpoCd, washplan, washNo, rttId));
                message = WebUtil.GetErrorMessage(2, "洗車情報", string.Empty);
                l0Context.Abort();
            }

            return message;
        }

        /// <summary>
        /// 復元ボタン押下
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="washplan"></param>
        /// <param name="washNo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public string Reset(string kaisyaCd, string tenpoCd, string washplan, string washNo, decimal rttId)
        {
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, washplan:{2}, washNo:{3}",
                kaisyaCd, tenpoCd, washplan, washNo));
            var watch = Stopwatch.StartNew();

            string message = "OK";
            L0ServiceContext l0Context = new L0ServiceContext("SC9L20218");

            try
            {
                l0Context.Start();
                if (string.IsNullOrEmpty(washplan))
                {
                    washplan = DateTime.Now.ToString("yyyyMMdd");
                }
                var re = l0Context.VehicleWash.SetReservWashDisable(kaisyaCd, tenpoCd, washplan, int.Parse(washNo), false);
                if (re != 1)
                {
                    Log.Error(string.Format("SetReservWashDisable Result: {0}", re));
                    Log.Error(string.Format("洗車一覧復元失敗: kaisyaCd:{0}, tenpoCd:{1}, washplan:{2}, washNo:{3}, rttId:{4} ", kaisyaCd, tenpoCd, washplan, washNo, rttId));
                    message = WebUtil.GetErrorMessage(2, "洗車情報", string.Empty);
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
                Log.Error(string.Format("洗車一覧復元失敗: kaisyaCd:{0}, tenpoCd:{1}, washplan:{2}, washNo:{3}, rttId:{4} ", kaisyaCd, tenpoCd, washplan, washNo, rttId));
                message = WebUtil.GetErrorMessage(2, "洗車情報", string.Empty);
                l0Context.Abort();
            }

            return message;
        }

        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <returns></returns>
        private int GetCarWashWaitTime()
        {
            int carWashWaitTime;
            var watch = Stopwatch.StartNew();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // 洗車待ち時間取得API
                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId, this.Context);
                carWashWaitTime = l0SvcCon.VehicleWash.GetWashWaitTime(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return carWashWaitTime;

        }

        /// <summary>
        /// 作業人数取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>作業人数</returns>
        public int GetWorkerNumber(string cdKaisya, string cdTenpo)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}", cdKaisya, cdTenpo));
            var watch = Stopwatch.StartNew();

            int workerNumber = 0;
            try
            {
                L0ServiceContext l0Context = new L0ServiceContext(FuncId);
                CommonParameter cp = new CommonParameter(FuncId, cdKaisya, cdTenpo);
                var washNum = l0Context.VehicleWashMaster.GetVehicleWashWorkerCount(cp, DateTime.Now);
                workerNumber = washNum.noWPeople;
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                throw;
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return workerNumber;
        }
    }
}
