using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using System.Threading;
using Lexus.Omotenashi.BC9L09916Biz.Models;
using Lexus.Omotenashi.BC9L09916Common.Util;
using Lexus.Omotenashi.BC9L09916DBAccess;
using Lexus.Omotenashi.BC9L09916Biz.Service;
using System.Net.Http;
using Lexus.Omotenashi.L0Biz.Util.Interface;
using Lexus.Omotenashi.L0Biz.Util;

namespace Lexus.Omotenashi.BC9L09916Biz
{
	public partial class BC9L09916TaskHelper
	{
		public static void RunPerDealerTasks(
			List<string> targetHanbaiten,
			BC9L09916ImportOptions options,
			DateTime nowJst,
			int maxTasks
			)
		{
			if (targetHanbaiten == null || targetHanbaiten.Count == 0) return;
			if (maxTasks <= 0) maxTasks = 1;

			SemaphoreSlim gate = new SemaphoreSlim(maxTasks, maxTasks);
			List<Task> tasks = new List<Task>();
			HttpClient httpClient = new HttpClient();
			IAppSettingsProvider settings = new AppSettingsProvider();

			for (int i = 0; i < targetHanbaiten.Count; i++)
			{
				string dealerCode = targetHanbaiten[i];

				// 同時実行数の制御
				gate.Wait();

				Task task = Task.Run(async () =>
				{
					try
					{
						// タスクごとに独立したDbContext、ServiceContext、Serviceを作成
						BC9L09916DbAccessContext dbContextPerTask = new BC9L09916DbAccessContext("BC9L09916");
						BC9L09916ServiceContext serviceContextPerTask = new BC9L09916ServiceContext("BC9L09916", dbContextPerTask);
						serviceContextPerTask.SetCdHanbaitenFunc(() => dealerCode);

						// トランザクション開始
						serviceContextPerTask.Start();
						try
						{
							BC9L09916Service servicePerTask = new BC9L09916Service(serviceContextPerTask);

							//会社コードの取得
							string kaisyaCd = servicePerTask.getCdKaisya(dealerCode);

							//ai21レプリカDB更新日時取得
							string mjDtTarget = await servicePerTask.getMjDtTarget(dealerCode, httpClient, settings);

							//取得対象テーブルの設定
							List<string> targetTable = servicePerTask.getTargetTbl(options);

							//取得対象分ループ
							for (int tLoopCount = 0; tLoopCount < targetTable.Count; tLoopCount++)
							{
								string tableId = targetTable[tLoopCount];

								// 取得対象時間の取得
								string targetTime = servicePerTask.getTargetTime(dealerCode, tableId, options, nowJst);

								// ワークテーブルのデータ削除
								string wkTable = tableId + "_WK";
								servicePerTask.deleteWkTable(wkTable, dealerCode);

								// 抽出SQLの取得
								string selectSql = servicePerTask.getSelectSQL(tableId, targetTime, kaisyaCd);

								// ふりわけくんデータ取得API実行
								string furiwakeResData = await servicePerTask.furiwakeApi(selectSql, dealerCode, httpClient, settings);

								// ふりわけくんのレスポンスデータが空で更新対象がない場合、取込日時だけ更新してスキップ
								if (servicePerTask.isNoData(furiwakeResData))
								{
									Log.Info(string.Format("{0},{1}：取込対象データなし", dealerCode, tableId));
									servicePerTask.updateLastImport(dealerCode, tableId, nowJst);
									continue;
								}

								// SQL(INSERT)文動的生成
								List<string> insertSqlList = servicePerTask.createInsertSqlList(wkTable, furiwakeResData, dealerCode, nowJst, mjDtTarget);

								// ワークテーブルデータ登録
								foreach (string insertSql in insertSqlList)
								{
									servicePerTask.InsertWkTable(insertSql);
								}

								// 主キー情報の取得
								string tablePk = servicePerTask.getTablePk(tableId);

								// SQL(MERGE)文動的生成
								string mergeSql = servicePerTask.createMergeSql(tableId, wkTable, furiwakeResData, tablePk);

								// 腹持ちテーブルデータ登録
								servicePerTask.mergeWkTable(mergeSql);

								// ai21定期取込管理マスタの更新、新規追加
								servicePerTask.updateLastImport(dealerCode, tableId, nowJst);
							}
							// トランザクションコミット
							serviceContextPerTask.Success();
						}
						catch (Exception)
						{
							// 異常→ロールバックして再スロー
							serviceContextPerTask.Abort();
							throw;
						}
						finally
						{
							IDisposable disposable = dbContextPerTask as IDisposable;
							if (disposable != null) disposable.Dispose();
						}
					}
					finally
					{
						gate.Release();
					}
				});

				tasks.Add(task);
			}

			try
			{
				// すべての販売店タスクの終了を待機
				Task.WaitAll(tasks.ToArray());
			}
			catch (AggregateException ae)
			{
				AggregateException flat = ae.Flatten();
				Exception first = flat.InnerExceptions.Count > 0 ? flat.InnerExceptions[0] : ae;
				throw first;
			}
			finally
			{
				gate.Dispose();
			}
		}
	}
}
