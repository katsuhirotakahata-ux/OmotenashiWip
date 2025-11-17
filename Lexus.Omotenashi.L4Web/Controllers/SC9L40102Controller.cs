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
using System.Configuration;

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
        /// 取得リスト区分：洗車拭き上げ完了リスト用
        /// </summary>
        private const string KB_KANRYO = "1";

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
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns></returns>
        public ActionResult Index(string cdKaisya, string cdTenpo, string cdSyain, string cdHanbaiten)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, cdHanbaiten:{3}", cdKaisya, cdTenpo, cdSyain, cdHanbaiten));
            cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
            this.Model.IsLexus = new L0ServiceContext(FuncId, cdHanbaiten).StoreTypeService.IsLexus(cdKaisya, cdTenpo);
            this.Model.PushUserId = FuncId + "@" + cdKaisya + cdTenpo;
            this.Model.CdKaisya = cdKaisya;
            this.Model.CdTenpo = cdTenpo;
            this.Model.CdSyain = string.Format("{0, -6}", cdSyain);
            this.Model.CdHanbaiten = cdHanbaiten;

            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.UserInfo.CdHanbaiten);
            var data = l0Context.GetRiyouHanbaitenMasterService.GetConfigValue("MJ_COMMONSVNAME");
            this.Model.commonSvName = data["MJ_COMMONSVNAME"].ToString();


            return View(Model);
        }

        /// <summary>
        /// 車両リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns>車両リスト</returns>
        [HttpPost]
        public ActionResult LoadVehicleList(string cdKaisya, string cdTenpo, string cdSyain, string cdHanbaiten)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, cdHanbaiten:{3}", cdKaisya, cdTenpo, cdSyain, cdHanbaiten));
            var watch = Stopwatch.StartNew();
            cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, cdHanbaiten);
            var model = new SC9L40102Model();

            model.WipeWaitVehicleList = l0Context.VehicleWash.GetVehicleWipeList(cdKaisya, cdTenpo, cdSyain, KB_TANMATSH);  // 拭上に変える
            CommonParameter cp = new CommonParameter(FuncId, cdKaisya, cdTenpo);

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// アンドン取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns>アンドン</returns>
        [HttpPost]
        public ActionResult LoadAndon(string cdKaisya, string cdTenpo, string cdSyain, string cdHanbaiten)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, cdHanbaiten:{3}", cdKaisya, cdTenpo, cdSyain, cdHanbaiten));
            var watch = Stopwatch.StartNew();
            cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, cdHanbaiten);
            var model = new SC9L40102Model();

            model.VehicleWipeNumber = l0Context.VehicleWash.GetVehicleWashNumber(cdKaisya, cdTenpo);
            model.WashWaitTime = l0Context.VehicleWash.GetWashWaitTime(cdKaisya, cdTenpo);
            CommonParameter cp = new CommonParameter(FuncId, cdKaisya, cdTenpo);
            var washNum = l0Context.VehicleWashMaster.GetVehicleWashWorkerCount(cp, DateTime.Now);
            model.WorkerNumber = washNum.noWPeople;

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
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns>車両リスト</returns>
        [HttpPost]
        public ActionResult GetFinishList(string cdKaisya, string cdTenpo, string cdSyain, string cdHanbaiten)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, cdHanbaiten:{3}", cdKaisya, cdTenpo, cdSyain, cdHanbaiten));
            var watch = Stopwatch.StartNew();
            cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, cdHanbaiten);
            var model = new SC9L40102Model();

            model.WipeWaitVehicleList = l0Context.VehicleWash.GetVehicleWipeList(cdKaisya, cdTenpo, cdSyain, KB_TANMATSH, KB_KANRYO);  // 拭上に変える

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
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns>終了メッセージ</returns>
        [HttpPost]
        public string Commit(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain, string cdHanbaiten)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdVcl:{2}, rttId:{3}, cdStatus:{4}, cdSyain:{5}, cdHanbaiten:{6}", cdKaisya, cdTenpo, cdVcl, rttId, cdStatus, cdSyain, cdHanbaiten));
            var watch = Stopwatch.StartNew();
            cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
            string msg = SUCCESS_MESSAGE;
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, cdHanbaiten);
            l0Context.SetCdHanbaitenFunc(() => cdHanbaiten);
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
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns>作業人数</returns>
        public int GetWorkerNumber(string cdKaisya, string cdTenpo, string cdHanbaiten)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdHanbaiten:{2}", cdKaisya, cdTenpo, cdHanbaiten));
            var watch = Stopwatch.StartNew();
            cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
            int workerNumber = 0;
            try
            {
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, cdHanbaiten);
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
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns>洗車待ち時間</returns>
        public int GetWashWaitTime(string cdKaisya, string cdTenpo, string cdHanbaiten)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdHanbaiten:{2}", cdKaisya, cdTenpo, cdHanbaiten));
            var watch = Stopwatch.StartNew();
            cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
            int washWaitTime = 0;
            try
            {
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, cdHanbaiten);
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
