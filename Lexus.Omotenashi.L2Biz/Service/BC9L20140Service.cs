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
        /// <returns></returns>
        /// <remarks></remarks>
        public void DelFaceImgBatch(string kaisyaCd, string tenpoCd, string facePicturePath)
        {
            if (facePicturePath.Substring(facePicturePath.Length - 1, 1) != "\\")
            {
                facePicturePath = facePicturePath + "\\";
            }

            L0ServiceContext l0ServiceContext = new L0ServiceContext("BC9L20140");
            string faceImgSaveFlg = "";

            try
            {
                //設定値マスタ取得APIを用いて顔認証画像保存フラグを取得する
                faceImgSaveFlg = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L02", "0003").SettingValue;
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                throw new Exception("顔認証画像保存フラグが取得できません");
            }

            // もしコネクションが閉じている場合はオープンする
            if (DbContext.Connection.State != System.Data.ConnectionState.Open)
            {
                DbContext.Connection.Open();
            }

            // トランザクション開始
            using (var transaction = DbContext.Connection.BeginTransaction())
            {
                try
                {
                    // 顔認証非通知設定削除
                    int faceDelete = this.DbContext.BC9L20140Repository.DeleteFaceRecognitionNonNotify(kaisyaCd, tenpoCd);

                    // 来店_客リスト削除
                    int deleteVisitList = this.DbContext.BC9L20140Repository.DeleteVisitList(kaisyaCd, tenpoCd);

                    //削除対象データの取得
                    DataTable dt = this.DbContext.BC9L20140Repository.GetDelFaceImgs(kaisyaCd, tenpoCd);

                    if (dt.Rows.Count > 0)
                    {
                        Log.Info(string.Format("対象{0}件", dt.Rows.Count));
                        string path = string.Empty;
                        foreach (DataRow item in dt.Rows)
                        {
                            try
                            {
                                path = facePicturePath + item["MJ_SKAOIMG"].ToString();
                                if (File.Exists(path))
                                {
                                    File.Delete(path);
                                    Log.Info("Delete File (S): CD_KAOTUTI=" + item["CD_KAOTUTI"].ToString());
                                }
                                else
                                {
                                    Log.Info("Not Exists File (S): CD_KAOTUTI=" + item["CD_KAOTUTI"].ToString());
                                }
                            }
                            catch
                            {
                                Log.Error(string.Format("File({0})を削除失敗しました", path));
                            }
                            try
                            {
                                path = facePicturePath + item["MJ_LKAOIMG"].ToString();
                                if (File.Exists(path))
                                {
                                    File.Delete(path);
                                    Log.Info("Delete File (L): CD_KAOTUTI=" + item["CD_KAOTUTI"].ToString());
                                }
                                else
                                {
                                    Log.Info("Not Exists File (L): CD_KAOTUTI=" + item["CD_KAOTUTI"].ToString());
                                }
                            }
                            catch
                            {
                                Log.Error(string.Format("File({0})を削除失敗しました", path));
                            }
                            try
                            {
                                path = facePicturePath + item["MJ_SSKAOIMG"].ToString();
                                if (File.Exists(path))
                                {
                                    File.Delete(path);
                                    Log.Info("Delete File (SS): CD_KAOTUTI=" + item["CD_KAOTUTI"].ToString());
                                }
                                else
                                {
                                    Log.Info("Not Exists File (SS): CD_KAOTUTI=" + item["CD_KAOTUTI"].ToString());
                                }
                            }
                            catch
                            {
                                Log.Error(string.Format("File({0})を削除失敗しました", path));
                            }

                            // 顔通知履歴削除
                            int deleteFaceNotifyHistory = this.DbContext.BC9L20140Repository.DeleteFaceNotifyHistory(kaisyaCd, tenpoCd);
                        }
                    }
                    else
                    {
                        Log.Info("対象なし");
                    }

                    // コミット
                    transaction.Commit();

                }
                catch (ApplicationException e)
                {
                    // エラー発生時ロールバックする
                    transaction.Rollback();

                    Log.Error(string.Format("会社コード:{0},店舗コード:{1},例外発生処理名:{2}", kaisyaCd, tenpoCd, e));
                }
            }
        }
        #endregion
    }
}
