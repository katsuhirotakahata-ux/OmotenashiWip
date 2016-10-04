using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.Common.Util
{
    public static class Validator
    {
        /// <summary>
        /// 渡された文字列がShift-JISの範囲内であるかどうかを判定する。
        /// </summary>
        /// <param name="str">判定対象の文字列</param>
        /// <returns>Shift-JISで表現可能な場合にtrue</returns>
        static bool IsShiftJIS(string str)
        {
            bool ret = true;

            Encoding enc = Encoding.GetEncoding("shift_jis",
                new EncoderExceptionFallback(),
                new DecoderExceptionFallback());
            try
            {
                byte[] bytes = enc.GetBytes(str);
            }
            catch (EncoderFallbackException)
            {
                ret = false;
            }

            return ret;
        }

    }
}
