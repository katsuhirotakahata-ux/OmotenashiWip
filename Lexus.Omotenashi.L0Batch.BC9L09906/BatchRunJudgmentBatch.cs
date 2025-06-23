using Lexus.Omotenashi.BC9L09906Biz;
using Lexus.Omotenashi.BC9L09906Biz.Models;
using Lexus.Omotenashi.BC9L09906Common.Util;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using System;
using System.Collections.Generic;
using System.Configuration;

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

            /// <summary>
            /// ai21運用情報連携登録IFのURL
            /// </summary>
            WebApiUrlAi21UnyoRenkei,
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
            BC9L09906ServiceContext context = new BC9L09906ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);

            try
            {
                // ai21疎通確認
                context.BC9L09906Service.TryConnectToAi21(model);

                // トランザクション開始
                context.Start();

                // ai21疎通結果登録
                context.BC9L09906Service.SaveConnectionResult(model);

                // WebAPI呼び出し用データ取得
                context.BC9L09906Service.SetAi21UnyoRenkeiData(model);

                // コミット、トランザクション閉じる
                context.Success();

                // WebAPI呼び出し(IC9L09911)
                var response = context.BC9L09906Service.CallWebApiAi21UnyoRenkei(model);
                if (response.Detail.ResultCode != EXIT_CODE.Success.ToString())
                {
                    LogUtil.ErrorOutNotSuccess(response.Detail.ResultCode, response.Detail.Message);
                }
            }
            catch (Exception ex)
            {
                LogUtil.ErrorOutException(ex);

                // ロールバック、トランザクション閉じる
                context.Abort();

                BatchExit(EXIT_CODE.SystemError);
            }

            //バッチ処理で発生したSQLログを同期書き込み
            LogManager.GetInstance().LogsWriteSync();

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
            // 設定値が不適切な場合に設定する
            string errVal = "";

            // ログ出力しないエラーメッセージ取得
            if (!ValidateNoLogErrMsg(model, ref errVal))
            {
                LogUtil.ErrorOutConfigNone("NoLogErrMsg", errVal);
                return EXIT_CODE.ConfigNone + (int)ERROR_ITEM_ID.NoLogErrMsg;
            }

            // ai21運用情報連携登録IFのURL取得
            if (!ValidateWebApiUrlAi21UnyoRenkei(model, ref errVal))
            {
                LogUtil.ErrorOutConfigNone("WebApiUrlAi21UnyoRenkei", errVal);
                return EXIT_CODE.ConfigNone + (int)ERROR_ITEM_ID.WebApiUrlAi21UnyoRenkei;
            }

            LogUtil.InfoOutValidateSuccess();
            return EXIT_CODE.Success;
        }

        /// <summary>
        /// 設定値「ログ出力しないエラーメッセージ」のチェックおよび取得を行う
        /// </summary>
        /// <param name="model"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        private static bool ValidateNoLogErrMsg(BC9L09906Model model, ref string errVal)
        {
            // ログ出力しないエラーメッセージ取得
            string NoLogErrMsg = ConfigurationManager.AppSettings["NoLogErrMsg"];

            // 項目自体がないときエラー
            if (NoLogErrMsg == null)
            {
                errVal = null;
                return false;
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

            return true;
        }

        /// <summary>
        /// 設定値「ai21運用情報連携登録IFのURL」のチェックおよび取得を行う
        /// </summary>
        /// <param name="model"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        private static bool ValidateWebApiUrlAi21UnyoRenkei(BC9L09906Model model, ref string errVal)
        {
            // ai21運用情報連携登録IFのURL取得
            string WebApiUrlAi21UnyoRenkei = ConfigurationManager.AppSettings["IC9L09911URL"];

            // 項目自体がないときエラー
            if (WebApiUrlAi21UnyoRenkei == null)
            {
                errVal = null;
                return false;
            }
            // 設定値が空のときエラー
            if (WebApiUrlAi21UnyoRenkei == "")
            {
                errVal = "";
                return false;
            }

            // チェックOKならモデルに設定
            model.WebApiUrlAi21UnyoRenkei = WebApiUrlAi21UnyoRenkei;

            return true;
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
