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
            }

            string[] GroupIdList = new string[faceChipList.Count];
            var groupIdCount = 0;
            foreach (var item in faceChipList)
            {
                GroupIdList[groupIdCount] = item.GroupCd;
                groupIdCount++;
            }

            // グループIDに紐付くデータを取得
            List<FaceChipData> faceChipList2 = new List<FaceChipData>();

            if (groupIdCount > 0)
            {
                DataTable dt2 = this.DbContext.SC9L00242.GetSameGroupIdData(GroupIdList);

                if (dt2.Rows.Count > 0)
                {
                    CommonUtil.SetDTOListValueFromDataTable(faceChipList2, dt2);
                }

                // 顔画像パス構築
                string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
                foreach (var item in faceChipList2)
                {
                    item.MjSSkaoimg = FacePicPath + item.MjSSkaoimg;
                    item.MjSkaoimg = FacePicPath + item.MjSkaoimg;
                    item.MjLkaoimg = FacePicPath + item.MjLkaoimg;
                }
            }

            return faceChipList2;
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
            }
            return faceChipList;
        }

        #endregion

        #region 非公開関数


        #endregion
    }
}
