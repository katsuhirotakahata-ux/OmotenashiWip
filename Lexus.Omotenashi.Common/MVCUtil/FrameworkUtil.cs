using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Lexus.Omotenashi.Common.MVCUtil
{
    public static class FrameworkUtil
    {
        /// <summary>
        /// コントローラのクラス名から、プログラムID部分を取得する。
        /// </summary>
        /// <param name="className"></param>
        /// <returns></returns>
        public static string ClassNameToServiceName(string className)
        {
            string ret;
            string str1 = Regex.Replace(className, "Controller$", "");
            if (str1.Length < 9)
            {
                ret = str1;
            }
            else
            {
                ret = str1.Substring(0, 9);
            }

            return ret;
        }
    }
}
