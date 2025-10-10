using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;

namespace Lexus.Omotenashi.L0Batch.BC9L09908
{
    // スタッフデータ削除バッチ
    class StaffDeleteBatch
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "BC9L09908";

        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args">パラメータ</param>
        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch {1}", DateTime.Now, FUNC_ID);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("StaffDataDeleteBatch Start. "));

            try
            {
                //サービスコンテキスト生成
                L0ServiceContext context = new L0ServiceContext(FUNC_ID);

                // 販売店コード存在チェック
                var hanbaitenCd = context.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // 販売店コードを取得
                context.SetCdHanbaitenFunc(() => hanbaitenCd);


                try
                {
                    //処理対象の会社コード、店鋪コードのリストを取得
                    List<BatchTargetTenpoModel> batchTargetList = context.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                    if (batchTargetList == null || !batchTargetList.Any())
                    {
                        // 処理対象が存在しない場合は処理終了
                        Log.Info(string.Format("StaffDataDeleteBatch End. No Processing Target"));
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

                            context = new L0ServiceContext(FUNC_ID, hanbaitenCd);
                            // トランザクション開始
                            context.Start();

                            //スタッフマスタDB内スタッフの削除
                            context.BC9L09908.DeleteDuplicatedStaff(item.CdKaisya, item.CdTenpo);

                            //ダミーログインマスタDBとスタッフ付加DB内スタッフの削除
                            context.BC9L09908.DeleteNotExistStaff(item.CdKaisya, item.CdTenpo);

                            // コミット
                            context.Success();

                        }
                        catch (Exception ex)
                        {
                            // ロールバック
                            context.Abort();
                            Log.Error(string.Format("CdKaisya:{0};CdTenpo:{1}", item.CdKaisya, item.CdTenpo));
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
                Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch {1}", DateTime.Now, FUNC_ID);

                //バッチ処理終了時間をログ出力
                Log.Info(string.Format("StaffDataDeleteBatch End. "));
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
