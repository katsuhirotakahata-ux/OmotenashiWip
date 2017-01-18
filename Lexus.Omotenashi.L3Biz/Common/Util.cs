using System.Text.RegularExpressions;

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
        public static string GetStringNullOrValue(string str)
        {
            return (str == null ? "null" : str);
        }

        /// <summary>
        /// 短縮形車名の正規表現
        /// </summary>
        private static Regex vnPattern = new Regex("^[a-zA-Z]+");

        /// <summary>
        /// 車名から短縮形を取得
        /// </summary>
        /// <param name="longName"></param>
        /// <returns></returns>
        public static string GetShortenVehicleModelName(string longName)
        {
            if (string.IsNullOrEmpty(longName))
                return longName;

            var match = vnPattern.Match(longName);
            if (match.Success)
            {
                return match.Value;
            }
            else
            {
                return longName;
            }
        }
    }
}
