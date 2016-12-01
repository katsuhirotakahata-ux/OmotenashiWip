using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class DummyLoginController : BaseController<LoginModel>
    {
        public DummyLoginController()
            : base(new LoginModel())
        {
        }

        private const string DummyPassWord = "omotenashi";

        private const string TopPageUrl = "~/SC9L20115/";

        /// <summary>
        /// ログイン種別の設定ファイルでのキー名
        /// </summary>
        private const string LOGIN_TYPE_KEY = "LoginType";

        /// <summary>
        /// ログイン種別：ダミーログイン
        /// </summary>
        private const string LOGIN_TYPE_DUMMY = "dummy";

        /// <summary>
        /// ダミーログイン画面を表示
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Login()
        {
            if (ConfigurationManager.AppSettings[LOGIN_TYPE_KEY] != LOGIN_TYPE_DUMMY)
            {
                Log.Info("Login end.(Error loginType)");
                return View("Error");
            }

            Model.ReturnUrl = TopPageUrl;
            return View(Model);
        }
        
        /// <summary>
        /// POSTされたログインID、パスワードでログイン処理
        /// </summary>
        /// <param name="loginId">ログインID</param>
        /// <param name="password">パスワード</param>
        /// <param name="returnUrl">遷移先URL</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Login(string loginId, string password, string returnUrl)
        {
            Log.Info(string.Format("Login start:id..{0}, password..{1}", loginId, password));

            if (ConfigurationManager.AppSettings[LOGIN_TYPE_KEY] != LOGIN_TYPE_DUMMY)
            {
                Log.Info("Login end.(Error loginType)");
                return View("Error");
            }

            // 内部で保持しているパスワードと一致しない場合はログインさせない
            //if (!DummyPassWord.Equals(password))
            //{
            //    Model.Id = loginId;
            //    Model.Message = "入力されたパスワードが違います。";
            //    Model.ReturnUrl = TopPageUrl;
            //    //Model.ReturnUrl = returnUrl;
            //    return View(Model);
            //}

            L0ServiceContext l0Context = new L0ServiceContext("DummyLogin", this.Context);
            UserInfo userInfo = l0Context.Login.Authenticate(loginId, password);
            if (userInfo == null)
            {
                Model.Id = loginId;
                Model.Message = "入力されたIDは存在しません。";
                Model.ReturnUrl = TopPageUrl;
                //Model.ReturnUrl = returnUrl;
                return View(Model);
            }
            else
            {
                Response.Cookies[UserIdCookieName].Value = loginId;
                Session[UserInfoSessionName] = userInfo;
                FormsAuthentication.SetAuthCookie(loginId, false);

                if (string.IsNullOrEmpty(returnUrl))
                {
                    Log.Info("Login end(Index)");
                    return Redirect("~/DummyLoginTest");
                }
                else
                {
                    Log.Info("Login end.(" + returnUrl + ")");
                    return Redirect(returnUrl);
                }
            }
        }
    }
}
