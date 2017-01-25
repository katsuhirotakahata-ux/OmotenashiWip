using System.Text.RegularExpressions;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L3Biz.Common
{
    public static class Util
    {

        #region "共通"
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
        #endregion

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

        #region 作業ステータス取得api
        public enum WorkStatus 
        {
            Error = -1,
            Wait = 11,
            Washing = 21,
            Wiping = 22,
            Maintenance = 23,
            Complete = 31
        }

        /// <summary>
        /// 各画面に表示する作業ステータスを名称変換
        /// </summary>
        /// <param name="cdWorkStatus"></param>
        /// <returns></returns>
        public static string GetWorkStatusName(string cdWorkStatus) 
        {
            string name = "";
            switch(cdWorkStatus)
            {
                case L3Constant.DB.CD_STTSWORK.WAIT:
                    name = "待ち";
                    break;
                case L3Constant.DB.CD_STTSWORK.WASHING:
                    name = "洗車中";
                    break;
                case L3Constant.DB.CD_STTSWORK.WIPING:
                    name = "拭上中";
                    break;
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE:
                    name = "整備中";
                    break;
                case L3Constant.DB.CD_STTSWORK.COMPLETE:
                    name = "完了";
                    break;
            }
            return name;
        }

        /// <summary>
        /// 各画面に表示する作業ステータスをプログラムIdxにする
        /// </summary>
        /// <param name="cdWorkStatus"></param>
        /// <returns></returns>
        public static WorkStatus GetWorkStatusIdx(string cdWorkStatus)
        {
            WorkStatus idx = WorkStatus.Error;
            switch (cdWorkStatus)
            {
                case L3Constant.DB.CD_STTSWORK.WAIT:
                    idx = WorkStatus.Wait;
                    break;
                case L3Constant.DB.CD_STTSWORK.WASHING:
                    idx = WorkStatus.Washing;
                    break;
                case L3Constant.DB.CD_STTSWORK.WIPING:
                    idx = WorkStatus.Wiping;
                    break;
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE:
                    idx = WorkStatus.Maintenance;
                    break;
                case L3Constant.DB.CD_STTSWORK.COMPLETE:
                    idx =  WorkStatus.Complete;
                    break;
            }
            return idx;
        }
        #endregion
    }
}
