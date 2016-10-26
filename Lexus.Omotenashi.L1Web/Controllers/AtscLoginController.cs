using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Lexus.Omotenashi.Common.MVCUtil;

namespace Lexus.Omotenashi.L1Web.Controllers
{
    public class AtscLoginController : BaseController<UserInfo>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public AtscLoginController()
            : base(new UserInfo())
        {
        }

        /// <summary>
        /// ログイン種別の設定ファイルでのキー名
        /// </summary>
        private const string LOGIN_TYPE_KEY = "LoginType";

        /// <summary>
        /// ログイン種別：ATSC認証
        /// </summary>
        private const string LOGIN_TYPE_ATSC = "atsc";

        /// <summary>
        /// ATSCログイン
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Login()
        {
            string userId = Request.Headers[AtscUserIdName] + "@" + Request.Headers[AtscCompanyCodeName];
            Log.Info(string.Format("Login start:id..{0}", userId));

            if (ConfigurationManager.AppSettings[LOGIN_TYPE_KEY] != LOGIN_TYPE_ATSC)
            {
                Log.Info("Login end.(Error loginType)");
                return View("Error");
            }

            L0ServiceContext l0context = new L0ServiceContext("AtscLogin", this.Context);
            UserInfo userInfo = l0context.Login.Authenticate(userId, null);
            if (userInfo == null)
            {
                Log.Info("Login end.(Error userInfo)");
                return View("Error");
            }

            Response.Cookies[UserIdCookieName].Value = userId;
            Session[UserInfoSessionName] = userInfo;
            FormsAuthentication.SetAuthCookie(userId, false);

            string returnUrl = Request.QueryString["ReturnUrl"];
            if (string.IsNullOrEmpty(returnUrl))
            {
                Log.Info("Login end.(Login)");
                Model = UserInfo;
                return View(Model);
            }
            else
            {
                Log.Info("Login end.(" + returnUrl + ")");
                return Redirect(returnUrl);
            }
        }
    }
}
