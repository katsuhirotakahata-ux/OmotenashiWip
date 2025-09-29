using System;
using System.Configuration;
using Lexus.Omotenashi.BC9L09917Common.Constant;
using Lexus.Omotenashi.BC9L09917Common.Util;
using Lexus.Omotenashi.BC9L09917Common.BatchException;
using Lexus.Omotenashi.BC9L09917Biz;
using Lexus.Omotenashi.BC9L09917Biz.Models;
using Lexus.Omotenashi.BC9L09917Biz.Service;
using System.Text;
using Lexus.Omotenashi.BC9L09917DBAccess;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Batch.BC9L09917
{
	public class ProxyExecute
	{
		private const string FUNC_ID = "BC9L09917";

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
				BC9L09917ImportOptions options = BC9L09917ImportOptions.FromArgs(args);

				//サービス生成
				BC9L09917DbAccessContext dbContext = new BC9L09917DbAccessContext(FUNC_ID);
				BC9L09917ServiceContext context = new BC9L09917ServiceContext(FUNC_ID, dbContext);
				BC9L09917Service service = new BC9L09917Service(context);

				//パラメータチェック
				service.ValidateExeOptions(options);

				//実行対象機能IDの設定
				List<string> targetFuncId = service.getTargetFuncId(options);

				// 取り込み対象販売店の取得
				// パラメータ指定がない場合はDBから取得
				List<string> targetHanbaiten = service.getTargetCdHanbaiten(options);

				// 多重度の取得
				int maxTask = service.getMaxTask();

				// 非同期タスクの実行
				BC9L09917TaskHelper.RunPerDealerTasks(targetHanbaiten, targetFuncId, maxTask);

				code = Constant.EXIT_CODE.SUCCESS;
			}
			catch (BC9L09917Exception ex)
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
				sb.Append("並列実行バッチ失敗");
			}
			else
			{
				sb.Append("並列実行バッチ成功");
			}
			Log.Info(sb.ToString());
			Environment.Exit(code);
		}
	}
}
