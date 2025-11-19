using System;
using Lexus.Omotenashi.BC9L09919Common.Constant;
using Lexus.Omotenashi.BC9L09919Common.Util;
using Lexus.Omotenashi.BC9L09919Common.BatchException;
using Lexus.Omotenashi.BC9L09919Biz;
using Lexus.Omotenashi.BC9L09919Biz.Models;
using Lexus.Omotenashi.BC9L09919Biz.Service;
using System.Collections.Generic;
using System.Text;
using Lexus.Omotenashi.BC9L09919DBAccess;
using Azure.Core;
using Azure.Identity;
using System.Threading.Tasks;
using System.Threading;

namespace Lexus.Omotenashi.L0Batch.BC9L09919
{
	public class ProxyExecute
	{
		private const string FUNC_ID = "BC9L09919";

		/// <summary>
		/// メイン処理
		/// </summary>
		/// <param name="args"></param>
		static async Task<int> Main(string[] args)
		{
			// ログ出力
			Log.Info(string.Format("Start."));

			Int32 code = Constant.EXIT_CODE.SYSTEM_ERR;
			string errMessage = string.Empty;

			try
			{
				// パラメータの取得およびフォーマットチェック
				BC9L09919ImportOptions options = BC9L09919ImportOptions.FromArgs(args);

				// サービス生成
				BC9L09919DbAccessContext dbContext = new BC9L09919DbAccessContext(FUNC_ID);
				BC9L09919ServiceContext context = new BC9L09919ServiceContext(FUNC_ID, dbContext);
				BC9L09919Service service = new BC9L09919Service(context);

				// パラメータチェック
				service.ValidateExeOptions(options);

				// App.Config設定値確認
				Dictionary<string, string> configs = service.ConfigValueCheck();

				// Azure証明書認証
				ClientCertificateCredential azureCredential = service.GetAzureCert(configs);

				// Azureトークンの取得
				AccessToken azureToken = await service.GetAzureToken(configs,azureCredential);

				// 現在日時の取得
				TimeZoneInfo jst = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
				DateTime nowJst = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, jst);

				// 取込対象販売店の取得
				// パラメータ指定がない場合はDBから取得
				List<string> targetHanbaiten = service.getTargetCdHanbaiten(options);

				// 取込対象テーブルIDの設定
				List<string> targetTblList = service.getTargetTbl(options);

				// 多重度の取得
				int maxTask = service.getMaxTask();

				// タイムアウト値取得
				int timeoutMinutes = int.Parse(configs["TIMEOUT_MINTUTES"]);
				var timeout = TimeSpan.FromMinutes(timeoutMinutes);

				// タイムアウトのカウント設定
				var cts = new CancellationTokenSource();
				cts.CancelAfter(timeout);
				var ct = cts.Token;

				// 非同期タスクの実行
				await BC9L09919TaskHelper.RunPerDealerTasks(targetHanbaiten, targetTblList, maxTask,options, nowJst, ct,azureCredential ,azureToken, configs);

				code = Constant.EXIT_CODE.SUCCESS;
				return code;
			}
			catch (BC9L09919Exception ex)
			{
				// エラーログ出力
				Log.Error(ex.ToString());
				code = ex.ExitCode;
				errMessage = ex.Message;
				return code;
			}
			catch (Exception ex)
			{
				// エラーログ出力
				Log.Error(ex.ToString());
				code = Constant.EXIT_CODE.SYSTEM_ERR;
				errMessage = ex.Message;
				return code;
			}
			finally
			{
				// 処理終了
				ProcessEnd(code, errMessage);
			};
		}

		/// <summary>
		/// プロセスの正常な終了処理を行う
		/// </summary>
		static void ProcessEnd(Int32 code, string errMessage = "")
		{

			StringBuilder sb = new StringBuilder();
			sb.Append(string.Format("End. ExitCode:{0} ", code.ToString()));
			if (code != Constant.EXIT_CODE.SUCCESS)
			{
				sb.Append("PubSub差分データ取り込み失敗");
			}
			else
			{
				sb.Append("PubSub差分データ取り込み成功");
			}
			Log.Info(sb.ToString());
			Environment.Exit(code);
		}
	}
}
