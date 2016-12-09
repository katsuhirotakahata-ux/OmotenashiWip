using Lexus.Omotenashi.L1Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L1Web.Controllers
{
    public class SC9L10103Controller : BaseController<SC9L10103Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L10103Controller()
            : base(new SC9L10103Model())
        {
        }

        public ActionResult Index()
        {
            this.Model.CdKaisya = UserInfo.CdKaisya;
            this.Model.CdTenpo = UserInfo.CdSyozoTen;
            this.Model.CdVcl = GetId("CdVcl");
            this.Model.CdCstmr = GetId("CdCstmr");
            this.Model.CdTodoId = GetId("CdTodoId");
            this.Model.CdYoyaku = GetId("CdYoyaku");
            this.Model.DtYoyaku = Request["DtYoyaku"];
            return View(this.Model);
        }

        /// <summary>
        /// リクエストの各種IDを数値で取得します。
        /// </summary>
        /// <param name="name">パラメータ名</param>
        /// <returns></returns>
        private decimal GetId(string name)
        {
            if (!string.IsNullOrEmpty(Request[name]))
            {
                return decimal.Parse(Request[name]);
            }
            return 0;
        }
    }
}
