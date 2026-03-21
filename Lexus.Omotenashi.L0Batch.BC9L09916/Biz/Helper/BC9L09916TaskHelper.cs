using Lexus.Omotenashi.BC9L09916Biz.Models;
using Lexus.Omotenashi.BC9L09916Biz.Service;
using Lexus.Omotenashi.BC9L09916Common.Util;
using Lexus.Omotenashi.BC9L09916DBAccess;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Util.Interface;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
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

                                // SQL(MERGE)カラム用変数
                                JArray colums = new JArray();

                                // ふりわけくんデータ重複削除用変数
                                JArray distinct = new JArray();

                                // 抽出SQLの取得
                                string selectSql = servicePerTask.getSelectSQL(tableId, targetTime, kaisyaCd, 0, string.Empty).ToString();

                                Log.Info("初回selectSql");
                                Log.Info(selectSql);

                                // ふりわけくんデータ取得API実行
                                IC9L09914ResponseModel furiwakeResData = await servicePerTask.furiwakeApi(selectSql, dealerCode, httpClient, settings);

                                // フラグ
                                bool checkFlg = false;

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

                                    // ふりわけくん集約用データ
                                    JArray furiwakeKunAllData = new JArray();

                                    int count = 0;

                                    while (isGetFuriwakekun)
                                    {

                                        int originalLength = getSelectSql.Length;

                                        // 抽出SQLにOFFSETを追加する
                                        getSelectSql.Append(servicePerTask.addOrderbyAndOffset(tablePk, offset, pageSize, tableId));

                                        // 抽出SQLログ
                                        Log.Info("抽出SQLログ");
                                        Log.Info(getSelectSql);

                                        Log.Info("ふりわけくんデータ取得APIStart：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                        // ふりわけくんデータ取得API実行
                                        //IC9L09914ResponseModel furiwakeApiResData = await servicePerTask.furiwakeApi(getSelectSql.ToString(), dealerCode, httpClient, settings);

                                        // ①初回のSQLそのまま投げた
                                        IC9L09914ResponseModel furiwakeApiResData = await servicePerTask.furiwakeApi(selectSql.ToString(), dealerCode, httpClient, settings);
                                        Log.Info("①ステータスコード：" + furiwakeApiResData.StatusCode);
                                        Log.Info("①ログ：" + selectSql.ToString());

                                        // ② TO追加
                                        StringBuilder str = new StringBuilder(selectSql);
                                        str.Append(" AND ");
                                        str.Append("DD_SYSKOSIN ");
                                        str.Append(" <= TO_TIMESTAMP('");
                                        str.Append(mjDtTarget);
                                        str.Append("', 'YYYY-MM-DD HH24:MI:SS')");
                                        IC9L09914ResponseModel furiwakekun2 = await servicePerTask.furiwakeApi(str.ToString(), dealerCode, httpClient, settings);
                                        Log.Info("②ステータスコード：" + furiwakekun2.StatusCode);
                                        Log.Info("②ログ：" + str.ToString());

                                        // ③orderby追加
                                        str.Append(" ORDER BY DD_SYSKOSIN, CD_KAISYA, NO_SEIRI, MJ_FRAMEKAT, NO_FRAME");
                                        IC9L09914ResponseModel furiwakeApiResData3 = await servicePerTask.furiwakeApi(str.ToString(), dealerCode, httpClient, settings);
                                        Log.Info("③ステータスコード：" + furiwakeApiResData3.StatusCode);
                                        Log.Info("③ログ：" + str.ToString());

                                        //④fetch(5)追加
                                        string aaa = " FETCH FIRST 5 ROWS ONLY";
                                        //str.Append(" FETCH FIRST 5 ROWS ONLY");
                                        IC9L09914ResponseModel furiwakeApiResData4 = await servicePerTask.furiwakeApi(str.ToString() + aaa, dealerCode, httpClient, settings);
                                        Log.Info("④ステータスコード：" + furiwakeApiResData4.StatusCode);
                                        Log.Info("④ログ：" + str.ToString());
                                        Log.Info("④取得件数：" + new JArray(furiwakeApiResData4.Data).Count);

                                        //⑤fetch(10)追加
                                        aaa = " FETCH FIRST 10 ROWS ONLY";
                                        //str.Append(" FETCH FIRST 10 ROWS ONLY");
                                        IC9L09914ResponseModel furiwakeApiResData5 = await servicePerTask.furiwakeApi(str.ToString() + aaa, dealerCode, httpClient, settings);
                                        Log.Info("⑤ステータスコード：" + furiwakeApiResData5.StatusCode);
                                        Log.Info("⑤ログ：" + str.ToString());
                                        Log.Info("⑤取得件数：" + new JArray(furiwakeApiResData5.Data).Count);

                                        //⑥fetch(50)追加
                                        aaa = " FETCH FIRST 50 ROWS ONLY";
                                        //str.Append(" FETCH FIRST 10 ROWS ONLY");
                                        IC9L09914ResponseModel furiwakeApiResData6 = await servicePerTask.furiwakeApi(str.ToString() + aaa, dealerCode, httpClient, settings);
                                        Log.Info("⑥ステータスコード：" + furiwakeApiResData6.StatusCode);
                                        Log.Info("⑥ログ：" + str.ToString());
                                        Log.Info("⑥取得件数：" + new JArray(furiwakeApiResData6.Data).Count);

                                        //⑦offset + fetch(5)追加
                                        aaa = " OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY";
                                        //str.Append(" FETCH FIRST 10 ROWS ONLY");
                                        IC9L09914ResponseModel furiwakeApiResData7 = await servicePerTask.furiwakeApi(str.ToString() + aaa, dealerCode, httpClient, settings);
                                        Log.Info("⑦ステータスコード：" + furiwakeApiResData7.StatusCode);
                                        Log.Info("⑦ログ：" + str.ToString());
                                        Log.Info("⑦取得件数：" + new JArray(furiwakeApiResData7.Data).Count);

                                        break;

                                        count++;
                                        Log.Info("カウント：" + count);
                                        Log.Info("テーブルID：" + tableId);

                                        Log.Info("ふりわけくんデータ取得APIEnd：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                        // ふりわけくんレスポンスデータ0件チェック
                                        if (servicePerTask.isNoData(furiwakeApiResData.Data))
                                        {
                                            // フラグをtrue
                                            checkFlg = true;
                                            break;
                                        }

                                        JArray arr = JArray.Parse(furiwakeApiResData.Data);

                                        Log.Info("arr" + arr.Count);
                                        Log.Info("pageSize" + pageSize);

                                        if (arr.Count < pageSize)
                                        {
                                            isGetFuriwakekun = false;
                                        }

                                        // ふりわけくんデータ集約
                                        foreach (var item in arr)
                                        {
                                            furiwakeKunAllData.Add(item);
                                        }

                                        // ふりわけくんデータ1件を追加(腹持ちSQLのMERGE用のカラム取得のため)
                                        colums.Add(arr.First());

                                        offset += pageSize;

                                        // 抽出用SQLのOFFSETを削除
                                        getSelectSql.Length = originalLength;
                                    }

                                    Log.Info("重複データ削除前データ件数：" + furiwakeKunAllData.Count);

                                    // --- ふりわけくん重複データ削除 ---
                                    var dict = new Dictionary<string, JToken>();

                                    string[] tokens = tablePk.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

                                    // CD_HANBAITENを除外 + List化
                                    var pkList = tokens
                                        .Where(x => !x.Equals("CD_HANBAITEN", StringComparison.OrdinalIgnoreCase))
                                        .ToList();

                                    foreach (var item in furiwakeKunAllData)
                                    {
                                        var keyValues = pkList.Select(p =>
                                            item.Children<JProperty>()
                                                .FirstOrDefault(x => x.Name.Equals(p, StringComparison.OrdinalIgnoreCase))
                                                ?.Value?.ToString() ?? ""
                                        ).ToList();

                                        var key = JsonConvert.SerializeObject(keyValues);

                                        // 後のデータを優先
                                        dict[key] = item;
                                    }

                                    distinct = new JArray(dict.Values);

                                    Log.Info("重複データ削除後データ件数：" + distinct.Count);
                                }
                                // ふりわけくん1万件以下処理
                                else
                                {
                                    JArray arr = JArray.Parse(furiwakeResData.Data);

                                    // ふりわけくんのレスポンスデータが空で更新対象がない場合、取込日時だけ更新してスキップ
                                    if (arr.Count == 0)
                                    {
                                        Log.Info(string.Format("{0},{1}：取込対象データなし", dealerCode, tableId));
                                        servicePerTask.updateLastImport(dealerCode, tableId, nowJst);
                                        continue;
                                    }

                                    // ふりわけくんデータ1件を追加(腹持ちSQLのMERGE用のカラム取得のため)
                                    colums.Add(arr.First());

                                    distinct = new JArray(arr);
                                }

                                // フラグ立ってないやつだけ処理を走らせる
                                if (checkFlg)
                                {
                                    Log.Info("対象テーブル：" + tableId);
                                    Log.Info("対象テーブルのデータなし");
                                    continue;
                                }

                                Log.Info("SQL(INSERT)文動的生成Start：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                // SQL(INSERT)文動的生成
                                List<string> insertSqlList = servicePerTask.createInsertSqlList(wkTable, distinct.ToString(), dealerCode, nowJst, mjDtTarget);

                                Log.Info("SQL(INSERT)文動的生成End：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                Log.Info("ワークテーブルデータ登録Start：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                // ワークテーブルデータ登録
                                foreach (string insertSqlItem in insertSqlList)
                                {
                                    servicePerTask.MergeWkTable(insertSqlItem);
                                }

                                Log.Info("ワークテーブルデータ登録End：" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));

                                // SQL(MERGE)文動的生成
                                string mergeSql = servicePerTask.createMergeSql(tableId, wkTable, colums.ToString(), tablePk);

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
