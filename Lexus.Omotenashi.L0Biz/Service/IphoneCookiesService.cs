using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Configuration;
using System.Web;
using System.Web.Security;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class IphoneCookiesService : BaseService<L0ServiceContext, L0DbAccessContext>, IIphoneCookiesService
    {
        public IphoneCookiesService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// Cookies発行
        /// </summary>
        /// <param name="userId">ユーザーID</param>
        /// <returns></returns>
        public string SetCookies(string userId)
        {
            // 有効期限を取得
            var jwtRequiredApisSetting = ConfigurationManager.AppSettings["CookiesExpirationTime"];

            // --- ここで FormsAuthenticationTicket を作成してクッキーセット ---
            DateTime issueTime = DateTime.UtcNow;

            // 有効期限
            DateTime expirationTime = issueTime.AddMinutes(int.Parse(jwtRequiredApisSetting));

            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                1, // バージョン
                userId, // ユーザー名
                issueTime, // 発行日時
                expirationTime, // 有効期限
                true, // 永続クッキー
                FormsAuthentication.FormsCookiePath // クッキーパス
            );

            // 暗号化
            string encryptedTicket = FormsAuthentication.Encrypt(ticket);

            HttpCookie authCookie = new HttpCookie(".WVSESS", encryptedTicket)
            {
                HttpOnly = true,
                Secure = true,                // HTTPS限定
                Path = FormsAuthentication.FormsCookiePath,
                SameSite = SameSiteMode.None,  // iOS WKWebView向け
                Expires = expirationTime
            };

            HttpContext.Current.Response.Cookies.Add(authCookie);

            string cookie = $"{authCookie.Name}={authCookie.Value}; " +
                                            $"path={authCookie.Path}; " +
                                            $"{(authCookie.Secure ? "secure; " : "")}" +
                                            $"{(authCookie.HttpOnly ? "HttpOnly; " : "")}" +
                                            $"SameSite={authCookie.SameSite}";

            return cookie;
        }


        /// <summary>
        /// クッキーの有効確認
        /// </summary>
        /// <param name="cookies">クッキー</param>
        /// <returns></returns>
        public bool CheckWebViewCookie(HttpCookie cookies)
        {
            // ダミーログインモード(開発用)のときはWebViewクッキーの検証をスキップする。
            if (ConfigurationManager.AppSettings["LoginType"] == "dummy")
            {
                Log.Info("dummyログインモードのためWebViewクッキー検証をスキップします。");
                return true;
            }

            if (cookies == null || string.IsNullOrEmpty(cookies.Value))
            {
                Log.Info("WebViewのクッキーが存在しません。セッション切れ。");
                return false;
            }

            try
            {
                // 暗号化チケットを復号
                var ticket = FormsAuthentication.Decrypt(cookies.Value);
                Log.Info("★", ticket.Expiration);
                Log.Info("★★", DateTime.Now);
                if (ticket == null || ticket.Expiration < DateTime.Now)
                {
                    Log.Info("WebViewのクッキーの有効期限切れ");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Info("WebViewのクッキー復号に失敗。セッション切れとみなす。", ex);
                return false;
            }

            return true;
        }
    }

}
