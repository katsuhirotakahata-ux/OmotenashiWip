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

namespace Lexus.Omotenashi.L1Batch
{
    /// <summary>
    /// 各他システムからおもてなし予約情報を作成するバッチ
    /// </summary>
    class GetReservationBatch
    {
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
                L1ServiceContext cont = new L1ServiceContext("BC9L10104");
                // configから設定値を取得
                string kaisyaCode = ConfigurationManager.AppSettings["KaisyaCode"];
                string[] tenpoCodes = ConfigurationManager.AppSettings["TenpoCode"].Split(',');
                string strCurrentDate = ConfigurationManager.AppSettings["CurrentDate"];
                // 設定値をログ出力
                Log.Info(string.Format("KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}"
                    , kaisyaCode, string.Join(",", tenpoCodes), strCurrentDate));
                // 設定値をコンソール出力
                Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}"
                    , kaisyaCode, string.Join(",", tenpoCodes), strCurrentDate);
                foreach (string tenpoCode in tenpoCodes)
                {
                    // 他システムDB抽出 呼び出し
                    cont.GetReservationBatch.GetReservationBatch(kaisyaCode, tenpoCode, strCurrentDate);
                }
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
    }
}
