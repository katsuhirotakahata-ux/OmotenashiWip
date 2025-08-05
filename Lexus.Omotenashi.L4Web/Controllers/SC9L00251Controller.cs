using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;
using Lexus.Omotenashi.L0Biz.Service;
using Newtonsoft.Json;

namespace Lexus.Omotenashi.L4Web.Controllers
{
    /// <summary>
    /// 洗車マスタメンテ
    /// </summary>
    public class SC9L00251Controller : BaseController<SC9L00251Model>
    {
        #region プロパティ
        private CommonParameter _cp = null;
        public CommonParameter CommonParam
        {
            get
            {
                if (_cp == null)
                    _cp = new CommonParameter("SC9L00251", Model.CdKaisya, Model.CdTenpo);
                return _cp;
            }
        }
        #endregion

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00251Controller()
            : base(new SC9L00251Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L00251";

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="backUrl">キャンセル時の戻り先URL(encodeURIComponent済み)</param>
        /// <returns></returns>
        public ActionResult Index(string cdKaisya, string cdTenpo, string cdHanbaiten, string backUrl)
        {
            try
            {
                cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
                Model.CdHanbaiten = cdHanbaiten;
                Model.CdKaisya = cdKaisya;
                Model.CdTenpo = cdTenpo.PadRight(3, ' ');
                Model.BackURL = backUrl;
                return View(Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult GetTimeView()
        {
            return PartialView("_SC9L00253");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Load(string cdKaisya, string cdTenpo, string cdHanbaiten)
        {
            if (Request.IsAjaxRequest())
            {
                Model.CdKaisya = cdKaisya;
                Model.CdTenpo = cdTenpo.PadRight(3, ' ');
                cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
                this.Context.SetCdHanbaitenFunc(() => cdHanbaiten);
                var l0 = new L0ServiceContext(FUNC_ID, Context);
                l0.SetCdHanbaitenFunc(() =>cdHanbaiten);
                List<WashWorkerNumInfo> num = l0.VehicleWashMaster.GetWashWorkerNumList(CommonParam)
                    .OrderBy(r => r.noWPeople).ToList();
                List<WashTimeMasterInfo> time = l0.VehicleWashMaster.GetWashTimeMasterList(CommonParam);

                var sb = new StringBuilder();
                sb.Append("{");
                sb.Append("\"power\": [");
                sb.Append(String.Join(",", num.Select(d =>
                {
                    return string.Format("{{ \"{0}\": \"{1}\", \"{2}\": \"{3}\", \"{4}\":\"{5}\" }}",
                        "people", d.noWPeople,
                        "spec", d.noHourSpec,
                        "update", d.dtkoshin.ToString());
                })));
                sb.Append("],");
                sb.Append("\"hour\": [");
                sb.Append(String.Join(",", time.Select(d =>
                {
                    return string.Format("{{ \"{0}\": \"{1}\", \"{2}\": \"{3}\", \"{4}\": \"{5}\", \"{6}\": \"{7}\", \"{8}\": \"{9}\", \"{10}\": \"{11}\" }}",
                         "start", d.tmWSpecSt,
                         "end", d.tmWSpecEd,
                         "people", d.noWPeople,
                         "update", d.dtkoshin.ToString(),
                         "no", d.noSetting,
                         "isDefault", d.flWDefault);
                })));
                sb.Append("]");
                sb.Append("}");

                return Content(sb.ToString());
            }
            else
            {
                throw new InvalidOperationException();
            }
        }

        /// <summary>
        /// 登録
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Commit(string cdKaisya, string cdTenpo, List<WashTimeMasterInfo> data, string cdHanbaiten)
        {
            try
            {
                Model.CdKaisya = cdKaisya;
                Model.CdTenpo = cdTenpo.PadRight(3, ' ');
                cdHanbaiten = cdHanbaiten ?? ConfigurationManager.AppSettings["CD_HANBAITEN"];
                this.Context.SetCdHanbaitenFunc(() => cdHanbaiten);
                var l0 = new L0ServiceContext(FUNC_ID, Context);
                l0.SetCdHanbaitenFunc(() => cdHanbaiten);
                Context.Start();
                List<WashTimeMasterInfo> before = l0.VehicleWashMaster.GetWashTimeMasterList(CommonParam);
                if (before.Single(r => r.flWDefault == "1").dtkoshin == data.Single(r => r.flWDefault == "1").dtkoshin)
                {
                    l0.VehicleWashMaster.SetWashTimeMaster(CommonParam, data);
                    Context.Success();

                    l0.GeneralPurposeNotification.Notify(Model.CdKaisya, Model.CdTenpo, "2340");
                    l0.GeneralPurposeNotification.Notify(Model.CdKaisya, Model.CdTenpo, "4380");
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
            catch (Exception)
            {
                Context.Abort();
                return Json(false);
            }
            return Json(true);
        }
        #endregion

    }
}
