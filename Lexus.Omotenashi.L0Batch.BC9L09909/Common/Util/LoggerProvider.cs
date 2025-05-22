using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Globalization;
using log4net;

namespace Lexus.Omotenashi.BC9L09909Common.Util
{
    sealed class LoggerProvider
    {
        private static ILog logger = LogManager.GetLogger("TraceLogger");
        private static ILog sqlLogger = LogManager.GetLogger("SqlLogger");

        /// <summary>
        /// <see cref="LoggerProvider">LoggerProvicer</see>の
        /// スレッド毎に1つのインスタンスを保持
        /// </summary>
        /// <remarks>
        /// log4net.LogicalThreadContextのバグ回避のため
        /// log4net.ThreadContextを利用するので、
        /// スレッド毎にLoggerProviderを生成してlog4netの設定を行う。
        /// </remarks>
        [ThreadStatic]
        private static LoggerProvider instance = null;

        /// <summary>
        /// UserIDとLocalDateTimeを設定後にロガーを取得
        /// </summary>
        /// <returns>ロガー</returns>
        public static ILog GetTraceLogger()
        {
            if (LoggerProvider.instance == null)
            {
                LoggerProvider.instance = new LoggerProvider();
            }
            string userId = null;
            if (instance.userIdFunc != null)
            {
                userId = instance.userIdFunc();
            }
            if (!string.IsNullOrWhiteSpace(userId))
            {
                log4net.ThreadContext.Properties["LoginUserName"] = userId;
            }

            log4net.ThreadContext.Properties["LocalDateTime"] = GetLocalDateTimeAsString();

            return logger;
        }

        /// <summary>
        /// 作成されたインスタンスからUserIDを取得
        /// </summary>
        /// <returns>ロガー</returns>
        public static string GetLoginUserName()
        {
            if (LoggerProvider.instance == null)
            {
                LoggerProvider.instance = new LoggerProvider();
            }
            if (instance.userIdFunc != null)
            {
                return instance.userIdFunc();
            }
            return null;
        }

        /// <summary>
        /// UserIDとLocalDateTimeを設定後にSQL用ロガーを取得
        /// </summary>
        /// <returns>ロガー</returns>
        public static ILog GetSqlLogger()
        {
            if (LoggerProvider.instance == null)
            {
                LoggerProvider.instance = new LoggerProvider();
            }
            string userId = null;
            if (instance.userIdFunc != null)
            {
                userId = instance.userIdFunc();
            }
            if (!string.IsNullOrWhiteSpace(userId))
            {
                log4net.ThreadContext.Properties["LoginUserName"] = userId;
            }

            log4net.ThreadContext.Properties["LocalDateTime"] = GetLocalDateTimeAsString();

            return sqlLogger;
        }

        private Func<string> userIdFunc = null;

        public static void SetUserIdFunc(Func<string> func)
        {
            if (LoggerProvider.instance == null)
            {
                LoggerProvider.instance = new LoggerProvider();
            }
            LoggerProvider.instance.userIdFunc = func;
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <remarks>ProcessIDの値はここで設定</remarks>
        public LoggerProvider()
        {
            log4net.ThreadContext.Properties["ProcessID"] = Process.GetCurrentProcess().Id;
        }

        /// <summary>
        /// ログに出力するローカル時間を文字列として取得
        /// </summary>
        private static string GetLocalDateTimeAsString()
        {
            double utcTimeDiff = GetUtcTimeDiffFromSysParam();

            string ret = string.Empty;
            if (utcTimeDiff != double.MinValue)
            {
                ret = DateTime.UtcNow.
                    AddHours(utcTimeDiff).
                    ToString("yyyy/MM/dd HH:mm:ss.fff",
                             DateTimeFormatInfo.InvariantInfo);
            }
            return ret;
        }

        /// <summary>
        /// UTCと現地時間の差を返す。
        /// (TDISでは)システムパラメータのSYS_CONF.UTC_TIME_DIFFを取得
        /// </summary>
        private static double GetUtcTimeDiffFromSysParam()
        {
            return 9.0;
        }
    }
}
