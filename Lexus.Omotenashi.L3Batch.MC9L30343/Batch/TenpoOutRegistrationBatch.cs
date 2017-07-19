//using Lexus.Omotenashi.L3Biz.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.MC9L30343Biz.Models;
using Lexus.Omotenashi.MC9L30343Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service;

namespace Lexus.Omotenashi.L3Batch
{
    class TenpoOutRegistrationBatch
    {
        private const string FUNC_ID = "MC9L30343";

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
            string tenpoCode = ConfigurationManager.AppSettings["TenpoCode"].PadRight(3, ' ');
            DateTime tenpoOutDateTime = DateTime.Today.AddSeconds(-1);


            //設定値をログ出力
            Log.Info(string.Format("[KaisyaCode]:{0}, [TenpoCode]:{1}, [NowTime]:{2}, [tenpoOutDateTime]:{3}", kaisyaCode, tenpoCode, System.DateTime.Now, tenpoOutDateTime));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}, NowTime:{2}, tenpoOutDateTime:{3}", kaisyaCode, tenpoCode, System.DateTime.Now, tenpoOutDateTime);

            try
            {
                // トランザクション
                ServiceContext.Start();

                var l3context = new L3ServiceContext(FUNC_ID);
                var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);

                CommonParameter cp = new CommonParameter(FUNC_ID, kaisyaCode, tenpoCode);

                // 退店対象のリストを取得する
                MC9L30343Model model = ServiceContext.TenpoOut.GetTaitenCstmr(kaisyaCode, tenpoCode);

                // 退店処理を実行する
                for (int i = 0; i < model.list.Count; i++) 
                {
                    // 対象の子を取得
                    MC9L30343Cstmr target = model.list[i];

                    // 退店登録
                    int upcnt = ServiceContext.TenpoOut.SetTaiten(kaisyaCode, tenpoCode, target);

                    // 退店登録が正常終了かつ親チップの時
                    if (upcnt > 0 && target.kbChip == L3Constant.DB.KB_RCHIP.PARENT) 
                    {
                        // SCの紐づけ解除
                        l3context.scStaff.SetScOutaiCancel(cp, target.cdRtt);

                        // NSKのAPI呼出
                        l0context.ReservationsCustomer.Leave(target.cdRtt);
                        l0context.NotifyVisitInfomationService.Leave(target.cdRtt, DateTime.Today.AddSeconds(-1), PgConst.UketsukeTaitenCalcel.TAITEN);
                    }
                }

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
