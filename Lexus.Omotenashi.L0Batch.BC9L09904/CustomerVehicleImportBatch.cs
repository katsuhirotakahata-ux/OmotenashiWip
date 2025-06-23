using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Configuration;

namespace Lexus.Omotenashi.L0Batch.BC9L09904
{
    /// <summary>
    /// 顧客車両取込バッチ
    /// </summary>
    class CustomerVehicleImportBatch
    {
        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args">パラメータ</param>
        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L09904", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("CustomerVehicleImportBatch Start. "));

            //サービスコンテキスト生成
            L0ServiceContext context = new L0ServiceContext("BC9L09904", ConfigurationManager.AppSettings["CD_HANBAITEN"]);

            //configから設定値を取得
            string kaisyaCode = ConfigurationManager.AppSettings["KaisyaCode"];
            string tenpoCode = ConfigurationManager.AppSettings["TenpoCode"];
            string hanbaitenCode = ConfigurationManager.AppSettings["HanbaitenCode"];
            string torikomiKensu = ConfigurationManager.AppSettings["TorikomiKensu"];
            string url = ConfigurationManager.AppSettings["IC9L20101URL"];

            //設定値をログ出力
            Log.Info(string.Format("KaisyaCode:{0}, TenpoCode:{1}, HanbaitenCode:{2}, TorikomiKensu:{3}, IC9L20101URL:{4}"
                , kaisyaCode, tenpoCode, hanbaitenCode, torikomiKensu, url));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}, HanbaitenCode:{2}, TorikomiKensu:{3}, IC9L20101URL:{4}"
                , kaisyaCode, tenpoCode, hanbaitenCode, torikomiKensu, url);

            try
            {
                // トランザクション開始
                context.Start();

                // 顧客車両取込処理
                context.BC9L09904.ProcImport(kaisyaCode, tenpoCode, hanbaitenCode, torikomiKensu, url);

                // コミット
                context.Success();
            }
            catch (Exception ex)
            {
                // ロールバック
                context.Abort();
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

            //バッチ処理で発生したSQLログを同期書き込み
            LogManager.GetInstance().LogsWriteSync();

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L09904", DateTime.Now);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("CustomerVehicleImportBatch End. "));
        }
    }
}
