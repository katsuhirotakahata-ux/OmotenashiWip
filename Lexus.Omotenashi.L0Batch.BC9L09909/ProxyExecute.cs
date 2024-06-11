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
using Lexus.Omotenashi.BC9L09909Common.InException;
using System.Text;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;

namespace Lexus.Omotenashi.L0Batch.BC9L09909
{
    public class ProxyExecute
    {
        private const string FUNC_ID = "BC9L09909";

        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            // ログ出力
            Log.Info(string.Format("Start."));

            // パラメータ
            Int32 code = Constant.EXIT_CODE.SYSTEM_ERR;
            string errMessage = string.Empty;
            BC9L09909Model model = new BC9L09909Model();

            try
            {
                //サービスコンテキスト生成
                BC9L09909ServiceContext context = new BC9L09909ServiceContext(FUNC_ID);

                // パッチのパラメータチェック
                Log.Info(string.Format("パラメータチェック Start"));
                model = context.BC9L09909Service.ChkParameter(args, model);

                // 当日のおもてなしのスケジュールを確認する
                Log.Info(string.Format("オンライン チェック Start"));
                bool isOnline = context.BC9L09909Service.ChkOnOmtnsSchedule();

                // 外部バッチの実行チェック
                if (isOnline)
                {
                    // 外部バッチを代理実行する
                    Log.Info(string.Format("外部バッチ実行 Start filePath:{0}", model.BatchAbsolutePath));
                    Process proc = new Process();
                    proc.StartInfo.FileName = model.BatchAbsolutePath;
                    proc.Start();
                    proc.WaitForExit();
                    Log.Info(string.Format("外部バッチの実行が終了しました。バッチ名：{0}、終了コード：{1}", model.BatchRelativePath, proc.ExitCode.ToString()));
                }
                else 
                {
                    Log.Info(string.Format("外部バッチ実行しませんでした。", model.BatchAbsolutePath));
                }

                // 正常終了のコードを設定
                code = Constant.EXIT_CODE.SUCCESS;

            }
            catch (ParameterException ex)
            {
                code = ex.ExitCode;
                errMessage = ex.Message;
                Log.Error(exceptionMessage(code, ex.Message, ex.StackTrace));
            }
            catch (OmtnsScheduleException ex)
            {
                code = ex.ExitCode;
                errMessage = ex.Message;
                Log.Error(exceptionMessage(code, ex.Message, ex.StackTrace));
            }
            catch (Exception ex)
            {
                code = Constant.EXIT_CODE.SYSTEM_ERR;
                errMessage = ex.Message;
                Log.Error(exceptionMessage(code, ex.Message, ex.StackTrace));
            }
            finally
            {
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
        static string exceptionMessage(Int32 code, string msg, string stacktrace)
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
            sb.Append(string.Format("End. ExitCode:{0} " , code.ToString()));
            if (!errMessage.Equals(string.Empty))
                sb.Append(errMessage + " ");

            Log.Info(sb.ToString());
            Environment.Exit(code);
        }
    }
}
