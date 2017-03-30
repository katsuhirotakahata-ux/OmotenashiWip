using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Configuration;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L00242_顧客車両情報検索サービス
    /// </summary>
    public class SC9L00242Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L00242Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L00242Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="kaoTutiIdList">顔通知IDリスト</param>
        /// <returns></returns>
        public List<FaceChipData> GetKaotutiIdData(string cdKaisya, string cdTenpo, decimal cdRtt, decimal[] kaoTutiIdList)
        {
            // 顔通知IDに紐付くデータを取得
            List<FaceChipData> faceChipList = new List<FaceChipData>();

            DataTable dt = this.DbContext.SC9L00242.GetKaoTutiIdData(cdKaisya, cdTenpo, kaoTutiIdList);

            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(faceChipList, dt);

                // 顔画像パス構築
                string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
                foreach (var item in faceChipList)
                {
                    item.MjSSkaoimg = FacePicPath + item.MjSSkaoimg;
                    item.MjSkaoimg = FacePicPath + item.MjSkaoimg;
                    item.MjLkaoimg = FacePicPath + item.MjLkaoimg;
                }
            }

            return faceChipList;
        }

        /// <summary>
        /// 顔グループ、最新5件顔画像を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="GroupId">グループID</param>
        /// <returns>顔グループ</returns>
        public List<FaceChipData> GetGroupFaceInfoList(string cdKaisya, string cdTenpo, string GroupId)
        {
            // 顔グループ、最新5件顔画像を取得
            List<FaceChipData> faceChipList = new List<FaceChipData>();

            DataTable dt = this.DbContext.SC9L00242.GetFaceInfoListByGroupId(cdKaisya, cdTenpo, GroupId);

            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(faceChipList, dt);
                // 顔画像パス構築
                string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
                foreach (var item in faceChipList)
                {
                    item.MjSSkaoimg = FacePicPath + item.MjSSkaoimg;
                    item.MjSkaoimg = FacePicPath + item.MjSkaoimg;
                    item.MjLkaoimg = FacePicPath + item.MjLkaoimg;
                }
            }
            return faceChipList;
        }

        /// <summary>
        /// 顔グループ存在チェック
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="GroupId">グループID</param>
        /// <returns>顔グループTrue:存在、False:存在しない</returns>
        public bool HasGroupFace(string cdKaisya, string cdTenpo, string GroupId)
        {
            DataTable dt = this.DbContext.SC9L00242.GetFaceInfoListByGroupId(cdKaisya, cdTenpo, GroupId);

            if (dt.Rows.Count > 1)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 店内行先エリアコードを取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param
        /// <returns>店内行先エリアコード</returns>
        public string GetTareaCd(decimal cdRtt)
        {
            string tareaCd = "";
            DataTable dt = this.DbContext.SC9L00242.GetTareaCd(cdRtt);

            if (dt.Rows.Count > 0)
            {
                tareaCd = dt.Rows[0]["CD_TAREA"].ToString();
            }

            return tareaCd;
        }

        /// <summary>
        /// 店内行先エリアコードと行先フロアコードを更新
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdRtt">店内行先エリアコード</param>
        /// <param name="cdRtt">行先フロアコード</param>
        /// <returns></returns>
        public void UpdateTAreaCdAndTFloorCd(decimal cdRtt, string tAreaCd, string tFloorCd)
        {
            this.DbContext.SC9L00242.UpdateTAreaCdAndTFloorCd(cdRtt, tAreaCd, tFloorCd);
        }


        #endregion

        #region 非公開関数


        #endregion
    }
}
