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
using Lexus.Omotenashi.MC9L30343Biz.Service;

namespace Lexus.Omotenashi.L3Batch
{
    class TenpoOutRegistrationBatch
    {
        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch MC9L30343", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("TenpoOutRegistrationBatchStart. "));

            //サービスコンテキスト生成
            MC9L30343ServiceContext ServiceContext = new MC9L30343ServiceContext("MC9L30343");

            //configから設定値を取得
            string kaisyaCode = ConfigurationManager.AppSettings["KaisyaCode"];
            string tenpoCode = ConfigurationManager.AppSettings["TenpoCode"];
            DateTime execDateTime = System.DateTime.Now;
            DateTime tenpoOutDateTime = DateTime.Today.AddSeconds(-1);


            //設定値をログ出力
            Log.Info(string.Format("[KaisyaCode]:{0}, [TenpoCode]:{1}, [execDateTime]:{2}, [tenpoOutDateTime]:{3}", kaisyaCode, tenpoCode, execDateTime, tenpoOutDateTime));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}, execDateTime:{2}, tenpoOutDateTime:{3}", kaisyaCode, tenpoCode, execDateTime, tenpoOutDateTime);

            try
            {
                // トランザクション
                ServiceContext.Start();

                // 退店登録処理を実行する
                ServiceContext.TenpoOut.Regist(kaisyaCode, tenpoCode, execDateTime, tenpoOutDateTime);

                // コミット
                ServiceContext.Success();
            }
            catch(Exception ex)
            {
                // ロールバック
                ServiceContext.Abort();
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("TenpoOutRegistrationBatchEnd. "));

            //一秒間（1000ミリ秒）停止する
            System.Threading.Thread.Sleep(1000);

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch MC9L30343", DateTime.Now);

        }
    }
}
