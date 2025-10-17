using System;
using Lexus.Omotenashi.BC9L09918Common.Constant;
using Lexus.Omotenashi.BC9L09918Common.Util;
using Lexus.Omotenashi.BC9L09918Common.BatchException;
using Lexus.Omotenashi.BC9L09918Biz;
using Lexus.Omotenashi.BC9L09918Biz.Models;
using Lexus.Omotenashi.BC9L09918Biz.Service;
using System.Text;
using Lexus.Omotenashi.BC9L09918DBAccess;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Batch.BC9L09918
{
	public class ProxyExecute
	{
		private const string FUNC_ID = "BC9L09918";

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
				BC9L09918ImportOptions options = BC9L09918ImportOptions.FromArgs(args);

				//サービス生成
				BC9L09918DbAccessContext dbContext = new BC9L09918DbAccessContext(FUNC_ID);
				BC9L09918ServiceContext context = new BC9L09918ServiceContext(FUNC_ID, dbContext);
				BC9L09918Service service = new BC9L09918Service(context);

				//パラメータチェック
				service.ValidateExeOptions(options);

				//実行対象テーブルIDの設定
				List<string> targetTblList = service.getTargetTbl(options);

				// テーブルまたはテーブルグループIDが指定されていなければTruncate処理を実行
				if ((options.Tbl == null || options.Tbl.Length == 0) && (options.Tblg == null || options.Tblg.Length == 0))
				{
					// 全件削除対象テーブル削除
					service.trancateTable();
				}

				// 実行対象販売店の取得
				// パラメータ指定がない場合はDBから取得
				List<string> targetHanbaiten = service.getTargetCdHanbaiten(options);

				// 多重度の取得
				int maxTask = service.getMaxTask();

				// 現在日時の取得
				TimeZoneInfo jst = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
				DateTime nowJst = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, jst);

				// 非同期タスクの実行
				BC9L09918TaskHelper.RunPerDealerTasks(targetHanbaiten, targetTblList, maxTask,nowJst);

				code = Constant.EXIT_CODE.SUCCESS;
			}
			catch (BC9L09918Exception ex)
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
				sb.Append("定期削除バッチ失敗");
			}
			else
			{
				sb.Append("定期削除バッチ成功");
			}
			Log.Info(sb.ToString());
			Environment.Exit(code);
		}
	}
}
