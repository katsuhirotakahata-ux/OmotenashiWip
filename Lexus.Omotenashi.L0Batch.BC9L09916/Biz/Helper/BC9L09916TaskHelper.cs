using Lexus.Omotenashi.BC9L09916Biz.Models;
using Lexus.Omotenashi.BC9L09916Biz.Service;
using Lexus.Omotenashi.BC9L09916Common.Util;
using Lexus.Omotenashi.BC9L09916DBAccess;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Util.Interface;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9L09916Biz
{
    public partial class BC9L09916TaskHelper
    {

        // ふりわけくんAPI1万件エラーコード
        const int FURIWAKE_RESPONSE_TRUNCATE_RECORD = 299;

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

                                // 主キー情報の取得
                                string tablePk = servicePerTask.getTablePk(tableId);

                                // ふりわけくんデータ集約用
                                JArray allData = new JArray();

                                // 抽出SQLの取得
                                string selectSql = servicePerTask.getSelectSQL(tableId, targetTime, kaisyaCd, 0, string.Empty).ToString();

                                // ふりわけくんデータ取得API実行
                                IC9L09914ResponseModel furiwakeResData = await servicePerTask.furiwakeApi(selectSql, dealerCode, httpClient, settings);

                                // ふりわけくん1万1件以上処理
                                if (furiwakeResData.StatusCode == FURIWAKE_RESPONSE_TRUNCATE_RECORD)
                                {
                                    // ふりわけくん最大取得件数取得
                                    string furiwakeKunMaxValue = servicePerTask.getFuriwakeKunMaxValue();
                                    int pageSize = int.Parse(furiwakeKunMaxValue);

                                    // スキップ行数
                                    int offset = 0;
                                    bool isGetFuriwakekun = true;

                                    Log.Info("抽出SQLStart：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                    // 抽出SQLの取得
                                    StringBuilder getSelectSql = servicePerTask.getSelectSQL(tableId, targetTime, kaisyaCd, 1, mjDtTarget);

                                    Log.Info("抽出SQLEnd：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                    while (isGetFuriwakekun)
                                    {

                                        int originalLength = getSelectSql.Length;

                                        // 抽出SQLにOFFSETを追加する
                                        getSelectSql.Append(servicePerTask.addOrderbyAndOffset(tablePk, offset, pageSize, tableId));

                                        Log.Info("ふりわけくんデータ取得APIStart：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                        Log.Info("抽出SQLを出力");
                                        Log.Info(getSelectSql);

                                        // ふりわけくんデータ取得API実行
                                        IC9L09914ResponseModel furiwakeApiResData = await servicePerTask.furiwakeApi(getSelectSql.ToString(), dealerCode, httpClient, settings);

                                        Log.Info("ふりわけくんデータ取得APIEnd：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                        // ふりわけくんレスポンスデータ0件チェック
                                        if (servicePerTask.isNoData(furiwakeApiResData.Data))
                                        {
                                            Log.Info("レスポンスデータ0件");
                                            break;
                                        }

                                        JArray arr = JArray.Parse(furiwakeApiResData.Data);

                                        if (arr.Count < pageSize)
                                        {
                                            Log.Info("1万件未満の数：" + arr.Count);
                                            isGetFuriwakekun = false;
                                        }

                                        Log.Info("ふりわけくんAPIレスポンス件数");
                                        Log.Info(arr.Count);

                                        // ふりわけくんデータを集約
                                        foreach (var item in arr)
                                        {
                                            allData.Add(item);
                                        }

                                        offset += pageSize;

                                        Log.Info("SQL(MERGE)文動的生成Start：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                        // SQL(MERGE)文動的生成
                                        List<string> mergeSqlList = servicePerTask.createMergeSqlList(wkTable, furiwakeApiResData.Data, dealerCode, nowJst, mjDtTarget, tablePk);

                                        Log.Info("SQL(MERGE)文動的生成End：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                        Log.Info("ワークテーブルデータ登録Start：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                        // ワークテーブルデータ登録
                                        foreach (string mergeSqlItem in mergeSqlList)
                                        {
                                            servicePerTask.MergeWkTable(mergeSqlItem);
                                        }

                                        Log.Info("ワークテーブルデータ登録End：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                        // 抽出用SQLのOFFSETを削除
                                        getSelectSql.Length = originalLength;
                                    }
                                }
                                // ふりわけくん1万件以下処理
                                else
                                {
                                    JArray arr = JArray.Parse(furiwakeResData.Data);

                                    // ふりわけくんデータを集約
                                    foreach (var item in arr)
                                    {
                                        allData.Add(item);
                                    }

                                    // ふりわけくんのレスポンスデータが空で更新対象がない場合、取込日時だけ更新してスキップ
                                    if (allData.Count == 0)
                                    {
                                        Log.Info(string.Format("{0},{1}：取込対象データなし", dealerCode, tableId));
                                        servicePerTask.updateLastImport(dealerCode, tableId, nowJst);
                                        continue;
                                    }

                                    // SQL(MERGE)文動的生成
                                    List<string> mergeSqlList = servicePerTask.createMergeSqlList(wkTable, allData.ToString(), dealerCode, nowJst, mjDtTarget, tablePk);

                                    // ワークテーブルデータ登録
                                    foreach (string mergeSqlItem in mergeSqlList)
                                    {
                                        servicePerTask.MergeWkTable(mergeSqlItem);
                                    }
                                }

                                // SQL(MERGE)文動的生成
                                string mergeSql = servicePerTask.createMergeSql(tableId, wkTable, allData.ToString(), tablePk);

                                // 腹持ちテーブルデータ登録
                                servicePerTask.mergeWkTable(mergeSql);

                                // ai21定期取込管理マスタの更新、新規追加
                                servicePerTask.updateLastImport(dealerCode, tableId, nowJst);
                            }
                            // トランザクションコミット
                            serviceContextPerTask.Success();
                        }
                        catch (Exception e)
                        {
                            Log.Error("販売店単位のエラー");
                            Log.Error(e);
                            Log.Error(e.Message);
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
