using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Service;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
namespace Lexus.Omotenashi.L2Batch
{
    /// <summary>
    /// ゲートカメラ画像削除バッチ
    /// </summary>s
	class DelGCameraImgBatch
	{
		#region 非公開定数

		/// <summary>
		/// 機能ID
		/// </summary>
		private const string FUNC_ID = "BC9L20154";

		#endregion

		#region 公開関数

		/// <summary>
		/// メイン処理
		/// </summary>
		/// <param name="args"></param>
		static void Main(string[] args)
		{
			L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);
			L2ServiceContext l2ServiceContext = new L2ServiceContext(FUNC_ID);
			//保存基準日付
			string dateSeparation = "";
			
			// バッチ処理開始をログ出力
			Log.Info(string.Format("DelGCameraImgBatch Start. "));

			try
			{
				//設定項目の確認 ゲートカメラ画像のルートパス
				string gCameraPicturePath = ConfigurationManager.AppSettings["GCameraPicturePath"];
				if (string.IsNullOrWhiteSpace(gCameraPicturePath))
				{
					throw new Exception("ゲートカメラ画像のパス設定は必須です");
				}
				if (!Directory.Exists(gCameraPicturePath))
				{
					throw new Exception("ゲートカメラ画像のパスが存在しません");
				}

                // 販売店コード存在チェック
                var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // コンテキストに販売店コードを設定
                l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);
                l2ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);

                //設定項目の確認 保存期間
                string daysKeepPictures = ConfigurationManager.AppSettings["DaysKeepPictures"];
				int daysKeepPicturesInt;
				if (string.IsNullOrWhiteSpace(daysKeepPictures))
				{
					throw new Exception("ゲートカメラ画像の保存期間設定は必須です");
				}
				if (!int.TryParse(daysKeepPictures, out daysKeepPicturesInt) || daysKeepPicturesInt < 0)
				{
					throw new Exception("ゲートカメラ画像の保存期間は0以上の値を設定してください");
				}


				//保存基準日付を算出
				DateTime date = DateTime.Today.AddDays(-daysKeepPicturesInt);
				dateSeparation = date.ToString("yyyyMMdd");

				//処理対象の会社コード、店鋪コードのリストを取得
				List<BatchTargetTenpoModel> batchTargetList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

				//リストに対して削除処理を実行
				foreach (var item in batchTargetList)
				{
					Log.Info(string.Format("Delete GateCamera Image Start<KaisyaCode:{0}, TenpoCode:{1}>", item.CdKaisya, item.CdTenpo));
					l2ServiceContext.BC9L20154Service.DelGCameraImgBatch(item.CdKaisya, item.CdTenpo, gCameraPicturePath, dateSeparation);
					Log.Info(string.Format("Delete GateCamera Image End<KaisyaCode:{0}, TenpoCode:{1}>", item.CdKaisya, item.CdTenpo));
				}

                //バッチ処理で発生したSQLログを同期書き込み
                LogManager.GetInstance().LogsWriteSync();

                //バッチ処理終了をログ出力
                Log.Info(string.Format("DelGCameraImgBatch End. "));
			}
			catch (Exception e)
			{
				Log.Error(e.Message, e.StackTrace);
				Log.Info(string.Format("DelGCameraImgBatch End. "));
			}


		}

		#endregion
	}
}
