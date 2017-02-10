using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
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

        #region 来店通知エリアタイプ

        /// <summary>
        /// 来店
        /// </summary>
        public static readonly string AreaTypeVisit = "1";

        /// <summary>
        /// 店内
        /// </summary>
        public static readonly string AreaTypeStore = "2";

        /// <summary>
        /// 退店
        /// </summary>
        public static readonly string AreaTypeClose = "3";

        /// <summary>
        /// 削除/非通知
        /// </summary>
        public static readonly string AreaTypeDelete = "4";
        
        #endregion

        #region 終了コード

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            public static readonly string Success = "0";

            /// <summary>
            /// 排他エラー
            /// </summary>
            public static readonly string ExclusiveError = "7000";

        }

        #endregion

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
            ret.kaisyaCode = kaisyaCd;
            ret.tenpoCode = tenpoCd;
            ret.VisitChipList = GetRaitenInfoList(kaisyaCd, tenpoCd, areaType, searchType, searchValue, cameraCd);
            ret.RaitenMokutekiList = GetRaitenmokutekiList(kaisyaCd, tenpoCd);

            //設定値マスタ取得APIを使用して「ナンバー読取り失敗時文字列」を取得する
            L0ServiceContext ServiceContext = new L0ServiceContext(this.ProgramId);
            var setting = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L02", "0006");
            var str = "?";
            if (setting != null)
            {
                str = setting.SettingValue;
            }
            ret.ReadingFailureStr = str;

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
        /// <param name="cameraList">取得除外顔カメラコード</param>
        /// <returns></returns>
        public SC9L20115FaceAreaData GetFaceAreaData(string kaisyaCd, string tenpoCd, string timeType, string[] cameraList, string groupCd = null)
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

            DataTable dt = this.DbContext.SC9L20115Repository.GetNotPeggingFaceInfoList(kaisyaCd, tenpoCd, stDate, edDate, cameraList);

            List<SC9L20115FaceChipData> list = new List<SC9L20115FaceChipData>();
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                if (groupCd != null)
                {
                    list = list.Where(t => t.GroupCd == groupCd).Take(5).ToList();
                }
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
        /// 顔画像情報の削除処理
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>更新結果</returns>
        public string DeleteFaceChip(decimal KaoTutiId)
        {
            // 顔画像の排他チェック
            if (!KaoHimodukeExclusiveCheck(KaoTutiId))
            {
                // 排他エラー
                return ResultCode.ExclusiveError;
            }

            // 更新処理
            this.DbContext.SC9L20115Repository.DeleteFaceChip(KaoTutiId);

            return ResultCode.Success;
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
            L0ServiceContext l0SvcCon = new L0ServiceContext(this.ProgramId, this.ServiceContext);

            string uketukeStatus = l0SvcCon.ReceptionService.GetUndoUketukeStatus(RaitenTutiId);

            // 更新処理
            return this.DbContext.SC9L20115Repository.DeleteCancelVisitChip(RaitenTutiId, uketukeStatus);
        }

        /// <summary>
        /// Push通知処理を実施します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="cameraCode">更新した来店チップのカメラコード</param>
        /// <param name="TutiIdList">通知IDリスト</param>
        public void ExecutPush(string kaisyaCd, string tenpoCd, decimal raitenTutiId, string cameraCode, Dictionary<string, string> TutiIdList, decimal vclCd = 0)
        {
            // 通知IDの指定無しの場合
            if (!TutiIdList.Any())
            {
                return;
            }

            L0ServiceContext l0SvcCnt = new L0ServiceContext(this.ProgramId);

            Task pushTask = Task.Run(() =>
            {
                foreach (var item in TutiIdList)
                {
                    switch (item.Key)
                    {
                        case "SC9L20115":
                            // SC9L20115 来店表示(管理モニター)への通知処理
                            SendPushToSC9L20115(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, cameraCode, raitenTutiId);
                            break;
                        case "SC9L30302":
                            // SC9L30302 お客様行先管理への通知処理
                            SendPushToSC9L30302(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, raitenTutiId, vclCd);
                            break;
                        case "SC9L30805":
                            // AppleWatch(洗車リスト)への通知処理
                            SendPushToAppleWatch(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, raitenTutiId);
                            break;
                        case "AppleWatch":
                            // AppleWatchへの通知処理
                            SendPushToAppleWatch(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, raitenTutiId);
                            break;
                        default:
                            // 上記以外へ通知処理
                            SendPushCommon(l0SvcCnt, kaisyaCd, tenpoCd, item.Value, null);
                            break;
                    }
                }
            });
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
        /// 顔カメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraList">選択中カメラリスト</param>
        /// <returns>ゲートカメラ情報</returns>
        public List<SC9L20115GateCameraData> GetFaceCameraList(string kaisyaCd, string tenpoCd, string[] cameraList)
        {
            List<SC9L20115GateCameraData> list = new List<SC9L20115GateCameraData>();

            // ゲートカメラ情報を取得
            DataTable dt = this.DbContext.SC9L20115Repository.GetFaceCameraInfoList(kaisyaCd, tenpoCd);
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

        /// <summary>
        /// 来店通知チップ非通知取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="HtSyaryoId">非通知車両ID</param>
        /// <returns>更新結果</returns>
        public int HitutiCancelVisitChip(decimal RaitenTutiId, decimal HtSyaryoId)
        {
            L0ServiceContext l0SvcCon = new L0ServiceContext(this.ProgramId, this.ServiceContext);
            string uketukeStatus = l0SvcCon.ReceptionService.GetUndoUketukeStatus(RaitenTutiId);

            // 更新処理
            return this.DbContext.SC9L20115Repository.HitutiCancelVisitChip(RaitenTutiId, HtSyaryoId, uketukeStatus);
        }
        
        /// <summary>
        /// 顔画像チップの非通知設定処理
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>更新結果</returns>
        public string FaceChipNonNotifySetting(decimal KaoTutiId)
        {
            // 顔画像の排他チェック
            if (!KaoHimodukeExclusiveCheck(KaoTutiId))
            {
                // 排他エラー
                return ResultCode.ExclusiveError;
            }

            // 更新処理
            this.DbContext.SC9L20115Repository.FaceChipNonNotifySetting(KaoTutiId);

            return ResultCode.Success;
        }
        
        #endregion

        #region 非公開関数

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

                    //※ 類似予約有無フラグ＝１：類似予約有の場合のみ実施	
                    //    類似予約リストを取得する TODO:仮実装、APIソース待ち
                    if (item.FgRuijiyoyaku == L2Constant.TVWL225TConst.FG_RUIJIYOYAKU.Have)
                    {
                        // 登録NO業態コード(半角カナ変換)
                        string NoGyotaiCdReg = Microsoft.VisualBasic.Strings.StrConv(item.CdNogyotai,
                                    Microsoft.VisualBasic.VbStrConv.Katakana |
                                    Microsoft.VisualBasic.VbStrConv.Narrow,
                                    0x411);
                        // 登録NO整理番号(左0埋め)
                        string NoSeiriNoReg = item.NoNoseiri.PadLeft(4, '0');
                        L0ServiceContext l0ServiceContext = new L0ServiceContext(ProgramId);
                        var resListPc = l0ServiceContext.Reservation.GetReservationList(
                                    kaisyaCd,
                                    tenpoCd,
                                    DateTime.Now.Date.ToString("yyyyMMdd"),
                                    item.KjRikusim,
                                    item.KbNosyasyu,
                                    NoGyotaiCdReg,
                                    NoSeiriNoReg);
                        item.ReservationList = resListPc;
                    }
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

        /// <summary>
        /// 顔画像情報の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns></returns>
        private bool KaoHimodukeExclusiveCheck(decimal KaoTutiId)
        {
            // 顔画像のステータスチェック(既に削除されているかチェックする)
            if (this.DbContext.SC9L20115Repository.KaoTutiRirekiStatusCheck(KaoTutiId, new string[] { L2Constant.TVWL226TConst.KB_ZYOUTAI.NonNotify, L2Constant.TVWL226TConst.KB_ZYOUTAI.Delete }))
            {
                // 既に削除済み
                return false;
            }

            // 顔画像の紐づけチェック
            if (this.DbContext.SC9L20115Repository.KaoInfoAssignCheck(KaoTutiId))
            {
                // 既に画像の紐づけ済み
                return false;
            }

            return true;
        }

        #region 通知関連
        /// <summary>
        /// 共通通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        private void SendPushCommon(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, Dictionary<string, string> param)
        {
            string logParam = string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}], tutiId=[{2}]", kaisyaCd, tenpoCd, tutiId);
            Log.Info("SendPush " + logParam);

            // Push通知
            svcCon.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// SC9L20115 来店表示(管理モニター)への通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="cameraCode">ゲートカメラコード</param>
        private void SendPushToSC9L20115(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, string cameraCode, decimal raitenTutiId)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // ゲートカメラコード
            param.Add("CAMERACODE", cameraCode);

            // 来店通知ID
            param.Add("TUTI", raitenTutiId.ToString());

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// SC9L30302 お客様行先管理への通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        private void SendPushToSC9L30302(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, decimal raitenTutiId, decimal vclCd)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // 会社コード
            param.Add("kaisyaCd", kaisyaCd);

            // 店舗コード
            param.Add("tenpoCd", tenpoCd);

            // 来店通知ID
            param.Add("rttCd", raitenTutiId.ToString());

            // 車両ID
            param.Add("vclCd", vclCd.ToString());

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }

        /// <summary>
        /// AppleWatchへの通知処理
        /// </summary>
        /// <param name="svcCon">L0ServiceContext</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        private void SendPushToAppleWatch(L0ServiceContext svcCon, string kaisyaCd, string tenpoCd, string tutiId, decimal raitenTutiId)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // 来店通知ID
            param.Add("TUTI", raitenTutiId.ToString());

            // Push通知
            SendPushCommon(svcCon, kaisyaCd, tenpoCd, tutiId, param);
        }
        #endregion

        #endregion
    }
}
