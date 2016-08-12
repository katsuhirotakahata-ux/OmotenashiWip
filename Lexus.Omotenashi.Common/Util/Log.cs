using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading;
using System.Web;

namespace Lexus.Omotenashi.Common.Util
{
    /// <summary>
    /// ログ出力
    /// </summary>
    public class Log
    {
        /// <summary>
        /// ログレベル
        /// </summary>
        private enum LogLevelKind
        {
            Trace = 0,
            Info = 1,
            Error = 2
        }

        /// <summary>
        /// 設定ファイルのキーの接頭辞
        /// </summary>
        private const string Prefix = "Lexus.Omotenashi.Common.";

        /// <summary>
        /// イベントログソース名
        /// </summary>
        private static readonly string LogEventLogSource = ConfigurationManager.AppSettings[Prefix + "EventLog.Source"];

        /// <summary>
        /// ファイルログパス
        /// </summary>
        private static readonly string LogFileLogPath = ConfigurationManager.AppSettings[Prefix + "FileLog.Path"];

        /// <summary>
        /// ファイルログパス
        /// </summary>
        /// 
        private static readonly string LogFileLogPathSQL = ConfigurationManager.AppSettings[Prefix + "FileLog.Path"] + "SQL";

        /// <summary>
        /// ログ出力レベル
        /// </summary>
        /// <remarks>
        /// 0:エラー、情報、トレース
        /// 1:エラー、情報
        /// 2:エラー
        /// </remarks>
        private static readonly string LogLevel = ConfigurationManager.AppSettings[Prefix + "Level"];

        /// <summary>
        /// ファイルログ排他制御時間
        /// </summary>
        private static readonly int LogFileLogMaxWaitingTime = int.Parse(ConfigurationManager.AppSettings[Prefix + "FileLog.MaxWaitingTime"]);

        /// <summary>
        /// トレースログの出力
        /// </summary>
        /// <param name="args">オブジェクトリスト</param>
        public static void Trace(params object[] args)
        {
            if (!ShouldWrite(LogLevelKind.Trace))
            {
                return;
            }

            WriteFileLog(LogLevelKind.Trace, args);
        }

        /// <summary>
        /// トレースログの出力
        /// </summary>
        /// <param name="args">オブジェクトリスト</param>
        public static void TraceSQL(params object[] args)
        {
            if (!ShouldWrite(LogLevelKind.Trace))
            {
                return;
            }

            WriteFileLogForSQL(LogLevelKind.Trace, args);
        }


        /// <summary>
        /// 情報ログの出力
        /// </summary>
        /// <param name="args">オブジェクトリスト</param>
        public static void Info(params object[] args)
        {
            if (!ShouldWrite(LogLevelKind.Info))
            {
                return;
            }

            WriteFileLog(LogLevelKind.Info, args);
        }

        /// <summary>
        /// エラーログの出力
        /// </summary>
        /// <param name="args">オブジェクトリスト</param>
        public static void Error(params object[] args)
        {
            if (!ShouldWrite(LogLevelKind.Error))
            {
                return;
            }

            // TODO 検証環境テストするために
            // WriteEventLog(args);

            WriteFileLog(LogLevelKind.Error, args);
        }

        /// <summary>
        /// ログを出力すべきか判定する
        /// </summary>
        /// <param name="level">ログレベル</param>
        /// <returns>出力すべき場合はtrue、出力すべきでない場合はfalse。</returns>
        private static bool ShouldWrite(LogLevelKind level)
        {
            try
            {
                int writableLevel = int.Parse(LogLevel);
                switch (writableLevel)
                {
                    case 0:
                    case 1:
                    case 2:
                        return (int)level >= writableLevel;
                }
            }
            catch (Exception)
            {
            }
            return false;
        }

        /// <summary>
        /// イベントログの出力
        /// </summary>
        /// <param name="args">オブジェクトリスト</param>
        [DynamicSecurityMethod]
        private static void WriteEventLog(object[] args)
        {
            if (string.IsNullOrEmpty(LogEventLogSource))
            {
                return;
            }

            StackFrame stackFrame = new StackFrame(2);
            StringBuilder message = new StringBuilder(string.Format("Type:{0}\r\nMethod:{1}",
                stackFrame.GetMethod().ReflectedType.FullName, stackFrame.GetMethod().Name));
            if (args != null)
            {
                message.Append("\r\nMessage:\r\n");
                message.Append(string.Join("\r\n", args.Select((e) => e == null ? "<null>" : e.ToString())));
            }
            EventLog.WriteEntry(LogEventLogSource, message.ToString(), EventLogEntryType.Error, 1);
        }

        /// <summary>
        /// ファイルログの出力
        /// </summary>
        /// <param name="level">レベル</param>
        /// <param name="args">オブジェクトリスト</param>
        /// <param name="stackLevel">スタック遡及レベル</param>
        [DynamicSecurityMethod]
        private static void WriteFileLog(LogLevelKind level, object[] args)
        {
            if (string.IsNullOrEmpty(LogFileLogPath))
            {
                return;
            }

            using (Mutex mutex = new Mutex(false, LogFileLogPath.Replace("\\", "_")))
            {
                try
                {
                    if (!mutex.WaitOne(LogFileLogMaxWaitingTime))
                    {
                        return;
                    }
                }
                catch (AbandonedMutexException)
                {
                }

                try
                {
                    string path = LogFileLogPath + "." + DateTime.Now.ToString("yyyyMMdd") + ".log";
                    using (StreamWriter writer = new StreamWriter(path, true))
                    {
                        StackFrame stackFrame = new StackFrame(2);
                        StringBuilder message = new StringBuilder(string.Format("{0:yyyyMMddHHmmssfff},{1},{2},{3}.{4}",
                            DateTime.Now, level.ToString(), Thread.CurrentThread.ManagedThreadId,
                            stackFrame.GetMethod().ReflectedType.FullName, stackFrame.GetMethod().Name));
                        if (args != null)
                        {
                            message.Append(",");
                            message.Append(string.Join(";", args.Select((e) => e == null ? "<null>" : e.ToString())));
                        }

                        writer.WriteLine(message.ToString());
                    }
                }
                catch (Exception)
                {
                    // フォルダがない、ログファイルが排他的に開かれている、等。
                }

                mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// ファイルログの出力
        /// </summary>
        /// <param name="level">レベル</param>
        /// <param name="args">オブジェクトリスト</param>
        /// <param name="stackLevel">スタック遡及レベル</param>
        [DynamicSecurityMethod]
        private static void WriteFileLogForSQL(LogLevelKind level, object[] args)
        {
            if (string.IsNullOrEmpty(LogFileLogPathSQL))
            {
                return;
            }

            using (Mutex mutex = new Mutex(false, LogFileLogPathSQL.Replace("\\", "_")))
            {
                try
                {
                    if (!mutex.WaitOne(LogFileLogMaxWaitingTime))
                    {
                        return;
                    }
                }
                catch (AbandonedMutexException)
                {
                }

                try
                {
                    string path = LogFileLogPathSQL + "." + DateTime.Now.ToString("yyyyMMdd") + ".log";
                    using (StreamWriter writer = new StreamWriter(path, true))
                    {
                        StackFrame stackFrame = new StackFrame(2);
                        StringBuilder message = new StringBuilder(string.Format("{0:yyyyMMddHHmmssfff},{1},{2},{3}.{4}",
                            DateTime.Now, level.ToString(), Thread.CurrentThread.ManagedThreadId,
                            stackFrame.GetMethod().ReflectedType.FullName, stackFrame.GetMethod().Name));
                        if (args != null)
                        {
                            message.Append(",");
                            message.Append(string.Join(";", args.Select((e) => e == null ? "<null>" : e.ToString())));
                        }

                        writer.WriteLine(message.ToString());
                    }
                }
                catch (Exception)
                {
                    // フォルダがない、ログファイルが排他的に開かれている、等。
                }

                mutex.ReleaseMutex();
            }
        }
    }
}

namespace System.Security
{
    /// <summary>
    /// スタックフレームを正しく取得するために必要な属性
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
    internal sealed class DynamicSecurityMethodAttribute : Attribute
    {
    }
}
