using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.Common.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lexus.Omotenashi.L2Biz.Service
{
    class BC9L20140Service : BaseService<L2ServiceContext, L2DbAccessContext>, IBC9L20140Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public BC9L20140Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顔画像削除バッチ
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="facePicturePath">顔画像のルートパス</param>
        /// <param name="jyogaiJikan">除外時間</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public void DelFaceImgBatch(string kaisyaCd, string tenpoCd, string facePicturePath, decimal jyogaiJikan)
        {
            if (facePicturePath.Substring(facePicturePath.Length - 1, 1) != "\\") {
                facePicturePath = facePicturePath + "\\";
            }

            L0ServiceContext l0ServiceContext = new L0ServiceContext("BC9L20140");
            string faceImgSaveFlg = "";

            try
            {
                //設定値マスタ取得APIを用いて顔認証画像保存フラグを取得する
                faceImgSaveFlg = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L02", "0003").SettingValue;
            }
            catch (Exception e) {
                throw new Exception("顔認証画像保存フラグが取得できません");
            }

            //削除対象データの取得
            DataTable dt = this.DbContext.BC9L20140Repository.GetDelFaceImgs(kaisyaCd, tenpoCd, jyogaiJikan, faceImgSaveFlg);

            if (dt.Rows.Count > 0) {
                foreach (DataRow item in dt.Rows)
                {
                    try
                    {
                        File.Delete(facePicturePath + item["MJ_SKAOIMG"].ToString());
                    }
                    catch {
                        Log.Error(string.Format("File({0})を削除失敗しました", item["MJ_SKAOIMG"].ToString()));
                    }
                    try
                    {
                        File.Delete(facePicturePath + item["MJ_LKAOIMG"].ToString());
                    }
                    catch
                    {
                        Log.Error(string.Format("File({0})を削除失敗しました", item["MJ_LKAOIMG"].ToString()));
                    }
                    try
                    {
                        File.Delete(facePicturePath + item["MJ_SSKAOIMG"].ToString());
                    }
                    catch
                    {
                        Log.Error(string.Format("File({0})を削除失敗しました", item["MJ_SSKAOIMG"].ToString()));
                    }

                    int ret = this.DbContext.BC9L20140Repository.UpdateFaceNotifyHistory(decimal.Parse(item["CD_KAOTUTI"].ToString()));
                }
            }
        }
        #endregion
    }
}
