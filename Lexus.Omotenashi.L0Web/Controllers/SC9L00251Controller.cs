using System;
using System.Collections.Generic;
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

namespace Lexus.Omotenashi.L0Web.Controllers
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
                    _cp = new CommonParameter("SC9L00251", UserInfo.CdKaisya, UserInfo.CdDealer);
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
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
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
        [HttpGet]
        public ActionResult Load()
        {
            if (Request.IsAjaxRequest())
            {
                //List<WashWorkerNumInfo> num = Context.VehicleWashMaster.GetWashWorkerNumList(CommonParam);
                //List<NumberofWashWorkInfo> time = Context.VehicleWashMaster.GetNumberofWashWorkList(CommonParam, DateTime.Now.Date.ToString("yyyyMMdd"));
                
                List<WashWorkerNumInfo> data = new List<WashWorkerNumInfo>();
                var t = new WashWorkerNumInfo();
                t.dtkoshin = DateTime.Now;
                t.noHourSpec = 1;
                t.noWPeople = 1;
                data.Add(t);

                List<NumberofWashWorkInfo> time = new List<NumberofWashWorkInfo>();
                var tt = new NumberofWashWorkInfo();
                tt.flWDefault = "1";
                tt.noSetting = 1;
                tt.noWPeople = 1;
                tt.dtWSpecSt = "0800";
                tt.dtWSpecEd = "2000";
                time.Add(tt);

                var sb = new StringBuilder();
                sb.Append("{");
                sb.Append("\"power\": [");
                sb.Append(String.Join(",", data.Select(d =>
                {
                    return string.Format("{{ \"people\": \"{0}\", \"hour\": \"{1}\", \"update\":\"{2}\" }}",
                        d.noWPeople,
                        d.noHourSpec,
                        d.dtkoshin.ToString());
                })));
                sb.Append("],");
                sb.Append("\"hour\": [");
                sb.Append(String.Join(",", time.Select(d =>
                {
                    return string.Format("{{ \"start\": \"{0}\", \"end\": \"{0}\", \"people\": \"{0}\", \"update\": \"{0}\" }}",
                         d.dtWSpecSt,
                         d.dtWSpecEd,
                         d.noWPeople,
                         d.dtkoshin.ToString());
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
        public ActionResult Commit()
        {
            return new EmptyResult();
        }
        #endregion

    }
}
