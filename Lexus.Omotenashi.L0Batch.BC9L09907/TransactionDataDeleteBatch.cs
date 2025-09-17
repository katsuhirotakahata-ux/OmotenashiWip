using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;

namespace Lexus.Omotenashi.L0Batch.BC9L09907
{
    /// <summary>
    /// トランザクションデータ削除バッチ
    /// </summary>
    class TransactionDataDeleteBatch
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "BC9L09907";

        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args">パラメータ</param>
        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L09907", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("TransactionDataDeleteBatch Start. "));

            try
            {
                //configから設定値を取得
                string SQLFolderUrl = ConfigurationManager.AppSettings["SQLFOLDERURL"];
                if (string.IsNullOrWhiteSpace(SQLFolderUrl))
                {
                    throw new Exception("SQLフォルダのパス設定は必須です");
                }
                if (!Directory.Exists(SQLFolderUrl))
                {
                    throw new Exception("SQLフォルダパスが存在しません");
                }

                //設定値をログ出力
                Log.Info(string.Format("SQLFolderUrl:{0}", SQLFolderUrl));

                //設定値をコンソール出力
                Console.WriteLine("SQLFolderUrl:{0}", SQLFolderUrl);
                //サービスコンテキスト生成
                L0ServiceContext context = new L0ServiceContext("BC9L09907", ConfigurationManager.AppSettings["CD_HANBAITEN"]);

                try
                {
                    //処理対象の会社コード、店鋪コードのリストを取得
                    List<BatchTargetTenpoModel> batchTargetList = context.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                    if (batchTargetList == null || !batchTargetList.Any())
                    {
                        // 処理対象が存在しない場合は処理終了
                        Log.Info(string.Format("TransactionDataDeleteBatch End. No Processing Target"));
                        Environment.Exit(0);
                        return;
                    }

                    //リストに対して削除処理を実行
                    foreach (var item in batchTargetList)
                    {
                        try
                        {
                            //設定値をログ出力
                            Log.Info(string.Format("CdKaisya:{0};CdTenpo:{1}", item.CdKaisya, item.CdTenpo));

                            //設定値をコンソール出力
                            Console.WriteLine("CdKaisya:{0};CdTenpo:{1}", item.CdKaisya, item.CdTenpo);

                            context = new L0ServiceContext("BC9L09907", ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                            // トランザクション開始
                            context.Start();

                            DirectoryInfo root = new DirectoryInfo(SQLFolderUrl);
                            FileInfo[] files = root.GetFiles();

                            foreach (var file in files)
                            {
                                string path = file.FullName;
                                //実行のSQLファイルパス出力
                                Log.Info(string.Format("SQLFile:{0}", path));
                                Console.WriteLine("SQLFile:{0}", path);
                                FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                                StreamReader reader = new StreamReader(fs);
                                string conStr = reader.ReadToEnd();
                                //実行のSQL内容出力
                                Log.Info(conStr);
                                Console.WriteLine(conStr);
                                reader.Close();
                                //削除SQLを実行
                                context.BC9L09907.SQLImplement(context.HanbaitenCd, item.CdKaisya, item.CdTenpo, conStr);
                            }
                            //ご用命集約情報更新(全体)
                            context.GoyomeiService.UpdateGoyomeiAggregation(item.CdKaisya, item.CdTenpo);
                            // コミット
                            context.Success();
                        }
                        catch (Exception ex)
                        {
                            // ロールバック
                            context.Abort();
                            Log.Error(ex.ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex.ToString());
                }

                //バッチ処理で発生したSQLログを同期書き込み
                LogManager.GetInstance().LogsWriteSync();

                //バッチ処理終了メッセージ、コンソール出力
                Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L09907", DateTime.Now);

                //バッチ処理終了時間をログ出力
                Log.Info(string.Format("TransactionDataDeleteBatch End. "));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Log.Error(ex.ToString());
                Environment.Exit(ex.HResult);
            }
        }
    }
}
