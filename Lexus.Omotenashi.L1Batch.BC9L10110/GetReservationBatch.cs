using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1Biz.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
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
        /// <summary>
        /// 共通設定：会社コード、店舗コード：*
        /// </summary>
        private const string COMMON_CD_KAISYA_TENPO = "*";

        /// <summary>	
        /// DB更新対象テーブル名	
        /// </summary>	
        private const string UPDATE_DB = "TBAZ000M,TBAZ001M,TBAZ015M,TBAZ006M,TBTEC04G,TBTEC08G,TBTEC13G,TBAZ017M,TBAZ018M,TBAZ020M,TBTEC05G,TBTEC12G";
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
                string furiwakeKunPath = ConfigurationManager.AppSettings["FuriwakeKunPath"];

                // 販売店コード存在チェック
                var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // コンテキストに販売店コードを設定
                l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);

                Log.Info(string.Format("ふりわけくんバッチ実行 Start filePath:{0}", furiwakeKunPath));
                Process proc = new Process();
                proc.StartInfo.FileName = furiwakeKunPath;
                proc.StartInfo.Arguments = "--dlr=" + hanbaitenCd + " " + "--tbl=" + UPDATE_DB;
                proc.Start();
                proc.WaitForExit();
                Log.Info(string.Format("ふりわけくんバッチ実行が終了しました。バッチ名：{0}、終了コード：{1}", furiwakeKunPath, proc.ExitCode.ToString()));

                //処理対象の会社コード、店鋪コードのリストを取得
                List<BatchTargetTenpoModel> batchTargetList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                if (batchTargetList == null || !batchTargetList.Any())
                {
                    // 処理対象が存在しない場合は処理終了
                    Log.Info(string.Format("GetReservationBatchEnd. No Processing Target"));
                    Environment.Exit(0);
                    return;
                }

                // 現行-iCROP-Jの処理結果をファイルに読込
                string JikiFilePath = ConfigurationManager.AppSettings["ResultFilePath"];
                if (!string.IsNullOrEmpty(JikiFilePath))
                {
                    string JikiFileName = JikiFilePath + "BC9L10109Result.txt";
                    // 現行-iCROP-Jの処理結果をファイルが存在の判断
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
                            Log.Error(string.Format("GetReservationBatch. reader err : appid:{0}, message:{1}", FUNC_ID, ex.Message));
                        }
                        if (batchTargetList == null || !batchTargetList.Any())
                        {
                            // 処理対象が存在しない場合は処理終了
                            Log.Info(string.Format("GetReservationBatch. No Processing Target"));
                            Environment.Exit(0);
                            return;
                        }
                    }
                }
                string CdKaisya = string.Join(",", batchTargetList.Select(s => s.CdKaisya));
                string CdTenpoList = string.Join(",", batchTargetList.Select(s => s.CdTenpo));
                List<KaisyaAndTenpo> ListKaisyaAndTenpo = batchTargetList.Select(s => new KaisyaAndTenpo()
                {
                    strKaisya = s.CdKaisya,
                    strTenpo = s.CdTenpo,
                    strSearchCondition = "('" + s.CdKaisya + "','" + string.Join("'),('" + s.CdKaisya + "','", s.CdTenpo.Split(',')) + "')"
                }).ToList();
                try
                    {
                        L1ServiceContext cont = new L1ServiceContext(FUNC_ID, hanbaitenCd);
                    Log.Info(string.Format("GetReservationBatch Start {0:yyyy/MM/dd HH:mm:ss} <KaisyaCode:{1}, TenpoCode:{2}, CurrentDate:{3}>"
                   , DateTime.Now, CdKaisya, CdTenpoList, strCurrentDate));

                    GetReservationBatchParamModel param = new GetReservationBatchParamModel();
                    param.strKaisya = COMMON_CD_KAISYA_TENPO.PadRight(2);
                    param.strTenpo = COMMON_CD_KAISYA_TENPO.PadRight(3);
                    param.kbCaller = GetReservationBatchService.ICJ_CODE;
                    param.strCurrentDate = strCurrentDate;
                    param.listKaisyaAndTenpo = ListKaisyaAndTenpo;
                    cont.GetReservationBatch.GetReservationBatch(param);

                    Log.Info(string.Format("GetReservationBatch End Error <KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}>", CdKaisya, CdTenpoList, strCurrentDate));
                }
                    catch (Exception e)
                    {
                    // 店舗単位でエラーが起こったとしても別店舗の実行を止めない為に例外はログ出力した上で握りつぶす
                    Log.Error(string.Format("GetReservationBatch End Error <KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}>", CdKaisya, CdTenpoList, strCurrentDate));
                    // おもてなし-1203 sh.ka 2019/08/28 START
                    //Log.Error(e.Message);
                    //Log.Error(e.StackTrace);
                    Log.Error(e.ToString());
                        // おもてなし-1203 sh.ka 2019/08/28 END
                    }

                //バッチ処理で発生したSQLログを同期書き込み
                LogManager.GetInstance().LogsWriteSync();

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
