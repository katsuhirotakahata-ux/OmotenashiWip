using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;

namespace Lexus.Omotenashi.L0Batch.BC9L09913
{
    class LtcFlagUpdateBatch
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "BC9L09913";

        /// <summary>
        /// LTC対象販売店
        /// </summary>
        private const string LTC_HANBAITEN = "1";

        /// <summary>
        /// メイン処理
        /// 夜間１回にLTCフラグを更新する。（TM東京のみ）
        /// </summary>
        /// <param name="args">パラメータ</param>
        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch {1}", DateTime.Now, FUNC_ID);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("LtcFlagUpdateBatch Start. "));

            try
            {
                //サービスコンテキスト生成
                L0ServiceContext context = new L0ServiceContext(FUNC_ID);

                // 販売店コード存在チェック
                var hanbaitenCd = context.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // 販売店コードを取得
                context.SetCdHanbaitenFunc(() => hanbaitenCd);

                // LTCフラグを取得
                var ltcFlg = context.BC9L09913.GetLtcFlg();

                // LTC対象販売店チェック
                if (ltcFlg != LTC_HANBAITEN)
                {
                    Log.Info("LTC対象外の販売店です");
                    return;
                }

                try
                {
                    //設定値をログ出力
                    Log.Info(string.Format("hanbaitenCd:{0};", hanbaitenCd));

                    //設定値をコンソール出力
                    Console.WriteLine("hanbaitenCd:{0};", hanbaitenCd);

                    context = new L0ServiceContext(FUNC_ID, hanbaitenCd);

                    // トランザクション開始
                    context.Start();

                    //LTCフラグを更新する
                    context.BC9L09913.UpdateLtc();

                    // コミット
                    context.Success();

                }
                catch (Exception ex)
                {
                    // ロールバック
                    context.Abort();
                    Log.Error(string.Format("LTCフラグ更新失敗"));
                    Log.Error(ex.ToString());
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }

            //バッチ処理で発生したSQLログを同期書き込み
            LogManager.GetInstance().LogsWriteSync();

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch {1}", DateTime.Now, FUNC_ID);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("LTCフラグ更新成功"));
        }
    }
}
