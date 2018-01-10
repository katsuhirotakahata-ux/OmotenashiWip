using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// SC9L09801_マスタメンテメニュー画面
    /// </summary>
    public class SC9L09801Controller : BaseController<SC9L09801Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09801Controller()
            : base(new SC9L09801Model())
        {

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }

        #endregion

        #region 非公開関数
        #endregion
    }
}
