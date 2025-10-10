using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Reflection;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 顔認証関連共通処理クラス
    /// </summary>
    public class FaceAuthenticationService : BaseService<L0ServiceContext, L0DbAccessContext>, IFaceAuthenticationService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public FaceAuthenticationService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 公開定数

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

        /// <summary>
        /// 顔認証使用有無  // 2024/05/15 顔認証設定追加対応 ADD
        /// </summary>
        public static class FaceAuthenticatonKbn
        {
            /// <summary>
            /// 業務ブロックコード
            /// </summary>
            public static readonly string CdGmBlock = "L02";

            /// <summary>
            /// 設定値コード（予約あり車）
            /// </summary>
            public static readonly string CdReservationCarSetting = "0016";

            /// <summary>
            /// 設定値コード（予約あり徒歩）
            /// </summary>
            public static readonly string CdReservationTohoSetting = "0017";

            /// <summary>
            /// 設定値コード（予約なし車）
            /// </summary>
            public static readonly string CdNoReservationCarSetting = "0018";

            /// <summary>
            /// 設定値コード（予約なし徒歩）
            /// </summary>
            public static readonly string CdNoReservationTohoSetting = "0019";

            /// <summary>
            /// 顔認証有
            /// </summary>
            public static readonly string ON = "1";

            /// <summary>
            /// 顔認証無
            /// </summary>
            public static readonly string OFF = "0";
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顔画像情報紐づけ時の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <param name="isDragRtt">来店通知チップドラッグフラグ</param>
        /// <returns></returns>
        public bool KaoHimodukeExclusiveCheck(decimal kaoTutiId, bool isDragRtt = false)
        {
            // 顔画像のステータスチェック(既に削除されているかチェックする)
            if (this.DbContext.FaceAuthenticationRepository.KaoTutiRirekiStatusCheck(kaoTutiId, new string[] { L2Constant.TVWL226TConst.KB_ZYOUTAI.NonNotify, L2Constant.TVWL226TConst.KB_ZYOUTAI.Delete }))
            {
                Log.Info(string.Format("KaoHimodukeExclusiveCheck Pram=kaoTutiId [{0}] Is Delete or NonNotify", kaoTutiId));

                // 既に削除済み
                return false;
            }

            // 顔画像の紐づけチェック
            if (this.DbContext.FaceAuthenticationRepository.KaoInfoAssignCheck(kaoTutiId, isDragRtt))
            {
                Log.Info(string.Format("KaoHimodukeExclusiveCheck Pram=kaoTutiId [{0}] Linked Other VisitChips", kaoTutiId));

                // 既に画像の紐づけ済み
                return false;
            }

            return true;
        }

        /// <summary>
        /// 顔画像の削除処理
        /// </summary>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns>終了コード</returns>
        public string FacePicDelete(decimal cdKaoTuti)
        {
            // 顔画像の排他チェック
            if (!KaoHimodukeExclusiveCheck(cdKaoTuti))
            {
                // 排他エラー
                return ResultCode.ExclusiveError;
            }

            // 顔画像の削除処理
            this.DbContext.FaceAuthenticationRepository.FacePicDelete(cdKaoTuti);

            return ResultCode.Success;
        }

        /// <summary>
        /// 顔画像の非通知処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns>終了コード</returns>
        public string FacePicNonNotification(string kaisyaCd, string tenpoCd, decimal cdKaoTuti)
        {
            // アバターアイコンの場合は処理しない
            if (this.DbContext.FaceAuthenticationRepository.IsAvatarIcon(kaisyaCd, tenpoCd, cdKaoTuti))
            {
                return ResultCode.Success;
            }

            // 顔画像の排他チェック
            if (!KaoHimodukeExclusiveCheck(cdKaoTuti))
            {
                // 排他エラー
                return ResultCode.ExclusiveError;
            }

            // 顔画像の削除処理
            this.DbContext.FaceAuthenticationRepository.FacePicNonNotification(cdKaoTuti);

            return ResultCode.Success;
        }

        /// <summary>
        /// 未紐付け顔画像情報取得リスト
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="excludedCameraList">除外カメラコードリスト</param>
        /// <returns>未紐付け顔画像情報リスト</returns>
        public List<FaceChipData> GetUnLinkedFaceInfoList(string kaisyaCd, string tenpoCd, string[] excludedCameraList)
        {
            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}], excludedCameraList=[{2}])"
                , kaisyaCd, tenpoCd, excludedCameraList == null ? "" : string.Join(",", excludedCameraList));

            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
            // 顔検知画像取得時間を取得する
            SettingMasterModel set = this.ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L02", "0010");

            int time;
            if (set == null || string.IsNullOrWhiteSpace(set.SettingValue))
            {
                Log.Error(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L02, CD_SETTING=0010]", MethodBase.GetCurrentMethod().Name));
                time = 90;
            }
            else
            {
                if (!int.TryParse(set.SettingValue.Trim(), out time))
                {
                    time = 90;
                }
            }
            // 顔写真最大表示枚数を取得する
            SettingMasterModel faceSet = this.ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L02", "0020");

            int faceChips;
            if (faceSet == null || string.IsNullOrWhiteSpace(faceSet.SettingValue))
            {
                Log.Error(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L02, CD_SETTING=0020]", MethodBase.GetCurrentMethod().Name));
                faceChips = 50;
            }
            else
            {
                if (!int.TryParse(faceSet.SettingValue.Trim(), out faceChips))
                {
                    faceChips = 50;
                }
            }
            DataTable dt = this.DbContext.FaceAuthenticationRepository.GetUnLinkedFaceInfoList(kaisyaCd, tenpoCd,
                DateTime.Now.AddMinutes(time * -1), DateTime.Now, excludedCameraList, faceChips);

            List<FaceChipData> faceChipList = new List<FaceChipData>();
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(faceChipList, dt);
            }

            // 顔画像パス構築
            string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
            foreach (var item in faceChipList)
            {
                item.MjSSkaoimg = FacePicPath + item.MjSSkaoimg;
                item.MjSkaoimg = FacePicPath + item.MjSkaoimg;
                item.MjLkaoimg = FacePicPath + item.MjLkaoimg;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return faceChipList;
        }

        /// <summary>
        /// 来店通知の紐付け済顔情報の更新処理
        /// </summary>
        /// <param name="data">来店通知に紐づく顔画像データ</param>
        /// <returns></returns>
        public string UpdateLinkedFaceInfo(VisitNoticeLinkedFaceData data, bool isDragRtt = false)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));

            // 引数チェック
            if (data == null)
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [data]");
            }

            if (data.CdRtt == 0)
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [data.CdRtt]");
            }

            // 来店通知情報を取得
            NotifyVisitModel notifyData = this.ServiceContext.ReceptionService.GetRaitenTuti(data.CdRtt);

            // 変更前の来店客リストを取得
            List<FaceChipData> befRaitenList = GetRaitenKyakuList(data.CdRtt);
            List<decimal> befRaitenKaoIdList = new List<decimal>();
            List<decimal> befRaitenCastIdList = new List<decimal>();
            foreach (var item in befRaitenList)
            {
                befRaitenKaoIdList.Add(item.CdKaotuti);
                befRaitenCastIdList.Add(item.CdCstmr);
            }

            // 来店通知に紐づく来店_客リストを削除する
            this.DbContext.FaceAuthenticationRepository.AllDeleteVisitCustomerList(data.CdRtt);

            // ご本人様が入れ替わったときように保持しておく
            decimal principalCdCstmr = 0;

            // 顔認証使用有無
            bool dtKaoRec = IsFaceAuthenticationEnabled(notifyData);

            foreach (var item in data.FaceChipList)
            {
                bool isAvatar = this.DbContext.FaceAuthenticationRepository.IsAvatarIcon(notifyData.CdKaisya,
                    notifyData.CdTenpo, item.CdKaotuti);

                // 紐付け対象の画像がアバターアイコンかどうか判定し、アバターアイコンでない場合のみ排他チェックを行なう
                if (!isAvatar)
                {
                    // 排他チェック
                    if (!KaoHimodukeExclusiveCheck(item.CdKaotuti, isDragRtt))
                    {
                        Log.Info(string.Format("{0} End. This cdKaotuti {1} is an error in exclusion check. elapsed:{2:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, item.CdKaotuti, watch.Elapsed));
                        // おもてなし-1094 sh.ka 2019/08/22 START
                        //throw new ApplicationException(ResultCode.ExclusiveError);
                        return ResultCode.ExclusiveError;
                        // おもてなし-1094 sh.ka 2019/08/22 END
                    }
                }

                if (L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal.Equals(item.KbZokugara))
                {
                    // ご本人が入れ替えられた場合は、元の顧客IDを保持しておく
                    if (notifyData.CdCstmr != item.CdCstmr)
                    {
                        principalCdCstmr = item.CdCstmr;
                    }

                    // 続柄「ご本人」の場合、名義人の顧客IDにて来店_客リストを作成する
                    this.DbContext.FaceAuthenticationRepository.CreateVisitCustomer(data.CdRtt, item.CdKaotuti, notifyData.CdCstmr, item.KbZokugara);
                }
                else
                {
                    // ご本人が入れ替えられた場合は、保持してある元の顧客IDで作成
                    if (notifyData.CdCstmr == item.CdCstmr)
                    {
                        this.DbContext.FaceAuthenticationRepository.CreateVisitCustomer(data.CdRtt, item.CdKaotuti, principalCdCstmr, item.KbZokugara);
                        if (item.CdKaotoroku != 0 && dtKaoRec)
                        {
                            // 顧客関連顔情報をマージする
                            this.DbContext.FaceAuthenticationRepository.MergeKokyakuKanrenKaoInfo(item.CdKaotuti, notifyData.CdCstmr, item.CdKaotoroku, item.KbZokugara);
                        }
                    }
                    else
                    {
                        // 来店_客リストを作成する
                        this.DbContext.FaceAuthenticationRepository.CreateVisitCustomer(data.CdRtt, item.CdKaotuti, item.CdCstmr, item.KbZokugara);
                    }
                }

                if (!isAvatar)
                {
                    // 2024/04/25 顔認証対応 EDIT START
                    // 顔通知履歴の取得
                    var facedata = this.DbContext.FaceAuthenticationRepository.GetFaceNotificationHistory(item.CdKaotuti);

                    if (facedata.CdKaotoroku != 0 && dtKaoRec)
                    {
                        if (item.KbZokugara == L0Constant.TVWL013TConst.KB_ZOKUGARA.Principal)
                        {
                            // おもてなし顧客基本の顔関連項目を更新する
                            this.DbContext.FaceAuthenticationRepository.UpdateOmotenashiCustomerFaceInfo(notifyData.CdCstmr, facedata.CdKaotoroku, facedata.MjSkaoimg, facedata.MjLkaoimg, facedata.MjSskaoimg);
                        }
                        // 顔通知履歴のStatus修正 状態区分'3'(登録完了)
                        this.DbContext.FaceAuthenticationRepository.UpdateFaceNotificationHistory(item.CdKaotuti, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete);
                        // 顧客関連顔情報をマージする
                        this.DbContext.FaceAuthenticationRepository.MergeKokyakuKanrenKaoInfo(facedata.CdKaotuti, notifyData.CdCstmr, facedata.CdKaotoroku, item.KbZokugara);
                    }
                    else
                    {
                        // 顔通知履歴のStatus修正 状態区分'1'(連携前)
                        this.DbContext.FaceAuthenticationRepository.UpdateFaceNotificationHistory(item.CdKaotuti, L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);
                    }
                    // 2024/04/25 顔認証対応 EDIT END

                    // 顔通知履歴の更新(同一グループIDの顔画像を非表示する)
                    this.DbContext.FaceAuthenticationRepository.DeleteFacePicSameGroupId(item.CdKaotuti, facedata.CdGroup);
                }
            }

            // 変更後の来店客リストを取得
            List<FaceChipData> aftRaitenList = GetRaitenKyakuList(data.CdRtt);
            List<decimal> aftRaitenKaoIdList = new List<decimal>();
            List<decimal> aftRaitenCastIdList = new List<decimal>();
            foreach (var item in aftRaitenList)
            {
                aftRaitenKaoIdList.Add(item.CdKaotuti);
                aftRaitenCastIdList.Add(item.CdCstmr);
            }

            // 紐付け解除された顔情報を絞り込む
            var KaoDelList = befRaitenKaoIdList.Except<decimal>(aftRaitenKaoIdList);

            // 顔通知履歴を更新
            foreach (var id in KaoDelList)
            {
                var groupCd = befRaitenList.FirstOrDefault(p => p.CdKaotuti == id).GroupCd;

                if (aftRaitenList.Any(p => p.GroupCd == groupCd))
                {
                    // 紐付解除された顔画像と同一グループIDの顔画像が紐づいている場合
                    this.DbContext.FaceAuthenticationRepository.UpdateFaceNotificationHistory(id, L2Constant.TVWL226TConst.KB_ZYOUTAI.SameGroupProcessed);
                }
                else
                {
                    // 紐付解除された顔画像と同一グループIDの顔画像が紐づいていない場合
                    this.DbContext.FaceAuthenticationRepository.UpdateFaceNotificationHistory(id, L2Constant.TVWL226TConst.KB_ZYOUTAI.New);
                }

                // 2024/04/25 顔認証対応 ADD START
                if (dtKaoRec)
                {
                    // 紐付け解除された顔画像の顔通知履歴を取得する
                    var delFacedata = this.DbContext.FaceAuthenticationRepository.GetFaceNotificationHistory(id);
                    // 紐付け解除された顔画像の顧客関連顔情報を削除する
                    this.DbContext.FaceAuthenticationRepository.DeleteKokyakuKanrenKaoInfo(notifyData.CdCstmr, delFacedata.CdKaotoroku);
                    if (aftRaitenList.Count == 0)
                    {
                        // おもてなし顧客基本の顔関連項目を更新する
                        this.DbContext.FaceAuthenticationRepository.UpdateOmotenashiCustomerFaceInfo(notifyData.CdCstmr, 0, null, null, null);
                    }
                    else
                    {
                        // 顔通知履歴の取得
                        var facedata = this.DbContext.FaceAuthenticationRepository.GetFaceNotificationHistory(aftRaitenList.First().CdKaotuti);
                        // おもてなし顧客基本の顔関連項目を更新する
                        this.DbContext.FaceAuthenticationRepository.UpdateOmotenashiCustomerFaceInfo(notifyData.CdCstmr, facedata.CdKaotoroku, facedata.MjSkaoimg, facedata.MjLkaoimg, facedata.MjSskaoimg);
                    }
                }
                // 2024/04/25 顔認証対応 ADD END
            }

            //// 受付完了の場合
            //if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(notifyData.CdUkest))
            //{
            // 新規で紐付けられた顔情報を絞り込む
            var cstNewList = aftRaitenCastIdList.Except<decimal>(befRaitenCastIdList);
            var cstDelList = befRaitenCastIdList.Except<decimal>(aftRaitenCastIdList);
            if (cstNewList.Any())
            {
                //「AC9L30312_来店者情報登録」APIの「CreateVisitor」関数を実行
                this.ServiceContext.VisitorService.CreateVisitor(notifyData.CdKaisya, notifyData.CdTenpo, cstNewList.ToArray());
            }
            if (cstDelList.Any())
            {
                //「AC9L30312_来店者情報登録」APIの「DelVisitor」関数を実行
                this.ServiceContext.VisitorService.DelVisitor(notifyData.CdKaisya, notifyData.CdTenpo, data.CdRtt, cstDelList.ToArray());
            }

            this.ServiceContext.VisitorService.SetMainChipCustomer(notifyData.CdKaisya, notifyData.CdTenpo, data.CdRtt);
            //}

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知に紐づく顔画像情報を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知に紐づく顔画像情報</returns>
        public List<FaceChipData> GetLinkedFaceInfoList(decimal cdRtt)
        {
            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cdRtt=[{0}])", cdRtt);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            // 引数チェック
            if (cdRtt == 0)
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdRtt]");
            }

            DataTable dt = this.DbContext.FaceAuthenticationRepository.GetLinkedFaceInfoList(cdRtt);

            List<FaceChipData> faceChipList = new List<FaceChipData>();
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(faceChipList, dt);
            }

            // 顔画像パス構築
            var facePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
            foreach (var item in faceChipList)
            {
                item.MjSSkaoimg = facePicPath + item.MjSSkaoimg;
                item.MjSkaoimg = facePicPath + item.MjSkaoimg;
                item.MjLkaoimg = facePicPath + item.MjLkaoimg;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return faceChipList;
        }

        /// <summary>
        /// アバター用の固定アイコンを取得します
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<FaceChipData> GetAvatarIconList(string kaisyaCd, string tenpoCd)
        {
            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}])", kaisyaCd, tenpoCd);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            // 引数チェック
            if (string.IsNullOrWhiteSpace(kaisyaCd))
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [kaisyaCd]");
            }

            if (string.IsNullOrWhiteSpace(tenpoCd))
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [tenpoCd]");
            }

            DataTable dt = this.DbContext.FaceAuthenticationRepository.GetAvatarIconList(kaisyaCd, tenpoCd);

            List<FaceChipData> faceChipList = new List<FaceChipData>();
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(faceChipList, dt);
            }

            // 顔画像パス構築
            var facePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
            foreach (var item in faceChipList)
            {
                item.MjSSkaoimg = facePicPath + item.MjSSkaoimg;
                item.MjSkaoimg = facePicPath + item.MjSkaoimg;
                item.MjLkaoimg = facePicPath + item.MjLkaoimg;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return faceChipList;
        }

        /// <summary>
        /// 来店通知のダミーの顔紐付け情報を作成
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public string CreateLinkedDummyFaceInfo(decimal cdRtt)
        {
            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cdRtt=[{0}])", cdRtt);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            // 引数チェック
            if (cdRtt == 0)
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdRtt]");
            }

            var visitCustlist = GetLinkedFaceInfoList(cdRtt);
            if (!visitCustlist.Any())
            {
                // 受付完了時に来店客リストが一件も存在しない場合は、ご本人として１件追加する
                var faceListData = new VisitNoticeLinkedFaceData
                {
                    CdRtt = cdRtt,
                    FaceChipList = new List<FaceChipData>()
                };

                var faceChip = new FaceChipData
                {
                    CdKaotuti = 0,
                    CdCstmr = 0,
                    KbZokugara = L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal
                };
                faceListData.FaceChipList.Add(faceChip);
                UpdateLinkedFaceInfo(faceListData, false);
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }

        /// <summary>
        /// 顔グループ、最新5件顔画像を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGroup">グループID</param>
        /// <returns>顔グループ</returns>
        public List<FaceChipData> GetGroupFaceInfoList(string cdKaisya, string cdTenpo, string cdGroup)
        {
            // 顔グループ、最新5件顔画像を取得
            var faceChipList = new List<FaceChipData>();

            DataTable dt =
                this.DbContext.FaceAuthenticationRepository.GetFaceInfoListByGroupId(cdKaisya, cdTenpo, cdGroup);

            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(faceChipList, dt);

                // 顔画像パス構築
                string facePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
                foreach (var item in faceChipList)
                {
                    item.MjSSkaoimg = facePicPath + item.MjSSkaoimg;
                    item.MjSkaoimg = facePicPath + item.MjSkaoimg;
                    item.MjLkaoimg = facePicPath + item.MjLkaoimg;
                }
            }
            return faceChipList;
        }

        /// <summary>
        /// 顔画像の優先表示設定処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGroup">顔グループID</param>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns>処理結果</returns>
        public string UpdateFacePicPriorityConfirm(string cdKaisya, string cdTenpo, decimal cdGroup, decimal cdKaoTuti)
        {
            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cdKaisya=[{0}], cdTenpo=[{1}], cdGroup=[{2}], cdKaoTuti=[{3}])", cdKaisya, cdTenpo, cdGroup, cdKaoTuti);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            // 引数チェック
            if (string.IsNullOrWhiteSpace(cdKaisya))
            {
                Log.Error(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdKaisya]");
            }
            if (string.IsNullOrWhiteSpace(cdTenpo))
            {
                Log.Error(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdTenpo]");
            }
            if (cdGroup == 0)
            {
                Log.Error(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdGroup]");
            }
            if (cdKaoTuti == 0)
            {
                Log.Error(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdKaoTuti]");
            }

            // 現在の優先表示設定をクリア
            DbContext.FaceAuthenticationRepository.ClearPrioritySetting(cdKaisya, cdTenpo, cdGroup);

            // 指定された顔通知IDのデータを優先表示設定
            DbContext.FaceAuthenticationRepository.SetPrioritySetting(cdKaoTuti, L2Constant.TVWL226TConst.FG_YUUSEN.Prioritize);

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 共通引数入力チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        private void CommonParamCheak(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId)
        {
            Log.Info("共通引数チェック 開始");

            // 引数チェック
            // 会社コード
            if (string.IsNullOrWhiteSpace(kaisyaCd))
            {
                Log.Info("共通引数チェック 終了 [kaisyaCd] 異常");
                throw new ArgumentException("Invalid value of argument [kaisyaCd]");
            }

            // 引数チェック
            // 店舗コード
            if (string.IsNullOrWhiteSpace(tenpoCd))
            {
                Log.Info("共通引数チェック 終了 [tenpoCd] 異常");
                throw new ArgumentException("Invalid value of argument [tenpoCd]");
            }

            // 引数チェック
            // 来店通知ID
            if (raitenTutiId == 0)
            {
                Log.Info("共通引数チェック 終了 [raitenTutiId] 異常");
                throw new ArgumentException("Invalid value of argument [raitenTutiId]");
            }

            // 引数チェック
            // 顔通知ID
            if (kaoTutiId == 0)
            {
                Log.Info("共通引数チェック 終了 [kaoTutiId] 異常");
                throw new ArgumentException("Invalid value of argument [kaoTutiId]");
            }

            Log.Info("共通引数チェック 終了");
        }

        /// <summary>
        /// 来店客リストを取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        private List<FaceChipData> GetRaitenKyakuList(decimal rttCd)
        {
            List<FaceChipData> faceChipList = new List<FaceChipData>();

            // 来店客リストを取得
            DataTable dt = this.DbContext.FaceAuthenticationRepository.GetLinkedFaceInfoList(rttCd);

            if (dt == null || dt.Rows.Count == 0)
            {
                return faceChipList;
            }

            CommonUtil.SetDTOListValueFromDataTable(faceChipList, dt);

            return faceChipList;
        }

        private bool IsFaceAuthenticationEnabled(NotifyVisitModel notifyData)
        {
            L0ServiceContext l0ServiceContext = new L0ServiceContext(ProgramId, this.ServiceContext);

            var isYotei = notifyData.FgYotei ?? "1";    
            var isToho = notifyData.FgToho ?? "1";

            string settingKey;
            if (isYotei == FaceAuthenticatonKbn.ON && isToho == FaceAuthenticatonKbn.OFF)
            {
                // 予約あり車
                settingKey = FaceAuthenticatonKbn.CdReservationCarSetting;
            }
            else if (isYotei == FaceAuthenticatonKbn.ON && isToho == FaceAuthenticatonKbn.ON)
            {
                // 予約あり徒歩
                settingKey = FaceAuthenticatonKbn.CdReservationTohoSetting;
            }
            else if (isYotei == FaceAuthenticatonKbn.OFF && isToho == FaceAuthenticatonKbn.OFF)
            {
                // 予約なし車
                settingKey = FaceAuthenticatonKbn.CdNoReservationCarSetting;
            }
            else
            {
                // 予約なし徒歩
                settingKey = FaceAuthenticatonKbn.CdNoReservationTohoSetting;
            }
            
            var setting = l0ServiceContext.SettingMaster.GetSettingMaster(
                notifyData.CdKaisya, notifyData.CdTenpo, 
                FaceAuthenticatonKbn.CdGmBlock, settingKey);

            return setting?.SettingValue == FaceAuthenticatonKbn.ON;
        }

        #endregion
    }
}
