
using System.Web;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IIphoneCookiesService
    {

        /// <summary>
        /// Cookies発行
        /// </summary>
        /// <param name="userId">ユーザーID</param>
        /// <returns></returns>
        string SetCookies(string userId);

        /// <summary>
        /// クッキーの有効確認
        /// </summary>
        /// <param name="cookies">クッキー</param>
        /// <returns></returns>
        bool CheckWebViewCookie(HttpCookie cookies);
    }
}
