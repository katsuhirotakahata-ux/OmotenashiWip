using Lexus.Omotenashi.L1Biz.Service;
using System.Collections.Generic;
using System.Configuration;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L1Batch
{
    /// <summary>
    /// 来店予定DBの洗い替え
    /// </summary>
    class ReservationRefresh
    {
		private const string FUNC_ID = "BC9L10106";

        /// <summary>
        /// 来店予定DBの洗い替え、バッチスタート
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("ReservationRefreshStart. "));

            //サービスコンテキスト生成
			//L0コンテキスト取得
			L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

			L1ServiceContext cont = new L1ServiceContext(FUNC_ID);

			//処理対象の会社コード、店鋪コードのリストを取得
			List<BatchTargetTenpoModel> batchTargetList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTnpo(FUNC_ID);


            //configから前回処理日を取得
            string strCurrentDate = ConfigurationManager.AppSettings["CurrentDate"];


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

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("ReservationRefreshEnd. "));
        }
    }
}
