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

        #endregion

        #region 公開関数

        /// <summary>
        /// 顔画像の来店チップへの紐づけ処理
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns>来店チップへ紐づけた顧客ID</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する。</exception>
        public decimal LinkFacePicToVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId
            , string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn)
        {
            // ログパラメータ作成
            string param =
                string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}], raitenTutiId=[{2}], kaoTutiId=[{3}], okyakuSeiKana=[{4}], okyakuMeiKana=[{5}], okyakuMeiKanji=[{6}], zokugaraKbn=[{7}])",
                kaisyaCd, tenpoCd, raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn);

            Log.Info(" 顔画像の来店チップへの紐づけ処理 開始" + param);

            // 引数チェック
            CommonParamCheak(kaisyaCd, tenpoCd, raitenTutiId, kaoTutiId);

            // 顔画像の排他チェック
            if (!KaoHimodukeExclusiveCheck(kaoTutiId))
            {
                Log.Info(" 顔画像の来店チップへの紐づけ処理 終了 [排他エラー]");

                // 排他エラー
                throw new ApplicationException(ResultCode.ExclusiveError);
            }

            // 顔紐づけ処理
            decimal ret = this.DbContext.FaceAuthenticationRepository.LinkFacePicToVisitChip(kaisyaCd, tenpoCd, raitenTutiId
                          , kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn);

            Log.Info(string.Format(" 顔画像の来店チップへの紐づけ処理 終了 [{0}]", ret));
            return ret;
        }

        /// <summary>
        /// 来店チップに紐づく顔画像情報の更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns>来店チップへ紐づけた顧客ID</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する。</exception>
        public decimal UpdateFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId
            , string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn, bool isNew)
        {
            // ログパラメータ作成
            string param =
                string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}], raitenTutiId=[{2}], kaoTutiId=[{3}], okyakuSeiKana=[{4}], okyakuMeiKana=[{5}], okyakuMeiKanji=[{6}], zokugaraKbn=[{7}])",
                kaisyaCd, tenpoCd, raitenTutiId, kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn);

            Log.Info(" 来店チップに紐づく顔画像情報の更新処理 開始" + param);

            // 引数チェック
            CommonParamCheak(kaisyaCd, tenpoCd, raitenTutiId, kaoTutiId);

            // 顔画像の排他チェック
            if (isNew)
            {
                if (!KaoHimodukeExclusiveCheck(kaoTutiId))
                {
                    Log.Info(" 来店チップに紐づく顔画像情報の更新処理 終了 [排他エラー]");
                    // 排他エラー
                    throw new ApplicationException(ResultCode.ExclusiveError);
                }
            }
            else
            {
                if (!KaoHimodukeUpdateExclusiveCheck(raitenTutiId, kaoTutiId))
                {
                    Log.Info(" 来店チップに紐づく顔画像情報の更新処理 終了 [排他エラー]");

                    // 排他エラー
                    throw new ApplicationException(ResultCode.ExclusiveError);
                }
            }

            // 顔情報更新処理
            decimal ret = this.DbContext.FaceAuthenticationRepository.UpdateFacePicFromVisitChip(kaisyaCd, tenpoCd, raitenTutiId
                , kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn);

            Log.Info(string.Format(" 来店チップに紐づく顔画像情報の更新処理 終了 [{0}]", ret));

            return ret;
        }

        /// <summary>
        /// 来店チップに紐づく顔画像の紐づけ解除処理
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する。</exception>
        public string UnLinkFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId)
        {
            // ログパラメータ作成
            string param =
                string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}], raitenTutiId=[{2}], kaoTutiId=[{3}])",
                kaisyaCd, tenpoCd, raitenTutiId, kaoTutiId);

            Log.Info(" 来店チップに紐づく顔画像の紐づけ解除処理 開始" + param);

            // 引数チェック
            CommonParamCheak(kaisyaCd, tenpoCd, raitenTutiId, kaoTutiId);

            // 顔画像の排他チェック
            if (!KaoHimodukeCancelExclusiveCheck(raitenTutiId, kaoTutiId))
            {
                Log.Info(" 来店チップに紐づく顔画像の紐づけ解除処理 終了 [排他エラー]");

                // 排他エラー
                throw new ApplicationException(ResultCode.ExclusiveError);
            }
            
            // 顔情報紐づけ解除処理
            this.DbContext.FaceAuthenticationRepository.UnLinkFacePicFromVisitChip(kaisyaCd, tenpoCd, raitenTutiId, kaoTutiId);

            Log.Info(" 来店チップに紐づく顔画像の紐づけ解除処理 終了");
            return ResultCode.Success;
        }

        /// <summary>
        /// 来店チップに紐づく全ての顔画像の紐づけ解除処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>処理結果</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する。</exception>
        public string AllUnLinkFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId)
        {
            // ログパラメータ作成
            string param =
                string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}], raitenTutiId=[{2}])",
                kaisyaCd, tenpoCd, raitenTutiId);

            Log.Info(" 来店チップに紐づく顔画像の紐づけ解除処理 開始" + param);

            // 来店客リストを取得
            DataTable dt = this.DbContext.FaceAuthenticationRepository.GetRaitenKyakuList(raitenTutiId);

            if (dt == null || dt.Rows.Count == 0)
            {
                return ResultCode.Success;
            }

            List<TVWL227TDTO> dto = new List<TVWL227TDTO>();
            CommonUtil.SetDTOListValueFromDataTable(dto, dt);

            foreach (TVWL227TDTO item in dto)
            {
                // 顔情報紐づけ解除処理
                this.DbContext.FaceAuthenticationRepository.UnLinkFacePicFromVisitChip(kaisyaCd, tenpoCd, raitenTutiId, item.CdKaotuti);
            }

            Log.Info(" 来店チップに紐づく顔画像の紐づけ解除処理 終了");
            return ResultCode.Success;
        }

        /// <summary>
        /// 顔画像情報紐づけ時の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns></returns>
        public bool KaoHimodukeExclusiveCheck(decimal kaoTutiId)
        {
            // 顔画像のステータスチェック(既に削除されているかチェックする)
            if (this.DbContext.FaceAuthenticationRepository.KaoTutiRirekiStatusCheck(kaoTutiId, new string[] { L2Constant.TVWL226TConst.KB_ZYOUTAI.NonNotify, L2Constant.TVWL226TConst.KB_ZYOUTAI.Delete }))
            {
                Log.Info(string.Format("KaoHimodukeExclusiveCheck Pram=kaoTutiId [{0}] Is Delete or NonNotify", kaoTutiId));

                // 既に削除済み
                return false;
            }

            // 顔画像の紐づけチェック
            if (this.DbContext.FaceAuthenticationRepository.KaoInfoAssignCheck(kaoTutiId))
            {
                Log.Info(string.Format("KaoHimodukeExclusiveCheck Pram=kaoTutiId [{0}] Linked Other VisitChips", kaoTutiId));

                // 既に画像の紐づけ済み
                return false;
            }

            return true;
        }

        /// <summary>
        /// 顔画像情報紐づけ情報更新時の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>排他エラーの場合False</returns>
        public bool KaoHimodukeUpdateExclusiveCheck(decimal raitenTutiId, decimal kaoTutiId)
        {
            // 来店客リストの存在チェック
            if (this.DbContext.FaceAuthenticationRepository.ExistRaitenKyakuList(raitenTutiId, kaoTutiId))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 顔画像情報紐づけ解除時の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>排他エラーの場合False</returns>
        public bool KaoHimodukeCancelExclusiveCheck(decimal raitenTutiId, decimal kaoTutiId)
        {
            // 来店客リストの存在チェック
            if (this.DbContext.FaceAuthenticationRepository.ExistRaitenKyakuList(raitenTutiId, kaoTutiId))
            {
                return true;
            }

            return false;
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
                time = 60;
            }
            else
            {
                if (!int.TryParse(set.SettingValue.Trim(), out time))
                {
                    time = 60;
                }
            }

            DataTable dt = this.DbContext.FaceAuthenticationRepository.GetUnLinkedFaceInfoList(kaisyaCd, tenpoCd,
                DateTime.Now.AddMinutes(time * -1), DateTime.Now, excludedCameraList);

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
        public string UpdateLinkedFaceInfo(VisitNoticeLinkedFaceData data)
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

            foreach (var item in data.FaceChipList)
            {
                bool isAvatar = this.DbContext.FaceAuthenticationRepository.IsAvatarIcon(notifyData.CdKaisya,
                    notifyData.CdTenpo, item.CdKaotuti);

                // 紐付け対象の画像がアバターアイコンかどうか判定し、アバターアイコンでない場合のみ排他チェックを行なう
                if (!isAvatar)
                {
                    // 排他チェック
                    if (!KaoHimodukeExclusiveCheck(item.CdKaotuti))
                    {
                        Log.Info(string.Format("{0} End. This cdKaotuti {1} is an error in exclusion check. elapsed:{2:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, item.CdKaotuti, watch.Elapsed));
                        throw new ApplicationException(ResultCode.ExclusiveError);
                    }
                }

                // 来店_客リストを作成する
                this.DbContext.FaceAuthenticationRepository.CreateVisitCustomer(data.CdRtt, item.CdKaotuti, item.CdCstmr, item.KbZokugara);

                if (!isAvatar)
                {
                    // 顔通知履歴のStatus修正
                    this.DbContext.FaceAuthenticationRepository.UpdateFaceNotificationHistory(item.CdKaotuti, L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);

                    var facedata = this.DbContext.FaceAuthenticationRepository.GetFaceNotificationHistory(item.CdKaotuti);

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
                UpdateLinkedFaceInfo(faceListData);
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
        #endregion
    }
}
