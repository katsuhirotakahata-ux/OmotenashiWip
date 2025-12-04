using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.Common.Util
{
    public class WebUtil
    {
        private const string Prefix = "Lexus.Omotenashi.Common.";

        /// <summary>
        /// CSS/JavaScript/画像ファイルのルートパス
        /// </summary>
        private static readonly string _pathPrefix = ConfigurationManager.AppSettings[Prefix + "WebUtil.PathPrefix"];

        /// <summary>
        /// 共通通知基盤サーバのホスト名:ポート番号
        /// </summary>
        private static readonly string _pushServer = ConfigurationManager.AppSettings[Prefix + "WebUtil.PushServer"];


        /// <summary>
        /// 共通のCSS/JavaScript/画像を参照するためのパス。
        /// Visual Studioでのデバッグ時 … "~"
        /// IISに配置して使用する時 … "/L0"
        /// </summary>
        public static string PathPrefix
        {
            get
            {
                return _pathPrefix;
            }
        }

        /// <summary>
        /// 共通通知基盤サーバのホスト名:ポート番号
        /// </summary>
        public static string PushServer
        {
            get
            {
                return _pushServer;
            }
        }

        /// <summary>
        /// 画面に表示するエラーメッセージを取得する
        /// </summary>
        /// <param name="division">メッセージ区分　1:登録、2:更新、3:削除</param>
        /// <param name="para1">パラメータ１：機能名等</param>
        /// <param name="para2">パラメータ2：機能ID等原因調査に必要な情報</param>
        ///
        public static string GetErrorMessage(int division,string para1, string para2)
        {
            string retMessage = para1;

            //登録
            if(division == 1)
            {
                retMessage += L0Constant.DisplayErrorMessageConst.MG_CLS.INSERT;
            }
            //更新
            else if(division == 2)
            {
                retMessage += L0Constant.DisplayErrorMessageConst.MG_CLS.UPDATE;
            }
            //削除
            else
            {
                retMessage += L0Constant.DisplayErrorMessageConst.MG_CLS.DELETE;
            }

            retMessage += " " + para2;

            return retMessage;
        }
        /// <summary>
        /// Cookie設定(L0～L4共通部品)
        /// </summary>
        public static void CookieSettings(HttpCookie cookie)
        {
            cookie.Secure = true;
            cookie.HttpOnly = false;
            cookie.SameSite = SameSiteMode.Strict;
        }
    }
}
