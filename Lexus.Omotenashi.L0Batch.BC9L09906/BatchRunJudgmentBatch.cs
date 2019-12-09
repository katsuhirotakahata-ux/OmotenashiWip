using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace Lexus.Omotenashi.L0Batch.BC9L09906
{
    public class BatchRunJudgmentBatch
    {
        private const string FUNC_ID = "BC9L09906";

        public static class RESULT_CODE
        {
            /// <summary>
            /// BatRequest: 400
            /// </summary>
            public static readonly Int32 BatRequest = 400;
            /// <summary>
            /// InternalError: 500
            /// </summary>
            public static readonly Int32 InternalError = 500;
        }

        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L09906", DateTime.Now);

            Log.Info(string.Format("BatchRunJudgmentBatch Start. "));

            BC9L09906Model model = new BC9L09906Model();

            // パラメータをチェック
            Int32 code = ValidParam(args);
            if (code != 0)
            {
                Environment.Exit(code);
            }

            // パラメータをモデルにセット
            model.BatchName = args[0];
            model.FlgUpdate = args[1] == "1" ? true : false;

            //サービスコンテキスト生成
            L0ServiceContext context = new L0ServiceContext(FUNC_ID);

            //configから設定値を取得しモデルにセット
            model.CdKaisya = ConfigurationManager.AppSettings["KaisyaCode"];
            model.BatchPath = ConfigurationManager.AppSettings["BatchRelativePath:" + model.BatchName];
            model.BatchSyncDays = int.Parse(ConfigurationManager.AppSettings["BatchSyncDays"]);
            if (model.BatchSyncDays < 0)
            {
                Log.Error(string.Format("BatchRunJudgmentBatch Invalid config. BatchSyncDays:{0}", model.BatchSyncDays));
                Environment.Exit(RESULT_CODE.BatRequest);
            }

            // 更新フラグ:ON の場合
            if (model.FlgUpdate)
            {
                try
                {
                    // ai21スケジュールを利用して、おもてなしスケジュールを更新する
                    context.BC9L09906.SyncOmtnsSchedules(model.CdKaisya, model.BatchSyncDays);
                }
                catch (Exception e)
                {
                    bool isLoggedOnceExp = false;
                    foreach (DictionaryEntry de in e.Data)
                    {
                        if (de.Key.ToString() == "IsLoggedOnce")
                            isLoggedOnceExp = true;
                    }

                    if (isLoggedOnceExp == true)
                    {
                        // 想定内の例外は正常終了とする。
                        Environment.Exit(0);
                    }
                    else
                    {
                        Log.Error(e.Message);
                        Log.Error(e.StackTrace);
                        Environment.Exit(RESULT_CODE.InternalError);
                    }
                }
            }

            try
            {
                // 当日のおもてなしのスケジュールを確認する
                if (context.BC9L09906.CheckOnOmtnsSchedule(model.CdKaisya))
                {
                    // 接続確認のため ai21 へ接続するメソッドを呼び出す
                    // 接続失敗時は catch 句に入る。オンスケジュールにも関わらず、接続が失敗した場合はエラーログを出力する。
                    context.BC9L09906.GetAi21Schedules(model.CdKaisya, model.BatchSyncDays);

                    // パラメータで受け取ったバッチPGを代理実行する
                    Process proc = new Process();
                    proc.StartInfo.FileName = GetProxyPgFilePath(model.BatchPath);
                    proc.Start();
                    proc.WaitForExit();
                    code = proc.ExitCode;
                }
            }
            catch (Exception e)
            {
                Log.Error(string.Format("BatchRunJudgmentBatch Proxy excute exception. e.Message:{0}", e.Message));
                Log.Error(e.StackTrace);
                Environment.Exit(RESULT_CODE.InternalError);
            }

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L09906", DateTime.Now);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("BatchRunJudgmentBatch End. "));

            Environment.Exit(code);
        }

        /// <summary>
        /// パラメータのチェックを行う
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        static Int32 ValidParam(string[] args)
        {
            // パラメータが足りない
            if (args.Length != 2)
            {
                Log.Error(string.Format("BatchRunJudgmentBatch Invalid parameter. args.Length:{0}", args.Length));
                return RESULT_CODE.BatRequest;
            }

            if (String.IsNullOrEmpty(args[0]))
            {
                Log.Error(string.Format("BatchRunJudgmentBatch Invalid parameter. args[0]:{0}", args[0]));
                return RESULT_CODE.BatRequest;
            }

            if (String.IsNullOrEmpty(args[1]))
            {
                Log.Error(string.Format("BatchRunJudgmentBatch Invalid parameter. args[1]:{0}", args[1]));
                return RESULT_CODE.BatRequest;
            }

            int flUpdate = 0;
            if (!int.TryParse(args[1], out flUpdate))
            {
                Log.Error(string.Format("BatchRunJudgmentBatch Invalid parameter. args[1]:{0}", args[1]));
                return RESULT_CODE.BatRequest;
            }
            return 0;
        }

        /// <summary>
        /// 代理実行する PG のフルパスを取得する
        /// </summary>
        /// <param name="relativePath"></param>
        /// <returns></returns>
        static string GetProxyPgFilePath(string relativePath)
        {
            string proxyPgFilePath = "";

            Assembly assembly = Assembly.GetEntryAssembly();

            string pgFilePath = assembly.Location;
            string pgDirPath = Path.GetDirectoryName(pgFilePath);
            string pgUpperDirPath = pgDirPath.Substring(0, pgDirPath.LastIndexOf(@"\") + 1);

            proxyPgFilePath = Path.Combine(pgUpperDirPath, relativePath);
            Log.Info(proxyPgFilePath);

            return proxyPgFilePath;
        }
    }
}
