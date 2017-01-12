using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Common
{
    public static class Util
    {
        /// <summary>
        /// Null、空文字チェック
        /// </summary>
        /// <param name="str">対象文字列</param>
        /// <param name="isTrim">対象文字列をトリムしてからチェックするかどうか</param>
        /// <returns>Null、空文字の場合：true／それ以外：false</returns>
        public static bool IsNullOrEmpty(string str, bool isTrim = false)
        {
            var target = str;
            if (target == null) 
            {
                return true;
            }

            if (isTrim) 
            { 
                target = target.Trim(); 
            }
            return (target == string.Empty);
        }

        /// <summary>
        /// stringのnull値を文字列に変換
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string GetStringNullOrValue(string str)
        {
            return (str == null ? "null" : str);
        }
    }
}
