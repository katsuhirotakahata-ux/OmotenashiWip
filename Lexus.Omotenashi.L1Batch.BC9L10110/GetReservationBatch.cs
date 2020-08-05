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
                SettingMasterModel settingModel = l0ServiceContext.SettingMaster.GetSettingMaster("**", "***", "L01", "0013");
                string fileName = settingModel.SettingValue;
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                }
                else {
                    string directoryName = fileName.Substring(0,fileName.LastIndexOf('\\'));
                    if (!Directory.Exists(directoryName))
                    {
                        Directory.CreateDirectory(directoryName);
                    }
                }
                // 次期-iCROP-Jの処理結果をファイルに読込
                settingModel = l0ServiceContext.SettingMaster.GetSettingMaster("**", "***", "L01", "0012");
                string JikiFileName = settingModel.SettingValue;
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
                                if (result == "0")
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
                                evidence.WriteLine(string.Format("{0},{1},{2}", item.CdKaisya, item.CdTenpo, 1));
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
                                evidence.WriteLine(string.Format("{0},{1},{2}", item.CdKaisya, item.CdTenpo, 0));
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
