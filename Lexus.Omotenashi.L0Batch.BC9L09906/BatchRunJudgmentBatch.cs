using System;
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
            LogUtil.InfoOutBatchStart();

            BC9L09906Model model = new BC9L09906Model();

            // 設定値のチェックおよび取得
            Int32 code = ValidateConfig(model);
            if (code != EXIT_CODE.Success)
            {
                BatchExit(code);
            }

            //サービスコンテキスト生成
            BC9L09906ServiceContext context = new BC9L09906ServiceContext(FUNC_ID);

            try
            {
                // トランザクション開始
                context.Start();

                // ai21疎通確認
                context.BC9L09906Service.TryConnectToAi21(model);

                // ai21疎通結果登録
                context.BC9L09906Service.SaveConnectionResult(model);

                // WebAPI呼び出し用データ取得
                context.BC9L09906Service.SetAi21UnyoRenkeiData(model);

                // コミット、トランザクション閉じる
                context.Success();

                // WebAPI呼び出し(IC9L09911)
                context.BC9L09906Service.CallWebApiAi21UnyoRenkei(model);
            }
            catch (Exception ex)
            {
                // ロールバック、トランザクション閉じる
                context.Abort();

                LogUtil.ErrorOutException(ex);
                BatchExit(EXIT_CODE.SystemError);
            }

            // バッチ処理終了
            BatchExit(EXIT_CODE.Success);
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
                LogUtil.ErrorOutConfigNone("NoLogErrMsg", null);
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

            LogUtil.InfoOutValidateSuccess();
            return EXIT_CODE.Success;
        }

        /// <summary>
        /// バッチ終了させる
        /// </summary>
        /// <param name="exitCode"></param>
        private static void BatchExit(Int32 exitCode)
        {
            LogUtil.InfoOutBatchEnd(exitCode, exitCode == EXIT_CODE.Success);
            Environment.Exit(exitCode);
        }
    }
}
