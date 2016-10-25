using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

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
    }
}
