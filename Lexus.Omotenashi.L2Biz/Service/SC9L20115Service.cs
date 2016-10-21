using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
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
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kinouCd">機能ID</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        public SC9L20115Model GetInitData(string kaisyaCd, string tenpoCd, string kinouCd, string syainCd)
        {
            SC9L20115Model model = new SC9L20115Model();
            // 端末情報を取得
            model = GetTanmatuInfo(kaisyaCd, tenpoCd, kinouCd, syainCd);
            // 来店通知リストを取得
            model.VisitAreaData.dispAreaType = "1";
            model.VisitAreaData.chipList = GetRaitenInfoList(kaisyaCd, tenpoCd, model.cdZyogai);

            // 来店目的リストを取得
            model.raitenmokutekiList = GetRaitenmokutekiList(kaisyaCd, tenpoCd);

            return model;
        }

        /// <summary>
        /// 来店通知チップ表示エリア情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaType">エリアタイプ</param>
        /// <param name="cameraCd">取得対象ゲートカメラコード</param>
        /// <returns>エリア情報</returns>
        public SC9L20115AreaData GetAreaData(string kaisyaCd, string tenpoCd, string areaType, string[] cameraCd = null) 
        {
            // TODO：詳細は後から
            SC9L20115AreaData ret = new SC9L20115AreaData();

            ret.dispAreaType = areaType;
            ret.chipList = GetRaitenInfoList(kaisyaCd, tenpoCd, string.Empty);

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
            // TODO:値設定は仮
            SC9L20115AndonAreaData andonData = new SC9L20115AndonAreaData() { 
                VisitCount = 0,
                CarWashCount = 0,
                ServiceCount = 0,
                NewCarCount = 0,
                OtherCount = 0
            };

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
            SC9L20115FaceAreaData data = new SC9L20115FaceAreaData();
            data.FaceChipList = new List<SC9L20115FaceChipData>();

            string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];

            data.FaceChipList.Add(new SC9L20115FaceChipData() { 
                CdKaotuti = 1,
                CdKaotoroku = 1,
                MjSkaoimg = FacePicPath + "Face001.png",
                KnSimei = "",
                KnSSimei = "",
                KbZyoutai = "",
                KbZokugara = ""
            });

            data.FaceChipList.Add(new SC9L20115FaceChipData()
            {
                CdKaotuti = 2,
                CdKaotoroku = 2,
                MjSkaoimg = FacePicPath + "Face002.png",
                KnSimei = "",
                KnSSimei = "",
                KbZyoutai = "",
                KbZokugara = ""
            });

            data.FaceChipList.Add(new SC9L20115FaceChipData()
            {
                CdKaotuti = 3,
                CdKaotoroku = 3,
                MjSkaoimg = FacePicPath + "Face003.png",
                KnSimei = "ﾄﾖﾀ ﾀﾛｳ",
                KnSSimei = "ﾄﾖﾀ ﾀﾛｳ",
                KbZyoutai = "4",
                KbZokugara = "0"
            });

            data.FaceChipList.Add(new SC9L20115FaceChipData()
            {
                CdKaotuti = 4,
                CdKaotoroku = 4,
                MjSkaoimg = FacePicPath + "Face004.png",
                KnSimei = "",
                KnSSimei = "ﾄﾖﾀ ﾀﾛｳ",
                KbZyoutai = "4",
                KbZokugara = "1"
            });

            data.FaceChipList.Add(new SC9L20115FaceChipData()
            {
                CdKaotuti = 5,
                CdKaotoroku = 5,
                MjSkaoimg = FacePicPath + "Face005.png",
                KnSimei = "",
                KnSSimei = "ﾄﾖﾀ ﾀﾛｳ",
                KbZyoutai = "4",
                KbZokugara = "2"
            });

            data.FaceChipList.Add(new SC9L20115FaceChipData()
            {
                CdKaotuti = 5,
                CdKaotoroku = 5,
                MjSkaoimg = FacePicPath + "Face006.png",
                KnSimei = "",
                KnSSimei = "ﾄﾖﾀ ﾀﾛｳ",
                KbZyoutai = "4",
                KbZokugara = "3"
            });

            data.FaceChipList.Add(new SC9L20115FaceChipData()
            {
                CdKaotuti = 5,
                CdKaotoroku = 5,
                MjSkaoimg = FacePicPath + "Face007.png",
                KnSimei = "",
                KnSSimei = "ﾄﾖﾀ ﾀﾛｳ",
                KbZyoutai = "4",
                KbZokugara = "3"
            });
            return data;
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
        /// <param name="cdZyogai">通知除外設定</param>
        /// <returns>来店目的リスト</returns>
        private List<RaitenTsuchiInfoDTO> GetRaitenInfoList(string kaisyaCd, string tenpoCd, string cdZyogai)
        {
            string newZyogaiCd = "";
            if (!string.IsNullOrEmpty(cdZyogai))
            {
                string[] zyogai = cdZyogai.Split('|');
                foreach(var item in zyogai){
                    if(!string.IsNullOrEmpty(item))
                    {
                        if (!string.IsNullOrEmpty(newZyogaiCd))
                        {
                            newZyogaiCd = newZyogaiCd + ",'" + item + "'";
                        }
                        else {
                            newZyogaiCd = "'" + item + "'";
                        }
                    }
                }
            }
            List<RaitenTsuchiInfoDTO> list = new List<RaitenTsuchiInfoDTO>();

            // 来店通知情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetRaitenInfoList(kaisyaCd, tenpoCd, newZyogaiCd);

            if (dt.Rows.Count >= 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                string carPicturePath = ConfigurationManager.AppSettings["CarPicturePath"];
                foreach (var item in list)
                {
                    item.MjVclpicnm = carPicturePath + item.MjVclpicnm;
                }
            }

            return list;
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
