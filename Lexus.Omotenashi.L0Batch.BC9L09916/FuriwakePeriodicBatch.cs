using System;
using System.Configuration;
using Lexus.Omotenashi.BC9L09916Common.Constant;
using Lexus.Omotenashi.BC9L09916Common.Util;
using Lexus.Omotenashi.BC9L09916Common.BatchException;
using Lexus.Omotenashi.BC9L09916Biz;
using Lexus.Omotenashi.BC9L09916Biz.Models;
using Lexus.Omotenashi.BC9L09916Biz.Service;
using System.Text;
using Lexus.Omotenashi.BC9L09916DBAccess;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Batch.BC9L09916
{
	public class ProxyExecute
	{
		private const string FUNC_ID = "BC9L09916";

		/// <summary>
		/// メイン処理
		/// </summary>
		/// <param name="args"></param>
		static void Main(string[] args)
		{
			// ログ出力
			Log.Info(string.Format("Start."));

			Int32 code = Constant.EXIT_CODE.SYSTEM_ERR;
			string errMessage = string.Empty;

			try
			{
				//パラメータの取得およびフォーマットチェック
				BC9L09916ImportOptions options = BC9L09916ImportOptions.FromArgs(args);

				//サービス生成
				BC9L09916DbAccessContext dbContext = new BC9L09916DbAccessContext(FUNC_ID);
				BC9L09916ServiceContext context = new BC9L09916ServiceContext(FUNC_ID, dbContext);
				BC9L09916Service service = new BC9L09916Service(context);

				//パラメータの重複エラーチェック
				service.ValidateExeOptions(options);

				// 取り込み対象販売店の取得
				// パラメータ指定がない場合はDBから取得
				List<string> targetHanbaiten = service.getTargetCdHanbaiten(options);

				// 現在日時の取得
				TimeZoneInfo jst = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
				DateTime nowJst = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, jst);

				// 多重度の取得
				int maxTask = service.getMaxTask();

				// 非同期タスクの実行
				BC9L09916TaskHelper.RunPerDealerTasks(targetHanbaiten, options, nowJst, maxTask);

				code = Constant.EXIT_CODE.SUCCESS;
			}
			catch (BC9L09916Exception ex)
			{
				// エラーログ出力
				Log.Error(ex.ToString());
				code = ex.ExitCode;
				errMessage = ex.Message;
			}
			catch (Exception ex)
			{
				// エラーログ出力
				Log.Error(ex.ToString());
				code = Constant.EXIT_CODE.SYSTEM_ERR;
				errMessage = ex.Message;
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
				sb.Append("ふりわけくん定期取込失敗");
			}
			else
			{
				sb.Append("ふりわけくん定期取込成功");
			}
			Log.Info(sb.ToString());
			Environment.Exit(code);
		}
	}
}
