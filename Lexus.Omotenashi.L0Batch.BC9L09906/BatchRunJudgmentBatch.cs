using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using Lexus.Omotenashi.BC9L09906Common.Util;
using Lexus.Omotenashi.BC9L09906Biz;
using Lexus.Omotenashi.BC9L09906Biz.Models;

namespace Lexus.Omotenashi.L0Batch.BC9L09906
{
    public class BatchRunJudgmentBatch
    {
        private const string FUNC_ID = "BC9L09906";

        /// <summary>
        /// 最大のバッチの同期対象日数
        /// </summary>
        private const int MAX_SYNC_DAYS = 30;

        /// <summary>
        /// 最大のリトライカウント
        /// </summary>
        public const int MAX_RETRY_CNT = 10;

        /// <summary>
        /// システムの終了コード
        /// </summary>
        public static class EXIT_CODE
        {
            /// <summary>
            /// 正常終了: 0
            /// </summary>
            public static readonly Int32 Success = 0;
            
            /// <summary>
            /// 設定値不足: 2000
            /// </summary>
            public static readonly Int32 ConfigNone = 2000;

            /// <summary>
            /// 設定値不正: 3000
            /// </summary>
            public static readonly Int32 ConfigInvalid = 3000;

            /// <summary>
            /// システムエラー: 9999
            /// </summary>
            public static readonly Int32 SystemError = 9999;
        }

        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L09906", DateTime.Now);

            Log.Info(string.Format("ai21非稼働状態制御(取込) Start. "));

            BC9L09906Model model = new BC9L09906Model();

            // 設定値のチェックおよび取得
            Int32 code = ValidateConfig(model);
            if (code != EXIT_CODE.Success)
            {
                Environment.Exit(code);
            }

            Log.Info(string.Format("ai21非稼働状態制御(取込) 設定値/パラメータ取得成功"));

            //サービスコンテキスト生成
            BC9L09906ServiceContext context = new BC9L09906ServiceContext(FUNC_ID);

            try
            {
                context.Start();

                // 該当会社コードのくり返し
                foreach (string cdkaisya in model.CdKaisyaAry)
                {
                    Log.Info(string.Format("ai21非稼働状態制御(取込) 該当会社コードのくり返し開始 cdkaisya:{0}", cdkaisya));

                    // ai21スケジュールを利用して、おもてなしスケジュールを更新する
                    context.BC9L09906Service.SyncOmtnsSchedules(cdkaisya, model);
                }

                // 該当会社コードの複数指定の場合
                if (model.CdKaisyaIsMultiple == true)
                {
                    Log.Info(string.Format("ai21非稼働状態制御(取込) 該当会社コードの集約開始"));

                    // おもてなしスケジュールを設定値「代表会社コード」と同一のレコードに集約する
                    context.BC9L09906Service.SummarizeOmtnsSchedules(model);
                }

                context.Success();
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                context.Abort();

                Int32 exitCode = EXIT_CODE.SystemError;
                foreach (DictionaryEntry de in e.Data)
                {
                    if (de.Key.ToString() == "ExitCode")
                    {
                        exitCode = Convert.ToInt32(de.Value);
                    }
                }
                Log.Info(string.Format("ai21非稼働状態制御(取込) End.(例外時) code:{0}", exitCode));
                Environment.Exit(exitCode);
            }

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L09906", DateTime.Now);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("ai21非稼働状態制御(取込) End. code:{0}", EXIT_CODE.Success));

            Environment.Exit(EXIT_CODE.Success);
        }

        /// <summary>
        /// 設定値のチェックおよび取得を行う
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        static Int32 ValidateConfig(BC9L09906Model model)
        {
            // 代表会社コードが空の場合
            string KaisyaCodeTop = ConfigurationManager.AppSettings["KaisyaCodeTop"];
            if (string.IsNullOrEmpty(KaisyaCodeTop))
            {
                Log.Error(string.Format("設定値が不足しています。 KaisyaCodeTop:"));
                return EXIT_CODE.ConfigNone;
            }
            // モデルに正常値をセット
            model.CdKaisyaTop = KaisyaCodeTop;

            // 該当会社コードが空の場合
            string KaisyaCode = ConfigurationManager.AppSettings["KaisyaCode"];
            if (string.IsNullOrEmpty(KaisyaCode))
            {
                Log.Error(string.Format("設定値が不足しています。 KaisyaCode:"));
                return EXIT_CODE.ConfigNone;
            }

            // 該当会社コードが空でない場合はリストに変換し、以降のチェックは配列に対して行う
            List<string> KaisyaCodeList = new List<string>(KaisyaCode.Split(','));

            // 該当会社コードに代表会社コードが含まれない場合
            if (!KaisyaCodeList.Contains(KaisyaCodeTop))
            {
                Log.Error(string.Format("設定値が不正です。(該当会社コードに代表会社コードが含まれない) KaisyaCode:{0}", KaisyaCode));
                return EXIT_CODE.ConfigInvalid;
            }

            // 該当会社コードに代表会社コードが複数含まれる場合
            if (KaisyaCodeList.Count(value => value == KaisyaCodeTop) > 1)
            {
                Log.Error(string.Format("設定値が不正です。(該当会社コードに代表会社コードが複数含まれる) KaisyaCode:{0},KaisyaCodeTop:{1}", KaisyaCode,KaisyaCodeTop));
                return EXIT_CODE.ConfigInvalid;
            }

            if (KaisyaCodeList.Count > 1)
            {
                // 該当会社コードの複数指定の場合(モデルに正常値をセット)
                model.CdKaisyaAry = KaisyaCodeList.ToArray();
                foreach (string cdKaisyaBuff in model.CdKaisyaAry)
                {
                    // 複数指定の中に空の会社コードが存在した場合
                    if (cdKaisyaBuff == "")
                    {
                        Log.Error(string.Format("設定値が不正です。(空の該当会社コードが存在する) KaisyaCode:{0}", KaisyaCode));
                        return EXIT_CODE.ConfigInvalid;
                    }
                }
                model.CdKaisyaIsMultiple = true;
            }
            else
            {
                // 該当会社コードの単数指定の場合(モデルに正常値をセット)
                model.CdKaisyaAry = new string[1] {KaisyaCode};
                model.CdKaisyaIsMultiple = false;
            }

            // バッチの同期対象日数が空の場合
            string BatchSyncDaysStr = ConfigurationManager.AppSettings["BatchSyncDays"];
            if (string.IsNullOrEmpty(BatchSyncDaysStr))
            {
                Log.Error(string.Format("設定値が不足しています。 BatchSyncDays:"));
                return EXIT_CODE.ConfigNone;
            }

            // バッチの同期対象日数が数値以外の場合
            int BatchSyncDays;
            if (!int.TryParse(BatchSyncDaysStr, out BatchSyncDays))
            {
                Log.Error(string.Format("設定値が不正です。 BatchSyncDays:{0}", BatchSyncDaysStr));
                return EXIT_CODE.ConfigInvalid;
            }

            // バッチの同期対象日数が範囲外の場合
            if (BatchSyncDays < 0 || MAX_SYNC_DAYS < BatchSyncDays)
            {
                Log.Error(string.Format("設定値が不正(範囲外)です。 BatchSyncDays:{0}", BatchSyncDays));
                return EXIT_CODE.ConfigInvalid;
            }
            // モデルに正常値をセット
            model.BatchSyncDays = BatchSyncDays;

            // リトライカウントが空の場合
            string RetryCountStr = ConfigurationManager.AppSettings["RetryCount"];
            if (string.IsNullOrEmpty(RetryCountStr))
            {
                Log.Error(string.Format("設定値が不足しています。 RetryCount:"));
                return EXIT_CODE.ConfigNone;
            }

            // リトライカウントが数値以外の場合
            int RetryCount;
            if (!int.TryParse(RetryCountStr, out RetryCount))
            {
                Log.Error(string.Format("設定値が不正です。 RetryCount:{0}", RetryCountStr));
                return EXIT_CODE.ConfigInvalid;
            }

            // リトライカウントが範囲外の場合
            if (RetryCount < 0 || MAX_RETRY_CNT < RetryCount)
            {
                Log.Error(string.Format("設定値が不正(範囲外)です。 RetryCount:{0}", RetryCount));
                return EXIT_CODE.ConfigInvalid;
            }
            // モデルに正常値をセット
            model.RetryCount = RetryCount;

            // TNSリスナーエラーコードが空の場合
            string TnsLstnrErrCode = ConfigurationManager.AppSettings["TnsLstnrErrCode"];
            if (string.IsNullOrEmpty(TnsLstnrErrCode))
            {
                Log.Error(string.Format("設定値が不足しています。 TnsLstnrErrCode:"));
                return EXIT_CODE.ConfigNone;
            }
            // モデルに正常値をセット
            model.TnsLstnrErrCode = TnsLstnrErrCode;

            return EXIT_CODE.Success;
        }
    }
}
