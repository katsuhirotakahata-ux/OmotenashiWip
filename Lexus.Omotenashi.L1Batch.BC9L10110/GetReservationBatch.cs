using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L1Biz.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Batch.BC9L10110
{
    class GetReservationBatch
    {
        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "BC9L10110";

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
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L10110", DateTime.Now);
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
                string fileName = filePath + "BC9L10110Result.txt";
                // 取得したパスに現行-iCROP-J来店予定取得バッチ処理結果ファイルが存在の判断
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

                // 次期-iCROP-Jの処理結果をファイルに読込
                string JikiFilePath = ConfigurationManager.AppSettings["JikiICJResultFilePath"];
                if (!string.IsNullOrEmpty(JikiFilePath))
                {
                    string JikiFileName = JikiFilePath + "BC9L10109Result.txt";
                    // 次期-iCROP-Jの処理結果をファイルが存在の判断
                    if (File.Exists(JikiFileName))
                    {
                        try
                        {
                            StreamReader objReader = new StreamReader(JikiFileName, Encoding.GetEncoding("utf-8"));
                            string sLine = "";
                            while (sLine != null)
                            {
                                sLine = objReader.ReadLine();
                                if (sLine != null && !sLine.Equals(""))
                                {
                                    string[] strList = sLine.Split(',');
                                    string cdKaisya = strList[0];
                                    string cdTenpo = strList[1];
                                    string result = strList[2];
                                    // 実施失敗の対象店舗分現行i-CROP-J来店予定取得処理を実施されない
                                    if (result == RESULT_ERROR)
                                    {
                                        foreach (var item in batchTargetList)
                                        {
                                            if (item.CdKaisya == cdKaisya && item.CdTenpo == cdTenpo)
                                            {
                                                batchTargetList.Remove(item);
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                            objReader.Close();
                        }
                        catch (Exception ex)
                        {
                            Log.Error(string.Format("GetGenkouICJReservationBatch. re read err : appid:{0}, message:{1}", FUNC_ID, ex.Message));
                        }
                        if (batchTargetList == null || !batchTargetList.Any())
                        {
                            // 処理対象が存在しない場合は処理終了
                            Log.Info(string.Format("GetReservationBatchEnd. No Processing Target"));
                            Environment.Exit(0);
                            return;
                        }
                    }
                }

                Parallel.ForEach(batchTargetList, item =>
                {
                    try
                    {
                        L1ServiceContext cont = new L1ServiceContext(FUNC_ID);
                        Log.Info(string.Format("GetGenkouICJReservationBatch Start {0:yyyy/MM/dd HH:mm:ss} <KaisyaCode:{1}, TenpoCode:{2}, CurrentDate:{3}>"
                            , DateTime.Now, item.CdKaisya, item.CdTenpo, strCurrentDate));

                        cont.GetReservationBatch.GetGenkouICJReservationBatch(item.CdKaisya, item.CdTenpo, strCurrentDate);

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

                        Log.Info(string.Format("GetGenkouICJReservationBatch End {0:yyyy/MM/dd HH:mm:ss} <KaisyaCode:{1}, TenpoCode:{2}, CurrentDate:{3}>"
                            , DateTime.Now, item.CdKaisya, item.CdTenpo, strCurrentDate));
                    }
                    catch (Exception e)
                    {
                        // 店舗単位でエラーが起こったとしても別店舗の実行を止めない為に例外はログ出力した上で握りつぶす
                        Log.Error(string.Format("GetGenkouICJReservationBatch End Error <KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}>", item.CdKaisya, item.CdTenpo, strCurrentDate));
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
                Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L10110", DateTime.Now);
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
