using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Configuration;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20115_来店表示(管理モニター)サービス
    /// </summary>
    public class SC9L20115Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20115Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20115Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class AreaType
        {
            /// <summary>
            /// 来店
            /// </summary>
            public static readonly string Visit = "1";

            /// <summary>
            /// 店内
            /// </summary>
            public static readonly string Store = "2";

            /// <summary>
            /// 退店
            /// </summary>
            public static readonly string Close = "3";

            /// <summary>
            /// 削除/非通知
            /// </summary>
            public static readonly string Delete = "4";
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知チップ表示エリア情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaType">エリアタイプ</param>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>エリア情報</returns>
        public SC9L20115AreaData GetAreaData(string kaisyaCd, string tenpoCd, string areaType, string searchType, string searchValue, string[] cameraCd = null) 
        {
            SC9L20115AreaData ret = new SC9L20115AreaData();

            ret.dispAreaType = areaType;
            ret.VisitChipList = GetRaitenInfoList(kaisyaCd, tenpoCd, areaType, searchType, searchValue, cameraCd);
            ret.RaitenMokutekiList = GetRaitenmokutekiList(kaisyaCd, tenpoCd);

            return ret;
        }

        /// <summary>
        /// アンドン情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public SC9L20115AndonAreaData GetAndonData(string kaisyaCd, string tenpoCd)
        {
            SC9L20115AndonAreaData andonData = new SC9L20115AndonAreaData();
            // 来店目的情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetAndonInfo(kaisyaCd, tenpoCd);
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOValueFromDataTable(andonData, dt);
            }

            return andonData;
        }

        /// <summary>
        /// 顔認識エリア情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="timeType">取得時間</param>
        /// <returns></returns>
        public SC9L20115FaceAreaData GetFaceAreaData(string kaisyaCd, string tenpoCd, string timeType)
        {
            // TODO:値設定は仮
            DateTime nowDate = DateTime.Now;
            DateTime stDate;
            DateTime edDate;
            if (timeType.Equals("01"))
            {
                stDate = new DateTime(nowDate.Year, nowDate.Month, nowDate.Day, 0, 0, 0);
                edDate = new DateTime(nowDate.Year, nowDate.Month, nowDate.Day, 11, 59, 59);
            }
            else
            {
                stDate = new DateTime(nowDate.Year, nowDate.Month, nowDate.Day, 12, 0, 0);
                edDate = new DateTime(nowDate.Year, nowDate.Month, nowDate.Day, 23, 59, 59);
            }

            DataTable dt = this.DbContext.SC9L20115Repository.GetNotPeggingFaceInfoList(kaisyaCd, tenpoCd, stDate, edDate);

            List<SC9L20115FaceChipData> list = new List<SC9L20115FaceChipData>();
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            SC9L20115FaceAreaData data = new SC9L20115FaceAreaData();
            data.FaceChipList = list;

            // 顔画像パス構築
            string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
            foreach (var item in data.FaceChipList)
            {
                item.MjSkaoimg = FacePicPath + item.MjSkaoimg;
            }
            return data;
        }

        /// <summary>
        /// 来店通知情報の顔紐づけ情報を更新
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="KokyakuId">顧客ID(使用者)</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <returns>更新結果</returns>
        public int UpdateVisitChipFaceInfo(decimal KaoTutiId, decimal RaitenTutiId, decimal UseKokyakuId, decimal KokyakuId)
        {
            // 更新処理
            return this.DbContext.SC9L20115Repository.UpdateVisitChipFaceInfo(KaoTutiId, RaitenTutiId, UseKokyakuId, KokyakuId);
        }

        /// <summary>
        /// 顔画像情報の削除処理
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>更新結果</returns>
        public int DeleteFaceChip(decimal KaoTutiId)
        {
            // 更新処理
            return this.DbContext.SC9L20115Repository.DeleteFaceChip(KaoTutiId);
        }

        /// <summary>
        /// 来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新結果</returns>
        public int DeleteVisitChip(decimal RaitenTutiId)
        {
            // 更新処理
            return this.DbContext.SC9L20115Repository.DeleteVisitChip(RaitenTutiId);
        }

        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新結果</returns>
        public int DeleteCancelVisitChip(decimal RaitenTutiId)
        {
            // 更新処理
            return this.DbContext.SC9L20115Repository.DeleteCancelVisitChip(RaitenTutiId);
        }

        /// <summary>
        /// Push通知処理を実施します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraCode">更新した来店チップのカメラコード</param>
        /// <param name="TutiIdList">通知IDリスト</param>
        public void ExecutPush(string kaisyaCd, string tenpoCd, string cameraCode, string[] TutiIdList)
        {
            if (!TutiIdList.Any())
            {
                return;
            }

            L0ServiceContext l0ServiceContent = new L0ServiceContext("SC9L20115");
            Dictionary<string, string> param = new Dictionary<string, string>();
            param.Add("CAMERACODE", cameraCode);
   
            foreach (string tutiId in TutiIdList)
            {
                l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, tutiId, param);
            }
        }

        /// <summary>
        /// ゲートカメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraList">選択中カメラリスト</param>
        /// <returns>ゲートカメラ情報</returns>
        public List<SC9L20115GateCameraData> GetGateCameraList(string kaisyaCd, string tenpoCd, string[] cameraList) 
        {
            List<SC9L20115GateCameraData> list = new List<SC9L20115GateCameraData>();

            // ゲートカメラ情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetGkameraInfoList(kaisyaCd, tenpoCd);
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            foreach (var item in list)
            {
                if (cameraList == null || cameraList.Length == 0)
                {
                    item.IsSelect = true; 
                }
                else if (cameraList.Contains(item.CdGcamera))
                {
                    item.IsSelect = false;
                }
                else
                {
                    item.IsSelect = true; 
                }
            }

            return list;
        }

        /// <summary>
        /// 来店通知チップの検索処理
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>来店通知情報</returns>
        public string SearchRaitenChip(string kaisyaCd, string tenpoCd, string searchType, string searchValue, string[] cameraCdList = null)
        {
            // ゲートカメラ情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.SearchRaitenChip(kaisyaCd, tenpoCd, searchType, searchValue, cameraCdList);
            if (dt.Rows.Count == 0)
            {
                return string.Empty;
            }

            string ret = string.Empty;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (i == 0)
                {
                    ret = ret + dt.Rows[i]["AREA_TYPE"].ToString();
                }
                else
                {
                    ret = ret + "," + dt.Rows[i]["AREA_TYPE"].ToString();
                }
            }

            return ret;
        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// 端末情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kinouCd">機能ID</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>端末情報</returns>
        private SC9L20115Model GetTanmatuInfo(string kaisyaCd, string tenpoCd, string kinouCd, string syainCd)
        {
            SC9L20115Model model = new SC9L20115Model();

            // 端末情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetTanmatuInfo(kaisyaCd, tenpoCd, kinouCd, syainCd);

            if (dt.Rows.Count > 0)
            {
                model.cdTanmatu = dt.Rows[0]["CD_TANMATU"].ToString();
                model.cdZyogai = dt.Rows[0]["CD_ZYOGAI"].ToString();
            }

            return model;
        }

        /// <summary>
        /// 来店通知リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaType">エリアタイプ</param>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>来店目的リスト</returns>
        private List<SC9L20115VisitChipData> GetRaitenInfoList(string kaisyaCd, string tenpoCd, string areaType, string searchType, string searchValue, string[] cameraCdList = null)
        {
            List<SC9L20115VisitChipData> chipList = new List<SC9L20115VisitChipData>();

            // 来店通知情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetRaitenInfoList(kaisyaCd, tenpoCd, areaType, searchType, searchValue, cameraCdList);

            if (dt.Rows.Count >= 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(chipList, dt);
                string carPicturePath = ConfigurationManager.AppSettings["CarPicturePath"];
                foreach (var item in chipList)
                {
                    item.MjVclpicnm = carPicturePath + item.MjVclpicnm;
                }
            }

            // 来店通知情報が取得できた場合
            if (chipList.Any())
            {
                // 顔情報の取得
                var rttList = from p in chipList select p.CdRtt;
                DataTable dtFace = this.DbContext.SC9L20115Repository.GetPeggingFaceInfoList(rttList.ToArray());
                List<SC9L20115VisitChipFaceData> faceList = new List<SC9L20115VisitChipFaceData>();
                CommonUtil.SetDTOListValueFromDataTable(faceList, dtFace);

                // 顔情報が取得できた場合
                if (faceList.Any())
                {
                    string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
                    // 来店通知情報と紐づける
                    foreach (var item in chipList)
                    {
                        item.FaceImgList = new List<SC9L20115VisitChipFaceData>();
                        item.FaceImgList.AddRange(from p in faceList
                                                  where p.CdRtt == item.CdRtt
                                                  select new SC9L20115VisitChipFaceData() { 
                                                        CdRtt = p.CdRtt,
                                                        MjSkaoimg = FacePicPath + p.MjSkaoimg
                                                  });
                    }
                
                }
            }

            return chipList;
        }
        
        /// <summary>
        /// 来店目的リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的リスト</returns>
        private List<TVWL206MDTO> GetRaitenmokutekiList(string kaisyaCd, string tenpoCd)
        {
            List<TVWL206MDTO> list = new List<TVWL206MDTO>();
            // 来店目的情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetRaitenmokutekiList(kaisyaCd, tenpoCd);
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            return list;
        }

        #endregion
    }
}
