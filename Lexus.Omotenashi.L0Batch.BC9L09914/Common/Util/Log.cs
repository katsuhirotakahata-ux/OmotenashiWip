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

namespace Lexus.Omotenashi.BC9L09914Common.Util
{
    /// <summary>
    /// ログ出力
    /// </summary>
    public class Log
    {
        public static void Trace(params object[] args)
        {
            string message = BuildMessage(args);

            LoggerProvider.GetTraceLogger().Debug(message);
            Console.WriteLine(message);
        }

        public static void Info(params object[] args)
        {
            string message = BuildMessage(args);

            LoggerProvider.GetTraceLogger().Info(message);
            Console.WriteLine(message);
        }

        public static void Warn(params object[] args)
        {
            string message = BuildMessage(args);

            LoggerProvider.GetTraceLogger().Warn(message);
            Console.Error.WriteLine(message);
        }

        public static void Error(params object[] args)
        {
            string message = BuildMessage(args);

            LoggerProvider.GetTraceLogger().Error(message);
            Console.Error.WriteLine(message);
        }

        public static void Fatal(params object[] args)
        {
            string message = BuildMessage(args);

            LoggerProvider.GetTraceLogger().Fatal(message);
            Console.Error.WriteLine(message);
        }

        public static void TraceSQL(params object[] args)
        {
            string message = BuildMessageSQL(args);

            LoggerProvider.GetSqlLogger().Debug(message);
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
