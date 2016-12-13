using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30403Controller : BaseController<SC9L30403Model>
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30403";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30403Controller()
            : base(new SC9L30403Model())
        {
        }
        #endregion

        //
        // GET: /SC9L30403/

        public ActionResult Index()
        {
            return View();
        }

    }
}
