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
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using System.Diagnostics;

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
        /// 共通設定：会社コード、店舗コード：*
        /// </summary>
        private const string COMMON_CD_KAISYA_TENPO = "*";

        /// <summary>	
        /// DB更新対象テーブル名	
        /// </summary>	
        private const string UPDATE_DB = "TBSA001G,TBSA005G,TBTEC04G,TBTEC08G,TBTEC13G,TBTEC05G,TBTEC12G,TBTEC10G,TBAZ000M,TBAZ001M,TBAZ015M,TBAZ016M,TBAZ006M,TBAZ017M,TBAZ018M,TBAZ020M";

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
                    param.listKaisyaAndTenpo = ListKaisyaAndTenpo;
                    param.kbCaller = GetReservationBatchService.SMB_CODE;
                    param.strCurrentDate = strCurrentDate;

                    cont.GetReservationBatch.GetReservationBatch(param);

                    Log.Info(string.Format("GetReservationBatch End {0:yyyy/MM/dd HH:mm:ss} <KaisyaCode:{1}, TenpoCode:{2}, CurrentDate:{3}>"
                        , DateTime.Now, CdKaisya, CdTenpoList, strCurrentDate));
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
                    Environment.Exit(e.HResult);
                }

                //バッチ処理で発生したSQLログを同期書き込み
                LogManager.GetInstance().LogsWriteSync();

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
