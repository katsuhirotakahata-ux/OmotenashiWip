using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Configuration;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Common
{
    public static class Util
    {
        /// <summary>
        /// オブジェクトをStringに変換する
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string CnvObjectToString(object obj)
        {
            return (obj == null ? "null" : obj.ToString());
        }

        /// <summary>
        /// 文字列をログ出力用に変換する
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string StringToLogFormat(string str)
        {
            if (str == null)
                return "<null>";
            else if (str.Equals(string.Empty))
                return "<empty>";
            else
                return str;
        }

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
        /// 対象データがnull または string.Emptyの時は半角スペースを入れる
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static string CnvNullToString(string val)
        {
            string ret = " ";
            if (string.IsNullOrEmpty(val) == false)
            {
                ret = val;
            }
            return ret;
        }

        /// <summary>
        /// 0000(時間)を----に変換する
        /// </summary>
        /// <param name="str">対象文字列</param>
        /// <param name="isTrim">対象文字列をトリムしてからチェックするかどうか</param>
        /// <returns>Null、空文字の場合：true／それ以外：false</returns>
        public static string cnvTime0000(string strTime, bool Delimiter = false)
        {
            if (strTime == null)
                return string.Empty;

            if (strTime.Length != 4)
                return strTime;

            string val = strTime.Replace("0000", "----");

            if (Delimiter == true)
                val = strTime.Substring(0, 2) + ":" + strTime.Substring(2, 2);

            return val;
        }

        /// <summary>
        /// DBの時間(string)で登録している項目を表示用に変換する
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string CnvDBTimeToString(string strTime)
        {
            string cnvStr = strTime;

            if (strTime == null)
                return cnvStr;

            if (strTime.Length != 4)
                return cnvStr;

            int work = 0;
            if (int.TryParse(strTime, out work) == false)
                return cnvStr;

            // hh:ss
            return strTime.Substring(0, 2) + ":" + strTime.Substring(2, 2);
        }

        /// <summary>
        /// DBの日付(string)で登録している項目を表示用に変換する
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string CnvDBDateToString(string strDate, string Delimiter = "/", bool isZero = true)
        {
            string cnvStr = strDate;

            if (strDate == null)
                return cnvStr;

            int work = 0;
            if (int.TryParse(strDate, out work) == false)
                return cnvStr;

            switch (strDate.Length)
            {
                case 4:
                    // MM/dd
                    cnvStr = strDate.Substring(0, 2) + Delimiter + strDate.Substring(2, 2);
                    break;
                case 8:
                    // yyyy/MM/dd
                    cnvStr = strDate.Substring(0, 4) + Delimiter + strDate.Substring(4, 2) + Delimiter + strDate.Substring(6, 2);
                    break;
            }

            return cnvStr;
        }

        /// <summary>
        /// 日付文字列と時刻文字列からDateTimeを生成する
        /// </summary>
        /// <param name="dd"></param>
        /// <param name="tm"></param>
        /// <returns></returns>
        public static DateTime? ConvDbDate(string dd, string tm)
        {
            var date = dd ?? string.Empty;
            var time = tm ?? string.Empty;
            DateTime dateTime = DateTime.MaxValue;
            if (DateTime.TryParseExact(date + time, "yyyyMMddHHmm", new CultureInfo("ja-JP"), DateTimeStyles.None, out dateTime))
                return dateTime;
            else
                return null;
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

        /// <summary>
        /// CommonParameterからCommonKeyを生成
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public static CommonKey ToCommonKey(this CommonParameter cp)
        {
            var ck = new CommonKey();
            ck.KaisyaCd = cp.cdKaisya;
            ck.TenpoCd = cp.cdTenpo;
            return ck;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="gBlock"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static int? GetDbSettingInt(this CommonParameter cp, string gBlock, string code)
        {
            int val = 0;
            if (Int32.TryParse(cp.GetDbSettingVal(gBlock, code), out val))
                return val;
            else
                return null;
        }

        /// <summary>
        /// メモ内容のコンバート処理
        /// </summary>
        /// <param name="memo"></param>
        /// <returns></returns>
        public static string cnvMemo(string memo) 
        {
            return Util.ReplaceString(memo, "&#44;");
        }

        /// <summary>
        /// 対象の文字を置換する
        /// </summary>
        /// <param name="val"></param>
        /// <param name="target"></param>
        /// <param name="loopmax"></param>
        /// <returns></returns>
        public static string ReplaceString(string val, string target, int loopmax = 100) 
        {
            int loop = 0;
            string workVal = val;
            while (true)
            {
                // 空文字 or null は処理しない
                if (string.IsNullOrEmpty(val)) break;

                // カンマ文字が無いか探す
                int idx = workVal.IndexOf(target);

                // カンマが見つからなかったら処理しない
                if (idx == -1) break;

                // カンマに置換する
                workVal = workVal.Substring(0, idx) + ','
                        + workVal.Substring(idx + target.Length, (workVal.Length) - (idx + target.Length));

                loop++;
                if (loop > loopmax) break;
            }

            return workVal;
        }



        /// <summary>
        /// 画像のURL取得
        /// </summary>
        /// <param name="aImg"></param>
        /// <returns></returns>
        public static string GetImagePath(string aImg)
        {
            string rImg = PgConst.NO_IMAGE;
            if (aImg != null &&
                ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE] != null)
            {
                rImg = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE] + aImg;
            }
            return rImg;
        }

    }
}
