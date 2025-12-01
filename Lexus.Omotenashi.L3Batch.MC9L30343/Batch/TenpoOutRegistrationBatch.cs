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
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;

namespace Lexus.Omotenashi.L3Batch
{
    class TenpoOutRegistrationBatch
    {
        private const string FUNC_ID = "MC9L30343";

        //サービスコンテキスト生成
        static MC9L30343ServiceContext ServiceContext = new MC9L30343ServiceContext("MC9L30343");

        // 販売店コード
        private static string _hanbaitenCd;

        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch MC9L30343", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("TenpoOutRegistrationBatchStart. "));

            try
            {
                //L0コンテキスト取得
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // 販売店コード存在チェック
                var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // コンテキストに販売店コードを設定
                l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);
                ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);
                _hanbaitenCd = hanbaitenCd;

                List<BatchTargetTenpoModel> tList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                // 対象店舗分処理を繰り返す
                for (int i = 0; i < tList.Count; i++)
                {
                    TaitenProcess(tList[i].CdKaisya, tList[i].CdTenpo);
                }

                //サービスコンテキスト生成
                MC9L30343ServiceContext cont = new MC9L30343ServiceContext("MC9L30343", _hanbaitenCd);

                // 販売店毎にデータを削除
                cont.TenpoOut.DeleteTVWL307T();
                cont.TenpoOut.DeleteTVWL313T();
                cont.TenpoOut.DeleteTVWL318T();
                cont.TenpoOut.DeleteTVWL021T();
                cont.TenpoOut.DeleteTVWL022T();
                cont.TenpoOut.DeleteTVWL310T();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

            //バッチ処理で発生したSQLログを同期書き込み
            LogManager.GetInstance().LogsWriteSync();

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("TenpoOutRegistrationBatchEnd. "));

            //一秒間（1000ミリ秒）停止する
            System.Threading.Thread.Sleep(1000);

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch MC9L30343", DateTime.Now);

        }

        static void TaitenProcess(string kaisyaCode, string tenpoCode)
        {

            DateTime tenpoOutDateTime = DateTime.Today.AddSeconds(-1);


            //設定値をログ出力
            Log.Info(string.Format("[KaisyaCode]:{0}, [TenpoCode]:{1}, [NowTime]:{2}, [tenpoOutDateTime]:{3}", kaisyaCode, tenpoCode, System.DateTime.Now, tenpoOutDateTime));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}, NowTime:{2}, tenpoOutDateTime:{3}", kaisyaCode, tenpoCode, System.DateTime.Now, tenpoOutDateTime);

            try
            {
                // 退店対象のリストを取得する
                MC9L30343Model model = ServiceContext.TenpoOut.GetTaitenCstmr(kaisyaCode, tenpoCode);

                // 退店処理を実行する
                for (int i = 0; i < model.list.Count; i++)
                {
                    // 対象の子を退店登録
                    TaitenToroku(kaisyaCode, tenpoCode, model.list[i]);
                }
                ServiceContext.TenpoOut.SetLraiten(kaisyaCode, tenpoCode);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

        }

        static void TaitenToroku(string kaisyaCode, string tenpoCode, MC9L30343Cstmr target) 
        {
            //サービスコンテキスト生成
            MC9L30343ServiceContext cont = new MC9L30343ServiceContext("MC9L30343", _hanbaitenCd);

            try
            {
                // トランザクション開始
                cont.Start();

                // 退店登録
                int upcnt = cont.TenpoOut.SetTaiten(kaisyaCode, tenpoCode, target);

                //0.1秒間（100ミリ秒）停止する
                System.Threading.Thread.Sleep(100);

                // 退店登録が正常終了かつ親チップの時
                if (upcnt > 0 && target.kbChip == L3Constant.DB.KB_RCHIP.PARENT)
                {
                    var l3context = new L3ServiceContext(FUNC_ID, _hanbaitenCd);
                    var l0context = new L0ServiceContext(FUNC_ID, cont);

                    CommonParameter cp = new CommonParameter(FUNC_ID, kaisyaCode, tenpoCode);

                    // SCの紐づけ解除
                    l0context.ScStaffControlService.SetScOutaiCancel(cp, target.cdRtt);

                    // RFIDタグ紐づけ解除
                    l0context.RFtagInfo.DeleteRFIDNotSendNotify(cp.cdKaisya, cp.cdTenpo, target.cdRtt);

                    // NSKのAPI呼出
                    l0context.ReservationsCustomer.Leave(target.cdRtt);
                    l0context.NotifyVisitInfomationService.Leave(target.cdRtt, DateTime.Today.AddSeconds(-1), PgConst.UketsukeTaitenCancel.TAITEN);


                }

                // コミット
                cont.Success();
            }
            catch(Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** TaitenToroku 失敗 *** cdRtt={0} cstmrId={1} noChip={2} kbChip={3}", target.cdRtt, target.cstmrId, target.noChip, target.kbChip));

                // ロールバック
                cont.Abort();
            }
        }
    }
}
