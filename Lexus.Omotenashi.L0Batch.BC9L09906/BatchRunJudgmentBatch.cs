using System;
using System.Collections.Generic;
using System.Configuration;
using Lexus.Omotenashi.BC9L09906Common.Util;
using Lexus.Omotenashi.BC9L09906Biz;
using Lexus.Omotenashi.BC9L09906Biz.Models;
using L0Constant = Lexus.Omotenashi.BC9L09906Common.Constant.L0Constant;

namespace Lexus.Omotenashi.L0Batch.BC9L09906
{
    public class BatchRunJudgmentBatch
    {
        private const string FUNC_ID = "BC9L09906";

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
            /// システムエラー: 9999
            /// </summary>
            public static readonly Int32 SystemError = 9999;
        }

        /// <summary>
        /// エラー項目Id
        /// </summary>
        private enum ERROR_ITEM_ID
        {
            /// <summary>
            /// ログ出力しないエラーメッセージ
            /// </summary>
            NoLogErrMsg = 1,
        }

        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L09906", DateTime.Now);

            Log.Info(L0Constant.LOG_PREFIX + "Start. ");

            BC9L09906Model model = new BC9L09906Model();

            // 設定値のチェックおよび取得
            Int32 code = ValidateConfig(model);
            if (code != EXIT_CODE.Success)
            {
                FinishWithFail(code);
            }

            //サービスコンテキスト生成
            BC9L09906ServiceContext context = new BC9L09906ServiceContext(FUNC_ID);

            try
            {
                context.Start();

                // ai21疎通確認
                context.BC9L09906Service.TryConnectToAi21(model);

                // ai21疎通結果登録
                context.BC9L09906Service.SaveConnectionResult(model);

                // WebAPI呼び出し(IC9L30326)

                context.Success();
            }
            catch (Exception ex)
            {
                context.Abort();

                Log.Error(string.Format("ErrMsg:{0}, StackTrace:{1}", ex.Message, ex.StackTrace));
                FinishWithFail(EXIT_CODE.SystemError);
            }

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L09906", DateTime.Now);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format(L0Constant.LOG_PREFIX + "End. code:{0}", EXIT_CODE.Success));

            Environment.Exit(EXIT_CODE.Success);
        }

        /// <summary>
        /// 設定値のチェックおよび取得を行う
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        static Int32 ValidateConfig(BC9L09906Model model)
        {
            // ログ出力しないエラーメッセージ取得
            string NoLogErrMsg = ConfigurationManager.AppSettings["NoLogErrMsg"];

            // 項目自体がないときエラー
            if (NoLogErrMsg == null)
            {
                Log.Error(L0Constant.LOG_PREFIX + "設定値が不足しています。 NoLogErrMsg:<null>");
                return EXIT_CODE.ConfigNone + (int)ERROR_ITEM_ID.NoLogErrMsg;
            }

            // チェックOKならモデルに設定
            if (NoLogErrMsg == "")
            {
                model.NoLogErrMsgList = new List<string>();
            }
            else
            {
                model.NoLogErrMsgList = new List<string>(NoLogErrMsg.Split(','));
            }

            Log.Info(L0Constant.LOG_PREFIX + "設定値/パラメータ取得成功");
            return EXIT_CODE.Success;
        }

        /// <summary>
        /// 異常終了させる
        /// </summary>
        /// <param name="exitCode"></param>
        private static void FinishWithFail(Int32 exitCode)
        {
            Log.Info(string.Format(L0Constant.LOG_PREFIX + "End.(例外時) code:{0}", exitCode));
            Environment.Exit(exitCode);
        }
    }
}
