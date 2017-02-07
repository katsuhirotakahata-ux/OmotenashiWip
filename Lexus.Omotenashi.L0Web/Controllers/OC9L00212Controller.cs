using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class OC9L00212Controller : BaseController<OC9L00212Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00212Controller()
            : base(new OC9L00212Model())
        {
        }

        //
        // GET: /OC9L00212/

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 来店者情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="RaitenMokutekiCode">来店目的コード</param>
        /// <returns>来店者情報</returns>
        [HttpPost]
        public ActionResult Load(string KaisyaCode, string TenpoCode, decimal RaitenTutiId, decimal RaitenMokutekiCode,
            string RaitenMokutekiName, string MatiGaisyutuKbn, string ModoriDate, string ModoriTime)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. KaisyaCode:{0}, TenpoCode:{1}, RaitenTutiId:{2}, RaitenMokutekiCode:{2}", KaisyaCode, TenpoCode, RaitenTutiId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00212", this.Context);
            OC9L00212Model person = l0Context.OC9L00212.Load(KaisyaCode, TenpoCode, RaitenTutiId, RaitenMokutekiCode,
                RaitenMokutekiName, MatiGaisyutuKbn, ModoriDate, ModoriTime);

            @ViewData["OC9L00212Model"] = person;

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_OC9L00212");
        }

        /// <summary>
        /// 来店者情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="RaitenMokutekiCode">来店目的コード</param>
        /// <returns>来店者情報</returns>
        public OC9L00212Model GetModel(string KaisyaCode, string TenpoCode, decimal RaitenTutiId, decimal RaitenMokutekiCode,
            string RaitenMokutekiName, string MatiGaisyutuKbn, string ModoriDate, string ModoriTime)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. KaisyaCode:{0}, TenpoCode:{1}, RaitenTutiId:{2}, RaitenMokutekiCode:{3}", KaisyaCode, TenpoCode, RaitenTutiId, RaitenMokutekiCode));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00212", this.Context);

            OC9L00212Model person = l0Context.OC9L00212.Load(KaisyaCode, TenpoCode, RaitenTutiId, RaitenMokutekiCode,
                RaitenMokutekiName, MatiGaisyutuKbn, ModoriDate, ModoriTime);

            SettingMasterModel setModoriTime = l0Context.SettingMaster.GetSettingMaster(KaisyaCode, TenpoCode, "L02", "0007");

            if (setModoriTime == null || string.IsNullOrWhiteSpace(setModoriTime.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L02,CD_SETTING=0007]", MethodBase.GetCurrentMethod().Name));
                person.ModoriTimeInterval = "5";
            }
            else
            {
                person.ModoriTimeInterval = setModoriTime.SettingValue.Trim();
            }

            return person;
        }

        /// <summary>
        /// 来店者情報を保存します。
        /// </summary>
        /// <param name="person">来店者情報</param>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit(OC9L00212Model model)
        {
            L0ServiceContext l0Context = new L0ServiceContext("OC9L00212", this.Context);

            try
            {
                Log.Trace(string.Format("Begin."));
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. rttCd:{0}, kaisyaCd:{1}, tenpoCd:{2}, mokutekiCd{3}, mokutekiMj{4}, matiazukariKb{5}, modoriDd{6}, modoriTm{7}, sntagymeMj{7}",
                        model.rttCd, model.kaisyaCd, model.tenpoCd, model.mokutekiCd, model.mokutekiMj, model.matiazukariKb, model.modoriDd, model.modoriTm, model.sntagymeMj));

                // トランザクション開始
                l0Context.Start();

                l0Context.OC9L00212.Commit(model);

                // トランザクション終了[コミット]
                l0Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK";
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                l0Context.Abort();

                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                return ex.Message;
            }
        }
    }
}
