using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class WebServiceTestController : BaseController<UserInfo>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "DummyTest";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WebServiceTestController()
            : base(new UserInfo())
        {
        }
    }
}
