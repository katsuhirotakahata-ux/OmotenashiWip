using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L1Batch.BC9L10109.SfApi;
using Lexus.Omotenashi.L1Biz.Service;
using Lexus.Omotenashi.L1Biz.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using System.Diagnostics;

namespace Lexus.Omotenashi.L1Batch.BC9L10109
{
    class GetReservationBatch
    {
        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "BC9L10109";

        /// <summary>
        /// 処理結果 正常終了
        /// </summary>
        private const string RESULT_SUCCESS = "0";
        /// <summary>
        /// 処理結果 異常終了
        /// </summary>
        private const string RESULT_ERROR = "1";

        /// <summary>
        /// 信頼されない証明書を回避する
        /// </summary>
        private const string AVOID_CERTIFICATES = "1";

        /// <summary>
        /// 共通設定：会社コード、店舗コード：*
        /// </summary>
        private const string COMMON_CD_KAISYA_TENPO = "*";

        /// <summary>
        /// DB更新対象テーブル名
        /// </summary>
        private const string UPDATE_DB = "TBSA001G,TBSA005G,TBTEC04G,TBTEC08G,TBTEC13G,TBTEC05G,TBTEC12G,TBTEC10G,TBAZ000M,TBAZ001M,TBAZ006M,TBAZ015M,TBAZ016M,TBAZ017M,TBAZ018M,TBAZ020M";

        #endregion

        #region 公開関数
        /// <summary>
        /// メイン関数
        /// </summary>
        /// <param name="args">引数</param>
        static void Main(string[] args)
        {
            // バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L10109", DateTime.Now);
            // バッチ処理開始時間をログ出力
            Log.Info(string.Format("GetReservationBatchStart. "));

            try
            {
                // テスト環境証明書回避フラグ
                string isMock = ConfigurationManager.AppSettings["IsMock"];
                if (isMock == AVOID_CERTIFICATES)
                {
                    // ----テスト用、SSL通信で信頼されない証明書を回避する-------------------------------------------------
                    ServicePointManager.ServerCertificateValidationCallback += (s, cert, chain, sslPolicyErrors) => true;
                    // ----------------------------------------------------------------------------------------------------
                }
                System.Net.ServicePointManager.SecurityProtocol =
                    System.Net.SecurityProtocolType.Tls12 | System.Net.ServicePointManager.SecurityProtocol;

                // SFDCログインユーザー
                string username = ConfigurationManager.AppSettings["SFDCUserID"];
                // SFDCログインパスワード
                string password = ConfigurationManager.AppSettings["SFDCPassword"];

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    // SFDCログインユーザーまたはパスワードが存在しない場合は処理終了
                    Log.Info(string.Format("GetReservationBatchEnd. No SFDC UserID Password"));
                    Environment.Exit(0);
                    return;
                }

                SoapClient client = new SoapClient();
                LoginResult lr;
                // SFDCログイン
                lr = client.login(null, null, username, password);

                // サービスコンテキスト生成
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // 販売店コード存在チェック
                var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);
                
                // コンテキストに販売店コードを設定
                l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);

                // 腹持ちDBの更新を行う
                string furiwakeKunPath = ConfigurationManager.AppSettings["FuriwakeKunPath"];

                Log.Info(string.Format("ふりわけくんバッチ実行 Start filePath:{0}", furiwakeKunPath));
                Process proc = new Process();
                proc.StartInfo.FileName = furiwakeKunPath;
                proc.StartInfo.Arguments = "--dlr=" + hanbaitenCd + " " + "--tbl=" + UPDATE_DB;
                proc.Start();
                proc.WaitForExit();
                Log.Info(string.Format("ふりわけくんバッチ実行が終了しました。バッチ名：{0}、終了コード：{1}", furiwakeKunPath, proc.ExitCode.ToString()));

                // configから設定値を取得
                string strCurrentDate = ConfigurationManager.AppSettings["CurrentDate"];

                // 処理対象の会社コード、店鋪コードのリストを取得
                List<BatchTargetTenpoModel> batchTargetList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                if (batchTargetList == null || !batchTargetList.Any())
                {
                    // 処理対象が存在しない場合は処理終了
                    Log.Info(string.Format("GetReservationBatchEnd. No Processing Target"));
                    Environment.Exit(0);
                    return;
                }

                string CdKaisya = string.Join(",", batchTargetList.Select(s => s.CdKaisya));
                string CdTenpoList = string.Join(",", batchTargetList.Select(s => s.CdTenpo));
                List<KaisyaAndTenpo> ListKaisyaAndTenpo = batchTargetList.Select(s => new KaisyaAndTenpo()
                {
                    strKaisya = s.CdKaisya,
                    strTenpo = s.CdTenpo,
                    strSearchCondition = "('" + s.CdKaisya + "','" + string.Join("'),('" + s.CdKaisya + "','", s.CdTenpo.Split(',')) + "')"
                }).ToList();

                // 次期i-CROP-J来店予定取得バッチ処理結果ファイルの保存先を取得
                string filePath = ConfigurationManager.AppSettings["ResultFilePath"];
                if (string.IsNullOrEmpty(filePath))
                {
                    // 結果ファイルのパスが存在しない場合は処理終了
                    Log.Info(string.Format("GetReservationBatchEnd. No result file"));
                    Environment.Exit(0);
                    return;
                }
                string fileName = filePath + "BC9L10109Result.txt";
                // 取得したパスに次期-iCROP-J来店予定取得バッチ処理結果ファイルが存在の判断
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
                    try
                    {
                        // 販売店コードはL0コンテキスト取得時のものを使用する
                        L1ServiceContext cont = new L1ServiceContext(FUNC_ID, hanbaitenCd);
                         Log.Info(string.Format("GetReservationBatch Start {0:yyyy/MM/dd HH:mm:ss} <KaisyaCode:{1}, TenpoCode:{2}, CurrentDate:{3}>"
                        , DateTime.Now, CdKaisya, CdTenpoList, strCurrentDate));
                        GetReservationBatchParamModel param = new GetReservationBatchParamModel();
                        param.kbCaller = GetReservationBatchService.NEXT_ICJ_CODE;
                   　　 param.strKaisya = COMMON_CD_KAISYA_TENPO.PadRight(2);
                   　　 param.strTenpo = COMMON_CD_KAISYA_TENPO.PadRight(3);
                    　　param.listKaisyaAndTenpo = ListKaisyaAndTenpo;
                   　　 param.serverUrl = lr.serverUrl;
                        param.sessionId = lr.sessionId;
                        param.strCurrentDate = strCurrentDate;
                        cont.GetReservationBatch.GetReservationBatch(param);

                        try
                        {
                            // ファイルに書き込む
                            using (LockStreamWriter evidence = new LockStreamWriter(fileName, true))
                            {
                                // 正常終了の処理結果を記載する
                                evidence.WriteLine(string.Format("{0},{1},{2}", CdKaisya, CdTenpoList, RESULT_SUCCESS));
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error(string.Format("GetReservationBatch. evidence output err : appid:{0}, message:{1}", FUNC_ID, ex.Message));
                        }

                    }
                    catch (Exception e)
                    {
                    // 店舗単位でエラーが起こったとしても別店舗の実行を止めない為に例外はログ出力した上で握りつぶす
                    Log.Error(string.Format("GetReservationBatch End Error <KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}>", CdKaisya, CdTenpoList, strCurrentDate));
                    Log.Error(e.ToString());

                        try
                        {
                            // ファイルに書き込む
                            using (LockStreamWriter evidence = new LockStreamWriter(fileName, true))
                            {
                                // 異常終了の処理結果を記載する
                                evidence.WriteLine(string.Format("{0},{1},{2}", CdKaisya, CdTenpoList, RESULT_ERROR));
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error(string.Format("GetReservationBatch. evidence output err : appid:{0}, message:{1}", FUNC_ID, ex.Message));
                        }
                    }

                // 次期J予約削除
                // 販売店コードはL0コンテキスト取得時のものを使用する
                L1ServiceContext cont2 = new L1ServiceContext(FUNC_ID, hanbaitenCd);
                bool isSuccess = cont2.GetReservationBatch.DeleteReservationJikiJ();                //バッチ処理で発生したSQLログを同期書き込み
                LogManager.GetInstance().LogsWriteSync();                // バッチ処理終了メッセージ、コンソール出力
                Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L10109", DateTime.Now);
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
