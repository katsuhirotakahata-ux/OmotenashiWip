using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using Lexus.Omotenashi.L2Biz.Service;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Batch
{
    /// <summary>
    /// 顔画像削除バッチ
    /// </summary>
    class DelFaceImgBatch
    {
        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "BC9L20140";

        #endregion

        #region 公開関数
        
        /// <summary>
        /// メイン関数
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            // バッチ処理開始時間をログ出力
            Log.Info(string.Format("DelFaceImgBatchStart. "));

            try
            {
                string facePicturePath = ConfigurationManager.AppSettings["FacePicturePath"];
                if (string.IsNullOrWhiteSpace(facePicturePath))
                {
                    throw new Exception("顔画像のパス設定は必須です");
                }
                if (!Directory.Exists(facePicturePath))
                {
                    throw new Exception("顔画像パスが存在しません");
                }

                string jyogaiJikan = ConfigurationManager.AppSettings["JyogaiJikan"];
                decimal jyogaiJikanInt;
                if(string.IsNullOrWhiteSpace(jyogaiJikan)){
                    jyogaiJikanInt = 0;
                }
                else if (!decimal.TryParse(jyogaiJikan, out jyogaiJikanInt) || jyogaiJikanInt <= 0)
                {
                    throw new Exception("除外時間は正の数値を設定してください");
                }

                //処理対象の会社コード、店鋪コードのリストを取得
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);
                List<BatchTargetTenpoModel> batchTargetList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                if (batchTargetList == null || !batchTargetList.Any())
                {
                    // 処理対象が存在しない場合は処理終了
                    Log.Info(string.Format("DelFaceImgBatchEnd. No Processing Target"));
                    return;
                }

                L2ServiceContext l2ServiceContext = new L2ServiceContext(FUNC_ID);
                foreach (var item in batchTargetList)
                {
                    Log.Info(string.Format("Delete Face Image Start<KaisyaCode:{0}, TenpoCode:{1}>", item.CdKaisya, item.CdTenpo));
                    l2ServiceContext.BC9L20140Service.DelFaceImgBatch(item.CdKaisya, item.CdTenpo, facePicturePath, jyogaiJikanInt);
                    Log.Info(string.Format("Delete Face Image End<KaisyaCode:{0}, TenpoCode:{1}>", item.CdKaisya, item.CdTenpo));
                }

                // バッチ処理終了時間をログ出力
                Log.Info(string.Format("DelFaceImgBatchEnd. "));
            }
            catch (Exception e) {
                Log.Error(e.Message);
                Log.Info(string.Format("DelFaceImgBatchBadEnd. "));
            }
        }

        #endregion
    }
}
