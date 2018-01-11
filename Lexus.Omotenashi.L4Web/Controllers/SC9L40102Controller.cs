using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.IO;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L4Biz.Models;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L4Web.Controllers
{
    public class SC9L40102Controller : BaseController<SC9L40102Model>
    {
        //
        // GET: /SC9L40102/

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L40102Controller()
            : base(new SC9L40102Model())
        {

        }
        #endregion

        #region 定数
        /// <summary>
        /// 端末区分：iPad用
        /// </summary>
        private const string KB_TANMATSH = "1";

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L40102";

        /// <summary>
        /// 機能名
        /// </summary>
        private const string FuncName = "拭上管理ボード";

        /// <summary>
        /// 機能区分（2:更新）
        /// </summary>
        private const int FuncDivision = 2;

        /// <summary>
        /// 通知ID：拭上待ち
        /// </summary>
        private const string CARWASH_WAIT = "3450";

        /// <summary>
        /// 通知ID：拭上中
        /// </summary>
        private const string CARWASH_START = "3440";

        /// <summary>
        /// 通知ID：拭上完了
        /// </summary>
        private const string CARWASH_COMPLETE = "3460";

        /// <summary>
        /// 会社コード
        /// </summary>
        private const string KAISYA_CD = "kaisyaCd";

        /// <summary>
        /// 店舗コード
        /// </summary>
        private const string TENPO_CD = "tenpoCd";

        /// <summary>
        /// 来店通知ID
        /// </summary>
        private const string RTT_CD = "rttCd";

        /// <summary>
        /// 成功時のメッセージ
        /// </summary>
        private const string SUCCESS_MESSAGE = "OK";
        #endregion

        /// <summary>
        /// 画面読み込み
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns></returns>
        public ActionResult Index(string cdKaisya, string cdTenpo, string cdSyain)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}", cdKaisya, cdTenpo, cdSyain));

            this.Model.PushUserId = FuncId + "@" + cdKaisya + cdTenpo;
            this.Model.CdKaisya = cdKaisya;
            this.Model.CdTenpo = cdTenpo;
            this.Model.CdSyain = string.Format("{0, -6}", cdSyain);

            return View(Model);
        }

        /// <summary>
        /// 車両リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>車両リスト</returns>
        [HttpPost]
        public ActionResult Load(string cdKaisya, string cdTenpo, string cdSyain)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}", cdKaisya, cdTenpo, cdSyain));
            var watch = Stopwatch.StartNew();

            L0ServiceContext l0Context = new L0ServiceContext(FuncId);
            var model = new SC9L40102Model();

            //model.VehicleWipeNumber = l0Context.VehicleWash.GetVehicleWashNumber(cdKaisya, cdTenpo);
            model.VehicleWipeNumber = new VehicleWashNumberModel();
            model.VehicleWipeNumber.wait.TotalNumber = 20;
            model.VehicleWipeNumber.comp.TotalNumber = 10;
            //model.WipeWaitVehicleList = l0Context.VehicleWash.GetVehicleWipeList(cdKaisya, cdTenpo, cdSyain, KB_TANMATSH);  // 拭上に変える
            model.WipeWaitVehicleList = new List<WashWaitVehicleInfo>();

            var data1 = new WashWaitVehicleInfo();
            model.WipeWaitVehicleList.Add(data1);
            data1.mainteFlg = "1";
            data1.fgService = "1";
            data1.ryui = string.Empty;
            data1.Sntagyme = string.Empty;
            data1.user = "整備";
            data1.CdStatus = "01";

            var data2 = new WashWaitVehicleInfo();
            model.WipeWaitVehicleList.Add(data2);
            data2.fgService = "0";
            data2.ryui = string.Empty;
            data2.Sntagyme = string.Empty;
            data2.user = "洗車";
            data2.CdStatus = "10";

            //model.WashWaitTime = l0Context.VehicleWash.GetWashWaitTime(cdKaisya, cdTenpo);
            model.WashWaitTime = 30;
            //CommonParameter cp = new CommonParameter(FuncId, cdKaisya, cdTenpo);
            //var washNum = l0Context.VehicleWashMaster.GetVehicleWashWorkerCount(cp, DateTime.Now);
            //model.WorkerNumber = washNum.noWPeople;
            model.WorkerNumber = 1;

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 完了車両リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>車両リスト</returns>
        [HttpPost]
        public ActionResult GetFinishList(string cdKaisya, string cdTenpo, string cdSyain)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}", cdKaisya, cdTenpo, cdSyain));
            var watch = Stopwatch.StartNew();

            L0ServiceContext l0Context = new L0ServiceContext(FuncId);
            var model = new SC9L40102Model();

            //model.WipeWaitVehicleList = l0Context.VehicleWash.GetVehicleWipeList(cdKaisya, cdTenpo, cdSyain, KB_TANMATSH);  // 拭上に変える
            model.WipeWaitVehicleList = new List<WashWaitVehicleInfo>();

            var data1 = new WashWaitVehicleInfo();
            model.WipeWaitVehicleList.Add(data1);
            data1.fgService = "1";
            data1.ryui = string.Empty;
            data1.Sntagyme = string.Empty;
            data1.user = "完了１";

            var data2 = new WashWaitVehicleInfo();
            model.WipeWaitVehicleList.Add(data2);
            data2.fgService = "0";
            data2.ryui = string.Empty;
            data2.Sntagyme = string.Empty;
            data2.user = "完了２";

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 実績登録
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>終了メッセージ</returns>
        [HttpPost]
        public string Commit(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdVcl:{2}, rttId:{3}, cdStatus:{4}, cdSyain:{5}", cdKaisya, cdTenpo, cdVcl, rttId, cdStatus, cdSyain));
            var watch = Stopwatch.StartNew();

            string msg = SUCCESS_MESSAGE;
            L0ServiceContext l0Context = new L0ServiceContext(FuncId);
            try
            {
                l0Context.Start();
                int code = l0Context.VehicleWash.SendResultWash(cdKaisya, cdTenpo, cdVcl, rttId, cdStatus, cdSyain);
                l0Context.Success();
            }
            catch (Exception ex)
            {
                l0Context.Abort();
                Log.Error(ex);
                msg = WebUtil.GetErrorMessage(FuncDivision, FuncName, FuncId);
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return msg;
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

        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>洗車待ち時間</returns>
        public int GetWashWaitTime(string cdKaisya, string cdTenpo)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}", cdKaisya, cdTenpo));
            var watch = Stopwatch.StartNew();

            int washWaitTime = 0;
            try
            {
                L0ServiceContext l0Context = new L0ServiceContext(FuncId);
                washWaitTime = l0Context.VehicleWash.GetWashWaitTime(cdKaisya, cdTenpo);
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                throw;
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return washWaitTime;
        }
    }
}
