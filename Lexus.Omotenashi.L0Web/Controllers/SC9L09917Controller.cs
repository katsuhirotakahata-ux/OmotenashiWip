using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Reflection;
using System.Security.Policy;
using System.Web.Mvc;
using System.Web.Security;
using System.Xml.Linq;
using WebGrease.Activities;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// SC9L09917_IOS用ログインコントローラー
    /// </summary>
    public class SC9L09917Controller : BaseController<LoginModel>
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09917Controller()
            : base(new LoginModel())
        {
        }

        private const string FUNC_ID = "SC9L09917";

        /// <summary>
        /// メニュー画面URL
        /// </summary>
        private const string MENU_URL = "/L0/SC9L09913";

        /// <summary>
        /// 通知設定画面URL
        /// </summary>
        private const string TUTI_CONFIG_URL = "/L0/SC9L09915";

        private const string TUTI_LIST = "IsTutiList";
        /// <summary>
        /// 通知設定画面URL
        /// </summary>
        private const string TUTI_LIST_URL = "/L0/SC9L09914";

        #endregion

        #region 公開関数

        public ActionResult IosLogin(string loginId, string ReturnUrl)
        {
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            var l0ServiceContext = new L0ServiceContext(FUNC_ID);
            var loginService = new LoginService(l0ServiceContext);

            try
            {
                var authCookie = Request.Cookies[".WVSESS"];
                var cookie = l0ServiceContext.IphoneCookiesService.CheckWebViewCookie(authCookie);
                if (!cookie)
                {
                    throw new Exception("WebViewのクッキーが存在しません");
                }

                string password = "";
                // ログイン認証
                UserInfo userInfo = this.Context.Login.Authenticate(loginId, password);

                // 販売店コードをコンテキストに設定する
                l0ServiceContext.SetCdHanbaitenFunc(() => userInfo.CdHanbaiten);

                // 設定値マスタから「蓋フラグ」取得
                SettingMasterModel FgFuta = l0ServiceContext.SettingMaster.GetSettingMaster(userInfo.CdKaisya, userInfo.CdSyozoTen, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.KbFuta.CdSetting);
                var FgFutaFlag = FgFuta.SettingValue;

                Response.Cookies[UserIdCookieName].Value = loginId;
                Response.Cookies[CdHanbaitenCookieName].Value = userInfo.CdHanbaiten;
                Session[UserInfoSessionName] = userInfo;
                FormsAuthentication.SetAuthCookie(loginId, false);

                // 蓋閉め時
                if (FgFutaFlag.Equals(L0Constant.TVWL003MConst.L0.KbFuta.Close))
                {
                    Log.Info($"{methodName} Login End. (UserId:{loginId},URL:{TUTI_CONFIG_URL}) elapsed:{watch.Elapsed.ToString("s'.'ffff")}");

                    return Redirect(TUTI_CONFIG_URL);
                }
                // 蓋開け時
                else
                {
                    // ReturnUrlが通知一覧フラグの場合
                    if (ReturnUrl.Equals(TUTI_LIST))
                    {
                        Log.Info($"{methodName} Login End. (UserId:{loginId},URL:{TUTI_LIST_URL}) elapsed:{watch.Elapsed.ToString("s'.'ffff")}");

                        return Redirect(TUTI_LIST_URL);
                    }

                    // ReturnUrlのフラグがない場合
                    Log.Info($"{methodName} No flag, Login End. (UserId:{loginId},URL:{MENU_URL}) elapsed:{watch.Elapsed.ToString("s'.'ffff")}");

                    return Redirect(MENU_URL);
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Info($"{methodName} Login failed End.(UserId:{loginId}) elapsed:{watch.Elapsed.ToString("s'.'ffff")}");
                throw;
            }
        }
        #endregion
    }
}
