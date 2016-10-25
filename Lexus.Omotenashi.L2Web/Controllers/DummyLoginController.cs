using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;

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

        //
        // GET: /DummyLogin/
        [HttpGet]
        public ActionResult Login()
        {
            //string returnUrl = Request.QueryString["ReturnUrl"];
            //if (returnUrl == null)
            //{
            //    returnUrl = "";
            //}
            //Model.ReturnUrl = returnUrl;
            Model.ReturnUrl = TopPageUrl;
            return View(Model);
        }

        //
        // ログインID、パスワードがPOSTされた
        [HttpPost]
        public ActionResult Login(string loginId, string password, string returnUrl)
        {
            Log.Info("Login start:id..{0}, password..{1}", loginId, password);

            // 内部で保持しているパスワードと一致しない場合はログインさせない
            if (!DummyPassWord.Equals(password))
            {
                Model.Id = loginId;
                Model.Message = "入力されたパスワードが違います。";
                Model.ReturnUrl = TopPageUrl;
                //Model.ReturnUrl = returnUrl;
                return View(Model);
            }

            L0ServiceContext l0Context = new L0ServiceContext("DmyLogin", this.Context);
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
                Response.Cookies["LOmotenashiUserId"].Value = loginId;
                FormsAuthentication.SetAuthCookie(loginId, false);

                if (returnUrl != null)
                {
                    Log.Info("Login end.", returnUrl);
                    return Redirect(returnUrl);
                }
                else
                {
                    Log.Info("Login end(Index2)");
                    return View("index");
                }
            }
        }
    }
}