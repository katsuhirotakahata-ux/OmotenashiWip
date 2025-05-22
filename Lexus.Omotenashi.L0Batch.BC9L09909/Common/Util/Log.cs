using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using log4net;

namespace Lexus.Omotenashi.BC9L09909Common.Util
{
    /// <summary>
    /// ログ出力
    /// </summary>
    public class Log
    {
        public static void Trace(params object[] args)
        {
            _ = TraceAsync(args, LoggerProvider.GetLoginUserName());
        }

        private static async Task TraceAsync(object[] args, string loginUserName)
        {
            _ = Task.Run(() =>
            {
                string message = BuildMessage(args);
                log4net.ThreadContext.Properties["LoginUserName"] = loginUserName;
                LoggerProvider.GetTraceLogger().Debug(message);
                Console.WriteLine(message);
            });
        }

        public static void Info(params object[] args)
        {
            _ = InfoAsync(args, LoggerProvider.GetLoginUserName());
        }

        private static async Task InfoAsync(object[] args, string loginUserName)
        {
            _ = Task.Run(() =>
            {
                string message = BuildMessage(args);
                log4net.ThreadContext.Properties["LoginUserName"] = loginUserName;
                LoggerProvider.GetTraceLogger().Info(message);
                Console.WriteLine(message);
            });
        }

        public static void Warn(params object[] args)
        {
            _ = WarnAsync(args, LoggerProvider.GetLoginUserName());
        }

        private static async Task WarnAsync(object[] args, string loginUserName)
        {
            _ = Task.Run(() =>
            {
                string message = BuildMessage(args);
                log4net.ThreadContext.Properties["LoginUserName"] = loginUserName;
                LoggerProvider.GetTraceLogger().Warn(message);
                Console.Error.WriteLine(message);
            });
        }

        public static void Error(params object[] args)
        {
            _ = ErrorAsync(args, LoggerProvider.GetLoginUserName());
        }

        private static async Task ErrorAsync(object[] args, string loginUserName)
        {
            _ = Task.Run(() =>
            {
                string message = BuildMessage(args);
                log4net.ThreadContext.Properties["LoginUserName"] = loginUserName;
                LoggerProvider.GetTraceLogger().Error(message);
                Console.Error.WriteLine(message);
            });
        }

        public static void Fatal(params object[] args)
        {
            _ = FatalAsync(args, LoggerProvider.GetLoginUserName());
        }

        private static async Task FatalAsync(object[] args, string loginUserName)
        {
            _ = Task.Run(() =>
            {
                string message = BuildMessage(args);
                log4net.ThreadContext.Properties["LoginUserName"] = loginUserName;
                LoggerProvider.GetTraceLogger().Fatal(message);
                Console.Error.WriteLine(message);
            });
        }

        public static void TraceSQL(params object[] args)
        {
            _ = TraceSQLAsync(args, LoggerProvider.GetLoginUserName());
        }

        private static async Task TraceSQLAsync(object[] args, string loginUserName)
        {
            _ = Task.Run(() =>
            {
                string message = BuildMessageSQL(args);
                log4net.ThreadContext.Properties["LoginUserName"] = loginUserName;
                LoggerProvider.GetSqlLogger().Debug(message);
            });
        }

        private static string BuildMessage(object[] args)
        {
            StringBuilder sb = new StringBuilder();

            string appMessage = string.Join(";", args.Select((e) => e == null ? "<null>" : e.ToString()));
            sb.Append("\"" + appMessage.Replace("\"", "\"\"") + "\"");

            return sb.ToString();
        }

        private static string BuildMessageSQL(object[] args)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(string.Join(";", args.Select((e) => e == null ? "<null>" : e.ToString())));

            return sb.ToString();
        }
    }
}
