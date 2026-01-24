using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Reflection;
using Lexus.Omotenashi.L0Biz.Service;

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
            Log.Info(string.Format("{0} start.", MethodBase.GetCurrentMethod().Name));

            string userId = "";
            try
            {
                userId = Request.Headers[AtscUserIdName] + "@" + Request.Headers[AtscCompanyCodeName];

                var atscExpiration = Request.Headers[AtscExpiration];

                L0ServiceContext l0Context = new L0ServiceContext(methodName, this.UserInfo.CdHanbaiten);

                var token = l0Context.TokenService.IssueToken(userId, atscExpiration);

                var url = "atscAuth://auth?userId=" + HttpUtility.UrlEncode(userId) + "&token=" + HttpUtility.UrlEncode(token);
                Log.Info(string.Format($"Login start:id..{userId},ATSCトークン{url}"));
                return Redirect(url);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error($"{methodName} ATSCトークンエラー.{userId} elapsed:{watch.Elapsed.ToString("s'.'ffff")}");
                throw;
            }
        }
    }
}