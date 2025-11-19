using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System.Net.Http;
using Lexus.Omotenashi.BC9L09919DBAccess;
using Lexus.Omotenashi.BC9L09919Biz.Service;
using Lexus.Omotenashi.BC9L09919Common.Constant;
using Lexus.Omotenashi.BC9L09919Common.BatchException;
using Lexus.Omotenashi.BC9L09919Biz.Models;
using Azure.Core;
using Azure.Identity;
using System.Text.Json;
using static Lexus.Omotenashi.L0Batch.BC9L09919.Biz.Helper.BC9L09919SqlBuilder;

namespace Lexus.Omotenashi.BC9L09919Biz
{
	public partial class BC9L09919TaskHelper
	{
		private static readonly HttpClient httpClient = new HttpClient();

		public static async Task RunPerDealerTasks(
			List<string> targetHanbaiten,
			List<string> targetTblList,
			int maxTasks,
			BC9L09919ImportOptions options,
			DateTime endTime,
			CancellationToken ct,
			ClientCertificateCredential azureCredential,
			AccessToken azureToken,
			Dictionary<string, string> config
			)
		{
			if (targetHanbaiten == null || targetHanbaiten.Count == 0) return;
			if (maxTasks <= 0) maxTasks = 1;

			SemaphoreSlim gate = new SemaphoreSlim(maxTasks, maxTasks);
			List<Task> tasks = new List<Task>();

			try
			{
				for (int i = 0; i < targetHanbaiten.Count; i++)
				{
					string dealerCode = targetHanbaiten[i];

					// 同時実行数の制御
					await gate.WaitAsync(ct);

					Task task = Task.Run(async () =>
					{
						try
						{
							// タスクごとに独立したDbContext、ServiceContext、Serviceを作成
							BC9L09919DbAccessContext dbContextPerTask = new BC9L09919DbAccessContext("BC9L09919");
							BC9L09919ServiceContext serviceContextPerTask = new BC9L09919ServiceContext("BC9L09919", dbContextPerTask);
							serviceContextPerTask.SetCdHanbaitenFunc(() => dealerCode);

							serviceContextPerTask.Start();
							try
							{
								BC9L09919Service servicePerTask = new BC9L09919Service(serviceContextPerTask);

								//取込対象テーブル分
								for (int tLoopCount = 0; tLoopCount < targetTblList.Count; tLoopCount++)
								{
									// タイムアウト確認
									ct.ThrowIfCancellationRequested();

									// 当該取込テーブルID設定
									string targetTbl = targetTblList[tLoopCount];

									// 取得対象時間取得
									DateTime startTime = servicePerTask.getTargetTime(dealerCode, targetTbl, config);

									// 差分ファイル名一覧取得
									string[] deltaFileList = await servicePerTask.getPubSubFileList(httpClient, azureToken, dealerCode, targetTbl, startTime, endTime);

									// 差分ファイルが空の場合は処理をスキップ
									if (deltaFileList.Length == 0)
									{
										// ai21定期取込管理マスタの更新、新規追加
										servicePerTask.updateLastImport(dealerCode, targetTbl, endTime);
										continue;
									}

									// AzureBlobから差分データ取得(差分ファイル名分)
									List<JsonElement> deltaData = await servicePerTask.getDeltaData(azureCredential, dealerCode, deltaFileList, targetTbl);

									// 差分データ登録・更新・削除SQL変換
									var importSqlList = BuildAll(deltaData, targetTbl, startTime, endTime, dealerCode);

									// 差分データ取込
									servicePerTask.executeImportSql(importSqlList, startTime, endTime, targetTbl);

									// ai21定期取込管理マスタの更新、新規追加
									servicePerTask.updateLastImport(dealerCode, targetTbl, endTime);
								}
								serviceContextPerTask.Success();
							}
							catch (OperationCanceledException)
							{
								serviceContextPerTask.Abort();
								throw new BC9L09919Exception(Constant.EXIT_CODE.TIMEOUT_ERR, "PubSub差分取り込み処理タイムアウト");
							}
							catch (Exception ex)
							{
								serviceContextPerTask.Abort();
								throw ex;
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
					}, ct);
					tasks.Add(task);
				}
				await Task.WhenAll(tasks);
			}
			finally
			{
				gate.Dispose();
			}
		}
	}
}
