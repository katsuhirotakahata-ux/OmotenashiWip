using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Lexus.Omotenashi.BC9L09918DBAccess;
using Lexus.Omotenashi.BC9L09918Biz.Service;
using System.Net.Http;

namespace Lexus.Omotenashi.BC9L09918Biz
{
	public partial class BC9L09918TaskHelper
	{
		public static void RunPerDealerTasks(
			List<string> targetHanbaiten,
			List<string> targetTblList,
			int maxTasks,
			DateTime nowJst
			)
		{
			if (targetHanbaiten == null || targetHanbaiten.Count == 0) return;
			if (maxTasks <= 0) maxTasks = 1;

			SemaphoreSlim gate = new SemaphoreSlim(maxTasks, maxTasks);
			List<Task> tasks = new List<Task>();
			HttpClient httpClient = new HttpClient();

			for (int i = 0; i < targetHanbaiten.Count; i++)
			{
				string dealerCode = targetHanbaiten[i];

				// 同時実行数の制御
				gate.Wait();

				Task task = Task.Run(() =>
				{
					try
					{
						// タスクごとに独立したDbContext、ServiceContext、Serviceを作成
						BC9L09918DbAccessContext dbContextPerTask = new BC9L09918DbAccessContext("BC9L09918");
						BC9L09918ServiceContext serviceContextPerTask = new BC9L09918ServiceContext("BC9L09918", dbContextPerTask);
						serviceContextPerTask.SetCdHanbaitenFunc(() => dealerCode);

						serviceContextPerTask.Start();
						try
						{
							BC9L09918Service servicePerTask = new BC9L09918Service(serviceContextPerTask);

							//削除対象テーブル分
							for (int tLoopCount = 0; tLoopCount < targetTblList.Count; tLoopCount++)
							{
								string targetTbl = targetTblList[tLoopCount];

								//削除処理実行
								servicePerTask.deleteTable(dealerCode, targetTbl,nowJst);
							}
							serviceContextPerTask.Success();
						}
						catch (Exception)
						{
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
