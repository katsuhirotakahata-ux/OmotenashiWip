//using Lexus.Omotenashi.L3Biz.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Models;


namespace Lexus.Omotenashi.L3Batch
{
    class NoticeWorkWarningBatch
    {

        private const string FUNC_ID = "MC9L30340";

        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch MC9L30340", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("NoticeWorkWarningBatchStart. "));

            //サービスコンテキスト生成
            L3ServiceContext cont = new L3ServiceContext("MC9L30340");

            //configから設定値を取得
            string kaisyaCode = ConfigurationManager.AppSettings["KaisyaCode"];
            string tenpoCode = ConfigurationManager.AppSettings["TenpoCode"];

            //設定値をログ出力
            Log.Info(string.Format("KaisyaCode:{0}, TenpoCode:{1}", kaisyaCode, tenpoCode));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}", kaisyaCode, tenpoCode);

            try
            {
                // トランザクション
                cont.Start();

                if (string.IsNullOrWhiteSpace(kaisyaCode))
                {
                    throw new Exception("*** 会社コードは必須です ***");
                }
                if (string.IsNullOrWhiteSpace(tenpoCode))
                {
                    throw new Exception("*** 店舗コードは必須です ***");
                }

                CommonParameter commonParam = new CommonParameter(FUNC_ID)
                {
                    cdKaisya = kaisyaCode,
                    cdTenpo = tenpoCode
                };

                // 警告通知処理
                cont.NoticeWorkWarning.Notice(commonParam);
                
                // コミット
                cont.Success();
            }
            catch(Exception ex)
            {
                // ロールバック
                cont.Abort();
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

            //バッチ処理終了時間をログ出力
            Log.Info("NoticeWorkWarningBatchEnd. ");

            //一秒間（1000ミリ秒）停止する
            System.Threading.Thread.Sleep(1000);

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch MC9L30340", DateTime.Now);
        }
    }
}
