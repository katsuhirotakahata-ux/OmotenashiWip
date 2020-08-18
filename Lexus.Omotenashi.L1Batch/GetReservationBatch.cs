using Lexus.Omotenashi.L1Biz.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using System.IO;

namespace Lexus.Omotenashi.L1Batch
{
    /// <summary>
    /// 各他システムからおもてなし予約情報を作成するバッチ
    /// </summary>
    class GetReservationBatch
    {
        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "BC9L10104";

        /// <summary>
        /// 処理結果 正常終了
        /// </summary>
        private const string RESULT_SUCCESS = "0";
        /// <summary>
        /// 処理結果 異常終了
        /// </summary>
        private const string RESULT_ERROR = "1";
        #endregion

        #region 公開関数

        /// <summary>
        /// メイン関数
        /// </summary>
        /// <param name="args">引数</param>
        static void Main(string[] args)
        {
            // バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L10104", DateTime.Now);
            // バッチ処理開始時間をログ出力
            Log.Info(string.Format("GetReservationBatchStart. "));

            try
            {
                // サービスコンテキスト生成
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // configから設定値を取得
                string strCurrentDate = ConfigurationManager.AppSettings["CurrentDate"];

                //処理対象の会社コード、店鋪コードのリストを取得
                List<BatchTargetTenpoModel> batchTargetList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                if (batchTargetList == null || !batchTargetList.Any())
                {
                    // 処理対象が存在しない場合は処理終了
                    Log.Info(string.Format("GetReservationBatchEnd. No Processing Target"));
                    Environment.Exit(0);
                    return;
                }

                string filePath = ConfigurationManager.AppSettings["ResultFilePath"];
                if (string.IsNullOrEmpty(filePath))
                {
                    // 結果ファイルのパスが存在しない場合は処理終了
                    Log.Info(string.Format("GetReservationBatchEnd. No result file"));
                    Environment.Exit(0);
                    return;
                }
                string fileName = filePath + "BC9L10104Result.txt";
                // 取得したパスにSMB来店予定取得バッチ処理結果ファイルが存在の判断
                if (File.Exists(fileName))
                {
                    // 存在する、該当ファイルを削除する
                    File.Delete(fileName);
                }
                else
                {
                    // 取得したパスのフォルダが存在の判断
                    if (!Directory.Exists(filePath))
                    {
                        // 存在しない、該当フォルダを作成する
                        Directory.CreateDirectory(filePath);
                    }
                }

                Parallel.ForEach(batchTargetList, item =>
                {
                    try
                    {
                        L1ServiceContext cont = new L1ServiceContext(FUNC_ID);
                        Log.Info(string.Format("GetSMBReservationBatch Start {0:yyyy/MM/dd HH:mm:ss} <KaisyaCode:{1}, TenpoCode:{2}, CurrentDate:{3}>"
                            , DateTime.Now, item.CdKaisya, item.CdTenpo, strCurrentDate));
                        
                        cont.GetReservationBatch.GetSMBReservationBatch(item.CdKaisya, item.CdTenpo, strCurrentDate);

                        try
                        {
                            // ファイルに書き込む
                            using (LockStreamWriter evidence = new LockStreamWriter(fileName, true))
                            {
                                // 正常終了の処理結果を記載する
                                evidence.WriteLine(string.Format("{0},{1},{2}", item.CdKaisya, item.CdTenpo, RESULT_SUCCESS));
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error(string.Format("GetGenkouICJReservationBatch. evidence output err : appid:{0}, message:{1}", FUNC_ID, ex.Message));
                        }

                        Log.Info(string.Format("GetSMBReservationBatch End {0:yyyy/MM/dd HH:mm:ss} <KaisyaCode:{1}, TenpoCode:{2}, CurrentDate:{3}>"
                            , DateTime.Now, item.CdKaisya, item.CdTenpo, strCurrentDate));
                    }
                    catch (Exception e)
                    {
                        // 店舗単位でエラーが起こったとしても別店舗の実行を止めない為に例外はログ出力した上で握りつぶす
                        Log.Error(string.Format("GetSMBReservationBatch End Error <KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}>", item.CdKaisya, item.CdTenpo, strCurrentDate));
                        // おもてなし-1203 sh.ka 2019/08/28 START
                        //Log.Error(e.Message);
                        //Log.Error(e.StackTrace);
                        Log.Error(e.ToString());
                        // おもてなし-1203 sh.ka 2019/08/28 END
                        try
                        {
                            // ファイルに書き込む
                            using (LockStreamWriter evidence = new LockStreamWriter(fileName, true))
                            {
                                // 異常終了の処理結果を記載する
                                evidence.WriteLine(string.Format("{0},{1},{2}", item.CdKaisya, item.CdTenpo, RESULT_ERROR));
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error(string.Format("GetGenkouICJReservationBatch. evidence output err : appid:{0}, message:{1}", FUNC_ID, ex.Message));
                        }
                    }
                });

                // バッチ処理終了メッセージ、コンソール出力
                Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L10104", DateTime.Now);
                // バッチ処理終了時間をログ出力
                Log.Info(string.Format("GetReservationBatchEnd. "));

                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Log.Error(ex);
                Environment.Exit(ex.HResult);
            }
        }

        #endregion
    }
}
