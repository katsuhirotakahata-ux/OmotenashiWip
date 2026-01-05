using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Reflection;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class IphoneDummyLoginController : BaseController<LoginModel>
    {

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public IphoneDummyLoginController()
            : base(new LoginModel())
        {
        }

        //https://omotenashi-system.jp/L0/IphoneDummyLoginController/Login
        [HttpGet]
        public ActionResult Login()
        {
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Error(string.Format("{0} start.", MethodBase.GetCurrentMethod().Name));

            string token = "";
            try
            {
                token = Request.Headers[AtscUserIdName] + "@" + Request.Headers[AtscCompanyCodeName];
                var url = "atscAuth://auth?token=" + HttpUtility.UrlEncode(token);
                Log.Error(string.Format($"Login start:id..{0},ATSCトークン{url}"));
                return Redirect(url);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error($"{methodName} ATSCトークンエラー.{token} elapsed:{watch.Elapsed.ToString("s'.'ffff")}");
                throw;
            }
        }
    }
}