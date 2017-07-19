using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using Lexus.Omotenashi.L2Biz.Service;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Batch
{
    class DelFaceImgBatch
    {
        static void Main(string[] args)
        {
            // バッチ処理開始時間をログ出力
            Log.Info(string.Format("DelFaceImgBatchStart. "));

            try
            {
                string kaisyaCd = ConfigurationManager.AppSettings["KaisyaCd"];
                if (string.IsNullOrWhiteSpace(kaisyaCd))
                {
                    throw new Exception("会社コードは必須です");
                }

                string tenpoCd = ConfigurationManager.AppSettings["TenpoCd"];
                if (string.IsNullOrWhiteSpace(tenpoCd))
                {
                    throw new Exception("店舗コードは必須です");
                }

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

                L2ServiceContext l2ServiceContext = new L2ServiceContext("BC9L20140");

                l2ServiceContext.BC9L20140Service.DelFaceImgBatch(kaisyaCd, tenpoCd, facePicturePath, jyogaiJikanInt);

                // バッチ処理終了時間をログ出力
                Log.Info(string.Format("DelFaceImgBatchEnd. "));

            }
            catch (Exception e) {
                Log.Error(e.Message);
                Log.Info(string.Format("DelFaceImgBatchBadEnd. "));
            }
        }
    }
}
