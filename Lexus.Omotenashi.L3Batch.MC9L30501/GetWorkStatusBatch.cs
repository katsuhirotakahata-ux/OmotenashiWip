//using Lexus.Omotenashi.L3Biz.Service;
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

using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Batch
{
    class GetWorkStatusBatch
    {
        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch MC9L30501", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("GetWorkStatusBatchStart. "));

            //サービスコンテキスト生成
            L3ServiceContext cont = new L3ServiceContext("MC9L30501");

            //configから設定値を取得
            string kaisyaCode = ConfigurationManager.AppSettings["KaisyaCode"];
            string tenpoCode = ConfigurationManager.AppSettings["TenpoCode"];
            int yoyakuTerm = int.Parse(ConfigurationManager.AppSettings["YoyakuTerm"]);
            string fromDate = DateTime.Now.AddDays(-yoyakuTerm).ToString("yyyyMMdd");

            //設定値をログ出力
            Log.Info(string.Format("KaisyaCode:{0}, TenpoCode:{1}, fromDate:{2}", kaisyaCode, tenpoCode, fromDate));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}, fromDate:{2}", kaisyaCode, tenpoCode, fromDate);

            try
            {
                // トランザクション
                cont.Start();

                CommonKey commonKey = new CommonKey() {
                    KaisyaCd = kaisyaCode, TenpoCd = tenpoCode
                };

                // SMB作業実績登録
                cont.VehicleWorkStatus.SetWorkStatus(commonKey, fromDate);
                
                // コミット
                cont.Success();

                // 更新された通知IDを取得する
                List<string> rttIdList = cont.VehicleWorkStatus.GetUpdateCdRttList();

                // 通知対象有無判定を行う
                if (0 < rttIdList.Count)
                {   // 通知対象が有る場合
                    // 作業状況通知
                    cont.L3PushNotify.SendNotifyVehicleWorkStatus(cont.UserId, commonKey, rttIdList);
                }
            }
            catch(Exception ex)
            {
                // ロールバック
                cont.Abort();
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch MC9L30501", DateTime.Now);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("GetWorkStatusBatchEnd. "));
        }
    }
}
