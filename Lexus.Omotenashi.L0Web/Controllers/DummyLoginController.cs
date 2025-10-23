using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Net;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class DummyLoginController : BaseController<LoginModel>
    {
        public DummyLoginController()
            : base(new LoginModel())
        {
        }

        private const string DummyPassWord = "omotenashi";

        private const string TopPageUrl = "/L2/SC9L20115/";

        /// <summary>
        /// ai21稼働時間外エラー画面-URL
        /// </summary>
        private const string Ai21UnavailablePageUrl = "/SC9L09912";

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
            string[] expects = { "/L0", "/L0/", "/L1", "/L1/", "/L2", "/L2/", "/L3", "/L3/", "/L4", "/L4/", };
            string returnUrl = WebUtility.UrlDecode(Request.QueryString["ReturnUrl"]);
            if (string.IsNullOrWhiteSpace(returnUrl) || expects.Contains(returnUrl))
            {
                Model.ReturnUrl = TopPageUrl;
            }
            else
            {
                Model.ReturnUrl = returnUrl;
            }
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

            L0ServiceContext l0Context = new L0ServiceContext("DummyLogin", this.Context);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // ai21稼働時間外チェック
            bool ai21Usable = ai21Service.IsAi21Usable();

            // ai21稼働時間外の場合、ai21稼働時間外エラー画面へ遷移する
            if (!ai21Usable)
            {
                Log.Info("Login end(Ai21 unavailable)");
                return Redirect(Url.Content(WebUtil.PathPrefix + Ai21UnavailablePageUrl + "/index"));
            }

            if (ConfigurationManager.AppSettings[LOGIN_TYPE_KEY] != LOGIN_TYPE_DUMMY)
            {
                Log.Info("Login end.(Error loginType)");
                return View("Error");
            }

            UserInfo userInfo = this.Context.Login.Authenticate(loginId, password);
            if (userInfo == null)
            {
                Log.Info("Login end(Error userInfo)");
                Model.Id = loginId;
                Model.ReturnUrl = returnUrl ?? TopPageUrl;
                return View(Model);
            }
            else if (string.IsNullOrEmpty(userInfo.CdHanbaiten))
            {
                Model.Id = loginId;
                Model.Message = "ログインに失敗しました。";
                Model.ReturnUrl = TopPageUrl;
                return View(Model);
            }
            else
            {
                var cookieUserId = Response.Cookies[UserIdCookieName];
                cookieUserId.Value = loginId;
                WebUtil.CookieSettings(cookieUserId);

                var cookieHanbaitenCd = Response.Cookies[CdHanbaitenCookieName];
                cookieHanbaitenCd.Value = userInfo.CdHanbaiten;
                WebUtil.CookieSettings(cookieHanbaitenCd);

                Response.Cookies[UserIdCookieName].Value = loginId;
                Response.Cookies[CdHanbaitenCookieName].Value = userInfo.CdHanbaiten;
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