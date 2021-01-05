using System;
using System.Collections;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Lexus.Omotenashi.BC9L09909Common.Constant;
using Lexus.Omotenashi.BC9L09909Common.Util;
using Lexus.Omotenashi.BC9L09909Biz;
using Lexus.Omotenashi.BC9L09909Biz.Models;
using Lexus.Omotenashi.BC9L09909Biz.Service;

namespace Lexus.Omotenashi.L0Batch.BC9L09909
{
    public class ProxyExecute
    {
        private const string FUNC_ID = "BC9L09909";

        /// <summary>
        /// 正しい実行パラメータの数
        /// </summary>
        private const int PARAMETER_CNT = 1;

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class EXIT_CODE
        {
            /// <summary>
            /// 正常終了: 0
            /// </summary>
            public static readonly Int32 Success = 0;

            /// <summary>
            /// 実行ﾊﾟﾗﾒｰﾀ不足: 1000
            /// </summary>
            public static readonly Int32 ParameterNone = 1000;

            /// <summary>
            /// 設定値不足: 2000
            /// </summary>
            public static readonly Int32 ConfigNone = 2000;

            /// <summary>
            /// 設定値不正: 3000
            /// </summary>
            public static readonly Int32 ConfigInvalid = 3000;

            /// <summary>
            /// DB値不正: 5000
            /// </summary>
            public static readonly Int32 DbValueInvalid = 5000;

            /// <summary>
            /// DB値不足: 6000
            /// </summary>
            public static readonly Int32 DbValueNone = 6000;

            /// <summary>
            /// InternalError: 9999
            /// </summary>
            public static readonly Int32 SystemError = 9999;
        }

        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L09909", DateTime.Now);

            Log.Info(string.Format("ai21非稼働状態制御(実行) Start. "));

            //サービスコンテキスト生成
            BC9L09909ServiceContext context = new BC9L09909ServiceContext(FUNC_ID);

            BC9L09909Model model = new BC9L09909Model();

            // パラメータ数のチェック
            Log.Info(string.Format("ai21非稼働状態制御(実行) パラメータ数チェック開始"));
            if (args.Length != PARAMETER_CNT)
            {
                Log.Error(string.Format("パラメータ数が不正です。 args:{0}", String.Join(" ", args)));
                Environment.Exit(EXIT_CODE.ParameterNone);
            }
            model.BatchName = args[0];

            // 設定値のチェックと取得
            Int32 code = ValidateConfig(model);
            if (code != EXIT_CODE.Success)
            {
                Environment.Exit(code);
            }

            // 設定値マスタ値のチェックと取得
            code = ValidateSettingMaster(context, model);
            if (code != EXIT_CODE.Success)
            {
                Environment.Exit(code);
            }

            // ai21稼働開始時間の確認
            Log.Info(string.Format("ai21非稼働状態制御(実行) ai21稼働開始時間チェック開始 Ai21StartTime:{0}", model.Ai21StartTime));
            if (int.Parse(DateTime.Now.ToString("HHmm")) < int.Parse(model.Ai21StartTime))
            {
                // 現在時刻がai21稼働開始時間よりも前の場合、プロセスの正常な終了処理を行う
                ProcessNormalEnd(EXIT_CODE.Success);
            }

            bool CanExecute = false;

            try
            {
                // 当日のおもてなしのスケジュールを確認する
                CanExecute = context.BC9L09909Service.CheckOnOmtnsSchedule(model.CdKaisyaTop);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                Int32 exitCode = EXIT_CODE.SystemError;
                foreach (DictionaryEntry de in e.Data)
                {
                    if (de.Key.ToString() == "ExitCode")
                    {
                        exitCode = Convert.ToInt32(de.Value);
                    }
                }
                Environment.Exit(exitCode);
            }

            if (CanExecute == true)
            {
                // 外部バッチを代理実行する
                Log.Info(string.Format("ai21非稼働状態制御(実行) 外部バッチ代理実行開始 filePath:{0}", GetProxyPgFilePath(model.BatchPath)));
                Process proc = new Process();
                proc.StartInfo.FileName = GetProxyPgFilePath(model.BatchPath);
                proc.Start();
                proc.WaitForExit();
            }

            // プロセスの正常な終了処理を行う
            ProcessNormalEnd(code);
        }

        /// <summary>
        /// 設定値のチェックおよび取得を行う
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        static Int32 ValidateConfig(BC9L09909Model model)
        {
            Log.Info(string.Format("ai21非稼働状態制御(実行) 設定値チェック開始"));

            // 代表会社コードが空の場合
            string KaisyaCodeTop = ConfigurationManager.AppSettings["KaisyaCodeTop"];
            if (string.IsNullOrEmpty(KaisyaCodeTop))
            {
                Log.Error(string.Format("設定値が不足しています。 KaisyaCodeTop:"));
                return EXIT_CODE.ConfigNone;
            }
            // モデルに正常値をセット
            model.CdKaisyaTop = KaisyaCodeTop;

            // 外部バッチの相対パスが外部バッチ名を利用して取得できない場合
            string batchPath = ConfigurationManager.AppSettings["BatchRelativePath:" + model.BatchName];
            if (string.IsNullOrEmpty(batchPath))
            {
                Log.Error(string.Format("設定値が不足しています。 BatchRelativePath:{0}", batchPath));
                return EXIT_CODE.ConfigNone;
            }

            // 外部バッチの相対パスを利用して、外部バッチ名の存在を確認する。外部バッチがない場合
            string batchFillPath = GetProxyPgFilePath(batchPath);
            if (!File.Exists(batchFillPath))
            {
                Log.Error(string.Format("設定値が不正です。(外部バッチなし) batchFillPath:{0}", batchFillPath));
                return EXIT_CODE.ConfigInvalid;
            }

            // モデルに正常値をセット
            model.BatchPath = batchPath;

            return EXIT_CODE.Success;
        }

        /// <summary>
        /// 設定値マスタ値のチェックおよび取得を行う
        /// </summary>
        /// <param name="context"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        static Int32 ValidateSettingMaster(BC9L09909ServiceContext context, BC9L09909Model model)
        {
            Log.Info(string.Format("ai21非稼働状態制御(実行) 設定値マスタ値チェック開始"));

            try
            {
                //設定値マスタからai21稼働開始時間を取得
                SettingMasterModel setting = context.SettingMaster.GetSettingMaster(
                    model.CdKaisyaTop,
                    L0Constant.TVWL003MConst.CommonCdTenpo,
                    L0Constant.TVWL003MConst.L0.CdGmBlock,
                    L0Constant.TVWL003MConst.L0.Ai21StartTime.CdSetting);

                // ai21稼働開始時間が取得出来なかった場合
                if (setting == null || String.IsNullOrEmpty(setting.SettingValue))
                {
                    Log.Error(string.Format("DB値が不足しています。 Ai21StartTime:"));
                    return EXIT_CODE.DbValueNone;
                }

                // ai21稼働開始時間を時刻に変換出来なかった場合
                string ai21StartTime = setting.SettingValue;
                DateTime dateValue;
                string dateString = string.Format("2000-01-01 {0}:{1}:00", ai21StartTime.Substring(0, 2), ai21StartTime.Substring(2, 2));
                if (!DateTime.TryParse(dateString, out dateValue))
                {
                    Log.Error(string.Format("DB値が不正です。 Ai21StartTime:{0}", ai21StartTime));
                    Environment.Exit(EXIT_CODE.DbValueInvalid);
                }

                // モデルに正常値をセット
                model.Ai21StartTime = ai21StartTime;
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return EXIT_CODE.SystemError;
            }

            return EXIT_CODE.Success;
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

            return proxyPgFilePath;
        }

        /// <summary>
        /// プロセスの正常な終了処理を行う
        /// </summary>
        /// <param name="code"></param>
        static void ProcessNormalEnd(Int32 code)
        {
            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L09909", DateTime.Now);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("ai21非稼働状態制御(実行) End. code:{0}", code));

            Environment.Exit(code);
        }
    }
}
