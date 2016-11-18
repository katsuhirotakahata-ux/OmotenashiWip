using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Lexus.Omotenashi.Common.Util
{
    public static class Validator
    {
        /// <summary>
        /// 渡された文字列がShift-JISの範囲内であるかどうかを判定する。
        /// </summary>
        /// <param name="str">判定対象の文字列</param>
        /// <returns>Shift-JISで表現可能な場合にtrue</returns>
        public static bool IsShiftJIS(string srcStr)
        {
            string[] badChars;

            return IsShiftJIS(srcStr, out badChars);
        }

        /// <summary>
        /// 渡された文字列がShift-JISの範囲内であるかどうかを判定する。
        /// 範囲外の文字は出力引数に配列として返す。
        /// </summary>
        /// <param name="str">判定対象の文字列</param>
        /// <param name="badChars">Shift-JIS範囲外の文字列の配列</param>
        /// <returns>Shift-JISで表現可能な場合にtrue</returns>
        /// 
        public static bool IsShiftJIS(string srcStr, out string[] badChars)
        {
            Encoding enc = Encoding.GetEncoding("shift_jis");
            byte[] bytes = enc.GetBytes(srcStr);
            string sjisStr = enc.GetString(bytes);

            if (sjisStr != srcStr)
            {
                var badCharList = new List<string>();
                for (int i = 0; i < srcStr.Length; i++)
                {
                    if (srcStr[i] != sjisStr[i])
                    {
                        string badChar = StringInfo.GetNextTextElement(srcStr, i);
                        badCharList.Add(badChar);
                        i += badChar.Length - 1;
                    }
                }
                badChars = badCharList.ToArray();

                return false;
            }
            else
            {
                badChars = null;
                return true;
            }
        }
    }
}
