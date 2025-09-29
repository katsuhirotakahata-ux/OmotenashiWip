using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Lexus.Omotenashi.BC9L09917DBAccess;
using Lexus.Omotenashi.BC9L09917Biz.Service;
using System.Net.Http;

namespace Lexus.Omotenashi.BC9L09917Biz
{
	public partial class BC9L09917TaskHelper
	{
		public static void RunPerDealerTasks(
			List<string> targetHanbaiten,
			List<string> targetFuncId,
			int maxTasks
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
						BC9L09917DbAccessContext dbContextPerTask = new BC9L09917DbAccessContext("BC9L09917");
						BC9L09917ServiceContext serviceContextPerTask = new BC9L09917ServiceContext("BC9L09917", dbContextPerTask);
						serviceContextPerTask.SetCdHanbaitenFunc(() => dealerCode);

						try
						{
							BC9L09917Service servicePerTask = new BC9L09917Service(serviceContextPerTask);

							//実行対象機能ID分
							for (int tLoopCount = 0; tLoopCount < targetFuncId.Count; tLoopCount++)
							{
								string exeFuncId = targetFuncId[tLoopCount];

								// 実行パスの取得
								string funcPath = servicePerTask.getFuncPath(exeFuncId);

								// 実行対象機能実行
								servicePerTask.exeFunc(exeFuncId,funcPath,dealerCode);
							}
						}
						catch (Exception)
						{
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
