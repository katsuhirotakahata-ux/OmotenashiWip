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
    /// 来店予定DBの洗い替え
    /// </summary>
    class ReservationRefresh
    {
        /// <summary>
        /// 来店予定DBの洗い替え、バッチスタート
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L10106", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("ReservationRefreshStart. "));

            //サービスコンテキスト生成
            L1ServiceContext cont = new L1ServiceContext("BC9L10106");

            //configから設定値を取得
            string kaisyaCode = ConfigurationManager.AppSettings["KaisyaCode"];
            string[] tenpoCodes = ConfigurationManager.AppSettings["TenpoCode"].Split(',');
            string strCurrentDate = ConfigurationManager.AppSettings["CurrentDate"];

            //設定値をログ出力
            Log.Info(string.Format("KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}"
                , kaisyaCode, string.Join(",",tenpoCodes), strCurrentDate));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}"
                , kaisyaCode, string.Join(",", tenpoCodes), strCurrentDate);

            foreach (string tenpoCode in tenpoCodes)
            {
                //他システムDB抽出 呼び出し
                cont.ReservationRefreshBatch.ReservationRefresh(kaisyaCode, tenpoCode, strCurrentDate);
            }

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L10106", DateTime.Now);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("ReservationRefreshEnd. "));
        }
    }
}
