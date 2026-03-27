using OmotenashiPortalSite.Model;
using System;
using System.Web.UI;

namespace OmotenashiPortalSite.WebUI
{
    public class BasePage : Page
    {

        /// <summary>
        /// ユーザ情報
        /// </summary>
        private UserInfo _userInfo;

        /// <summary>
        /// ユーザ情報のセッション名
        /// </summary>
        protected const string UserInfoSessionName = "OmotenashiUserInfo";

        /// <summary>
        /// ログイン中のユーザ情報を取得します。
        /// </summary>
        public UserInfo UserInfo
        {
            get
            {
                if (_userInfo != null)
                {
                    return _userInfo;
                }

                // セッション情報にユーザ情報が存在するなら、そのユーザ情報を利用
                if (Session != null)
                {
                    _userInfo = Session[UserInfoSessionName] as UserInfo;
                    if (_userInfo != null)
                    {
                        return _userInfo;
                    }
                }

                return null;
            }
        }
    }
}