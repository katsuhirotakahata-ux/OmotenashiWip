using Lexus.Omotenashi.L1Biz.Service;
using System.Collections.Generic;
using System.Configuration;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using System.Diagnostics;

namespace Lexus.Omotenashi.L1Batch
{
	/// <summary>
	/// 来店予定DBの洗い替え
	/// </summary>
	class ReservationRefresh
	{
		private const string FUNC_ID = "BC9L10106";

        /// <summary>
        /// DB更新対象テーブル名
        /// </summary>
        private const string UPDATE_DB = "TBTEC04G,TBTEC08G,TBTEC10G,TBAZ000M,TBAZ001M,TBAZ016M";

        /// <summary>
        /// 来店予定DBの洗い替え、バッチスタート
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
		{
			//バッチ処理開始時間をログ出力
			Log.Info("ReservationRefreshStart. ");

            //サービスコンテキスト生成
            //L0コンテキスト取得
            L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

            // 販売店コード存在チェック
            var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);

			// コンテキストに販売店コードを設定
            l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);

            // 腹持ちDBの更新を行う
            string furiwakeKunPath = ConfigurationManager.AppSettings["FuriwakeKunPath"];

            Log.Info(string.Format("ふりわけくんバッチ実行 Start filePath:{0}", furiwakeKunPath));
            Process proc = new Process();
            proc.StartInfo.FileName = furiwakeKunPath;
            proc.StartInfo.Arguments = "--dlr=" + hanbaitenCd + " " + "--tbl=" + UPDATE_DB;
            proc.Start();
            proc.WaitForExit();
            Log.Info(string.Format("ふりわけくんバッチ実行が終了しました。バッチ名：{0}、終了コード：{1}", furiwakeKunPath, proc.ExitCode.ToString()));

            // 販売店コードはL0コンテキスト取得時のものを使用する
            L1ServiceContext cont = new L1ServiceContext(FUNC_ID, hanbaitenCd);

			//処理対象の会社コード、店鋪コードのリストを取得
			List<BatchTargetTenpoModel> batchTargetList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);


			//configから処理日付を取得
			//処理日付が指定されていない場合は、当日を処理日付として処理を行う(ビジネスロジック内で判定)
			string strCurrentDate = ConfigurationManager.AppSettings["CurrentDate"];

			//バッチパラメタをログ出力
			Log.Info("parameter setttings");
			Log.Info(string.Format("CurrentDate=[{0}]",strCurrentDate));
			Log.Info(string.Format("Batch Targets Count=[{0}]", batchTargetList.Count));
			//処理対象の会社コード、店鋪コード一覧をログ出力
			foreach (var batchTarget in batchTargetList)
			{
				Log.Info(string.Format("CdKaisya=[{0}],CdTenpo=[{1}]", batchTarget.CdKaisya, batchTarget.CdTenpo));
			}

			foreach (var batchTarget in batchTargetList)
			{
				//開始ログ出力
				Log.Info(string.Format("Update Resrvation Start<KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}>"
					, batchTarget.CdKaisya, batchTarget.CdTenpo, strCurrentDate));

				//来店予定フラグ更新
				cont.ReservationRefreshBatch.ReservationRefresh(batchTarget.CdKaisya, batchTarget.CdTenpo, strCurrentDate);

				//終了ログ出力
				Log.Info(string.Format("Update Resrvation End<KaisyaCode:{0}, TenpoCode:{1}, CurrentDate:{2}>"
					, batchTarget.CdKaisya, batchTarget.CdTenpo, strCurrentDate));
			}

            //バッチ処理で発生したSQLログを同期書き込み
            LogManager.GetInstance().LogsWriteSync();

            //バッチ処理終了時間をログ出力
            Log.Info("ReservationRefreshEnd. ");
		}
	}
}
