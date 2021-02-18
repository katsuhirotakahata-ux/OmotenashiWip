using System;
using FL_ONLN_FAIL = Lexus.Omotenashi.BC9L09906Common.Constant.L0Constant.TVWL041TConst.FL_ONLN_FAIL;

namespace Lexus.Omotenashi.BC9L09906Common.Util
{
    /// <summary>
    /// ログ出力に関するメソッド
    /// </summary>
    public class LogUtil
    {
        /// <summary>
        /// ログの頭に付ける
        /// </summary>
        private const string PREFIX = "ai21非稼働状態制御(取込) ";

        /// <summary>
        /// バッチ開始のログを出力
        /// </summary>
        /// <param name="args"></param>
        public static void InfoOutBatchStart()
        {
            var log = PREFIX + "Start batch BC9L09906";
            LogInfo(log);
        }

        /// <summary>
        /// 処理開始のログを出力
        /// </summary>
        /// <param name="name"></param>
        public static void InfoOutProcessStart(string name)
        {
            var log = PREFIX + name + "開始";
            LogInfo(log);
        }

        /// <summary>
        /// 処理開始のログを出力
        /// </summary>
        /// <param name="name"></param>
        public static void InfoOutValidateSuccess()
        {
            var log = PREFIX + "設定値/パラメータ取得成功";
            LogInfo(log);
        }

        /// <summary>
        /// 例外発生時のインフォログを出力
        /// </summary>
        /// <param name="errVal"></param>
        public static void InfoOutException(Exception ex)
        {
            var log = string.Format("{0} を検知しました。", ex.Message);
            LogInfo(log);
        }

        /// <summary>
        /// 疎通結果登録ログを出力
        /// </summary>
        /// <param name="name"></param>
        public static void InfoOutAddConnectionStatus(string after)
        {
            var log = PREFIX + "ai21疎通結果をOKで登録しました。";
            if (after == FL_ONLN_FAIL.NG)
            {
                log = PREFIX + "ai21疎通結果をNGで登録しました。";
            }
            LogInfo(log);
        }

        /// <summary>
        /// 疎通結果変更ログを出力
        /// </summary>
        /// <param name="name"></param>
        public static void InfoOutChangeConnectionStatus(string before, string after)
        {
            var log = PREFIX + "疎通結果がNGからOKに変わりました。";
            if (before == FL_ONLN_FAIL.OK && after == FL_ONLN_FAIL.NG)
            {
                log = PREFIX + "疎通結果がOKからNGに変わりました。";
            }
            LogInfo(log);
        }

        /// <summary>
        /// バッチ終了のログを出力
        /// </summary>
        /// <param name="args"></param>
        public static void InfoOutBatchEnd(Int32 exitCode, bool isSuccess)
        {
            var option = "";
            if (!isSuccess)
            {
                option = "(例外時)";
            }
            var log = string.Format(PREFIX + "End{0} batch BC9L09906 code:{1}", option, exitCode);

            LogInfo(log);
        }

        /// <summary>
        /// 設定値不足のログを出力
        /// </summary>
        /// <param name="errVal"></param>
        public static void ErrorOutConfigNone(string key, string errVal)
        {
            var outErrVal = "empty";
            if (errVal == null)
            {
                outErrVal = "null";
            }

            var log = string.Format("設定値が不足しています。 {0}:<{1}>", key, outErrVal);
            LogError(log);
        }

        /// <summary>
        /// 例外発生時のエラーログを出力
        /// </summary>
        /// <param name="errVal"></param>
        public static void ErrorOutException(Exception ex)
        {
            var log = string.Format("メッセージ:{0}, スタックトレース:{1}", ex.Message, ex.StackTrace);
            LogError(log);
        }

        /// <summary>
        /// 処理不成功時のログを出力
        /// </summary>
        /// <param name="errVal"></param>
        public static void ErrorOutNotSuccess(string code, string msg)
        {
            var log = string.Format("結果コード:{0} メッセージ:{1}", code, msg);
            LogError(log);
        }

        /// <summary>
        /// インフォログ出力
        /// </summary>
        /// <param name="log"></param>
        private static void LogInfo(string log)
        {
            ConsoleLog(log, "INFO ");
            Log.Info(log);
        }

        /// <summary>
        /// エラーログ出力
        /// </summary>
        /// <param name="log"></param>
        private static void LogError(string log)
        {
            ConsoleLog(log, "ERROR");
            Log.Error(log);
        }

        /// <summary>
        /// コンソールログ出力
        /// </summary>
        /// <param name="log"></param>
        private static void ConsoleLog(string log, string level)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}," + level + ":" + log, DateTime.Now);
        }
    }
}
