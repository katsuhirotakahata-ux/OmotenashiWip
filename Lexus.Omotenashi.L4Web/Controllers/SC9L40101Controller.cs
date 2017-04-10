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

namespace Lexus.Omotenashi.L4Web.Controllers
{
    public class SC9L40101Controller : BaseController<SC9L40101Model>
    {
        //
        // GET: /SC9L40101/

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L40101Controller()
            : base(new SC9L40101Model())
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
        private const string FuncId = "SC9L40101";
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
            var model = new SC9L40101Model();
            
            model.VehicleWashNumber = l0Context.VehicleWash.GetVehicleWashNumber(cdKaisya, cdTenpo);
            model.WashWaitVehicleList = l0Context.VehicleWash.GetVehicleWashList(cdKaisya, cdTenpo, cdSyain, KB_TANMATSH);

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
        /// <returns>終了コード</returns>
        [HttpPost]
        public int Commit(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain)
        {
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdVcl:{2}, rttId:{3}, cdStatus:{4}, cdSyain:{5}", cdKaisya, cdTenpo, cdVcl, rttId, cdStatus, cdSyain));
            var watch = Stopwatch.StartNew();

            L0ServiceContext l0Context = new L0ServiceContext(FuncId);
            int code = l0Context.VehicleWash.SetResultWash(cdKaisya, cdTenpo, cdVcl, rttId, cdStatus, cdSyain);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return code;
        }
    }
}
