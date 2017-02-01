using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L3Batch
{
    class GetWorkStatusBatch
    {
        static void Main(string[] args)
        {
            // バッチ処理開始時間をログ出力
            Log.Info(string.Format("GetWorkStatusBatchStart. "));

            try
            {
                string kaisyaCd = ConfigurationManager.AppSettings["KaisyaCd"];
                if (string.IsNullOrWhiteSpace(kaisyaCd))
                {
                    throw new Exception("会社コードは必須です");
                }

                string tenpoCd = ConfigurationManager.AppSettings["TenpoCd"];
                if (string.IsNullOrWhiteSpace(tenpoCd))
                {
                    throw new Exception("店舗コードは必須です");
                }

#if debug
                string jyogaiJikan = ConfigurationManager.AppSettings["JyogaiJikan"];
                decimal jyogaiJikanInt;
                if(string.IsNullOrWhiteSpace(jyogaiJikan)){
                    jyogaiJikanInt = 0;
                }
                else if (!decimal.TryParse(jyogaiJikan, out jyogaiJikanInt) || jyogaiJikanInt <= 0)
                {
                    throw new Exception("除外時間は正の数値を設定してください");
                }
#endif
                L3ServiceContext L3ServiceContext = new L3ServiceContext("MC9L3051");

                // バッチ処理終了時間をログ出力
                Log.Info(string.Format("GetWorkStatusBatchEnd. "));

            }
            catch (Exception e) {
                Log.Error(e.Message);
                Log.Info(string.Format("GetWorkStatusBatchEnd. "));
            }
        }
    }
}
