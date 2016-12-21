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
    class GetReservationBatch
    {
        static void Main(string[] args)
        {
            // バッチ処理開始時間をログ出力
            Log.Info(string.Format("GetReservationBatchStart. "));

            // 来店予定取得API（他システムDB抽出）呼び出し
            L1ServiceContext cont = new L1ServiceContext("BC9L10104");
            string kaisyaCode = ConfigurationManager.AppSettings["KaisyaCode"];
            string[] tenpoCodes = ConfigurationManager.AppSettings["TenpoCode"].Split(',');
            string strCurrentDate = ConfigurationManager.AppSettings["CurrentDate"];
            foreach (string tenpoCode in tenpoCodes)
            {
                cont.GetReservationBatch.GetReservationBatch(kaisyaCode, tenpoCode, strCurrentDate);
            }
            // バッチ処理終了時間をログ出力
            Log.Info(string.Format("GetReservationBatchEnd. "));
        }
    }
}
