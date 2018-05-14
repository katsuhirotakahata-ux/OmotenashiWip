using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30918Controller : BaseController<SC9L30918Model>
    {   
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30918Controller()
            : base(new SC9L30918Model())
        {
        }
        #endregion


        private const string FUNC_ID = "SC9L30918";

        CommonParameter _cp = null;
        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter CommonParam
        {
            get
            {
                if (_cp == null)
                {
                    StackFrame stackFrame = new StackFrame(1);
                    _cp = new CommonParameter(stackFrame.GetMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
                }
                return _cp;
            }
        }

        public ActionResult Index()
        {
            return View();
        }

    }
}
