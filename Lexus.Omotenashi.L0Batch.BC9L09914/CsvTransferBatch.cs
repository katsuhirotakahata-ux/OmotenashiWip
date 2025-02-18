using System;
using System.Collections;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Lexus.Omotenashi.BC9L09914Common.Constant;
using Lexus.Omotenashi.BC9L09914Common.Util;
using Lexus.Omotenashi.BC9L09914Biz;
using Lexus.Omotenashi.BC9L09914Biz.Models;
using Lexus.Omotenashi.BC9L09914Biz.Service;
using System.Text;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using Lexus.Omotenashi.BC9L09914DBAccess.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Batch.BC9L09914
{
    public class ProxyExecute
    {
        private const string FUNC_ID = "BC9L09914";

        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args"></param>
        static async Task Main(string[] args)
        {
            // ログ出力
            Log.Info(string.Format("Start."));

            // パラメータ
            Int32 code = Constant.EXIT_CODE.SYSTEM_ERR;
            string errMessage = string.Empty;
            BC9L09914Model model = new BC9L09914Model();
            int maxRetries = 2;
            int attempt = 0;
            string csvPath = ConfigurationManager.AppSettings["CsvPath"];
            string fileName = "来店予約来店通知_" + DateTime.Now.ToString("yyyyMMdd");
            string csvfile = Path.Combine(csvPath, fileName + ".csv");
            try
            {
                BC9L09914ServiceContext context = new BC9L09914ServiceContext(FUNC_ID);
                //連携データをCSV形式で取得する
                string csvData = context.BC9L09914Service.GetCsvData();
                var data = Encoding.GetEncoding("Shift-jis").GetBytes(csvData);
                if (!Directory.Exists(csvPath))
                {
                    Directory.CreateDirectory(csvPath);
                }
                //CSVファイル作成
                File.WriteAllBytes(csvfile, data);
                while (attempt < maxRetries)
                {
                    try
                    {
                        attempt++;
                   await context.BC9L09914Service.Upload(fileName + ".csv", csvfile);
                       // 正常終了のコードを設定
                       code = Constant.EXIT_CODE.SUCCESS;
                        break;
                    }
                    catch (Exception ex)
                    {
                        if (attempt >= maxRetries)
                        {
                            code = Constant.EXIT_CODE.SYSTEM_ERR;
                            errMessage = ex.Message;
                            Log.Error(ExceptionMessage(code, ex.Message, ex.StackTrace));
                        }
                        else
                        {
                            Log.Info(string.Format("CSVアップロードを再試行します."));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
            finally
            {
                //ロカールのCSVファイルとzipファイルを削除
                if (File.Exists(csvfile))
                {
                    File.Delete(csvfile);
                }
                //バッチ処理で発生したSQLログを同期書き込み
                LogManager.GetInstance().LogsWriteSync();

                // プロセスの正常な終了処理を行う
                ProcessEnd(code, errMessage);
            }

        }

        /// <summary>
        /// 例外発生時のメッセージ生成
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <param name="stacktrace"></param>
        /// <returns></returns>
        static string ExceptionMessage(Int32 code, string msg, string stacktrace)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(FUNC_ID + " ExitCode:" + code.ToString() + " " + msg);
            sb.AppendLine(stacktrace);
            return sb.ToString();
        }

        /// <summary>
        /// プロセスの正常な終了処理を行う
        /// </summary>
        /// <param name="code"></param>
        static void ProcessEnd(Int32 code, string errMessage = "")
        {

            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("End. ExitCode:{0} ", code.ToString()));
            if (!errMessage.Equals(string.Empty))
                sb.Append(errMessage + "CSVアップロードに失敗しました.");

            Log.Info(sb.ToString());
            Environment.Exit(code);
        }
    }
}
