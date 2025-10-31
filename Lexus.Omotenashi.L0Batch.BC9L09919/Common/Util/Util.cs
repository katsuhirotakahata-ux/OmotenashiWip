using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using log4net;

namespace Lexus.Omotenashi.BC9L09919Common.Util
{
    /// <summary>
    /// ログ出力
    /// </summary>
    public static class Util
    {
        /// <summary>
        /// ログ出力フォーマットに変換
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string stringToLogFormat(string str)
        {
            if (str == null)
                return "<null>";
            else if (str.Equals(string.Empty))
                return "<empty>";
            else
                return str;
        }

        /// <summary>
        /// ログ出力フォーマットに変換
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string objectToLogFormat(object str)
        {
            if (str == null)
                return "<null>";
            else if (str is string && str.Equals(string.Empty))
                return "<empty>";
            else
                return str.ToString();
        }
    }
}
