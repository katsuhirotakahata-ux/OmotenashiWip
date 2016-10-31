using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class SC9L20115Controller : BaseController<SC9L20115Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20115Controller()
            : base(new SC9L20115Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20115";

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店表示(管理モニター)画面 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                Log.Info(" 初期表示処理 開始");

                // モデル作成
                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                // 顔認証エリアの表示条件リストの初期値を指定
                DateTime nowDate = DateTime.Now;

                // 午前・午後判断
                if (nowDate.Hour >= 0 && nowDate.Hour < 13)
                {
                    this.Model.FaceAreaInitDispType = "01";
                }
                else
                {
                    this.Model.FaceAreaInitDispType = "02";
                }

                Log.Info(" 初期表示処理 終了");

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 来店通知情報エリアのリロード処理
        /// </summary>
        /// <param name="areaCode">エリアコード</param>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <param name="searchType">検索タイプ</param>
        /// <param name="searchValue">検索値</param>
        /// <returns></returns>
        public ActionResult ReloadNotifyVisitArea(string areaCode, string[] cameraList, string searchType, string searchValue)
        {
            try
            {
                return GetAreaData(areaCode, cameraList, searchType, searchValue);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// アンドンエリアのリロード処理
        /// </summary>
        /// <returns></returns>
        public ActionResult ReloadAndonArea() 
        {
            try
            {
                Log.Info(" アンドンエリア（部分更新）取得 開始");
                this.Model.AndonData = this.Context.SC9L20115Service.GetAndonData(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
                Log.Info(" アンドンエリア（部分更新）取得 終了");
                return PartialView("_AndonArea", this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 顔認識エリアのリロード処理
        /// </summary>
        /// <param name="timeType">取得時間</param>
        /// <returns></returns>
        public ActionResult ReloadFaceArea(string timeType)
        {
            try
            {
                Log.Info(" 顔認識エリア（部分更新）取得 開始");
                this.Model.FaceAreaData = this.Context.SC9L20115Service.GetFaceAreaData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, timeType);
                Log.Info(" 顔認識エリア（部分更新）取得 終了");
                return PartialView("_FaceList", this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 顔画像ドラッグ＆ドロップ時の更新処理を実施
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="KokyakuId">顧客ID(使用者)</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <returns></returns>
        public ActionResult UpdateFaceDrag(decimal KaoTutiId, decimal RaitenTutiId, decimal UseKokyakuId, decimal KokyakuId, string CameraCode)
        {
            string ret = "0";

            try
            {
                string param = 
                    string.Format("(param:KaoTutiId=[{0}], RaitenTutiId=[{1}], UseKokyakuId=[{2}], KokyakuId=[{3}], CameraCode=[{4}])",
                    KaoTutiId, RaitenTutiId, UseKokyakuId, KokyakuId, CameraCode);

                Log.Info(" 顔画像ドラッグ＆ドロップ時の更新処理 開始" + param);
                
                // 更新処理
                this.Context.SC9L20115Service.UpdateVisitChipFaceInfo(KaoTutiId, RaitenTutiId, UseKokyakuId, KokyakuId);

                // Push通知
                this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, CameraCode.TrimEnd(), new string[] { "2150" });

                Log.Info(" 顔画像ドラッグ＆ドロップ時の更新処理 終了");
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                ret = "顔写真の紐づけ処理に失敗しました。再度操作して下さい。";
            }

            return Content(ret);
        }

        /// <summary>
        /// 顔写真削除処理
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns></returns>
        public ActionResult FaceChipDelete(decimal KaoTutiId)
        {
            string ret = "0";
            try
            {
                string param = string.Format("(param:KaoTutiId=[{0}]", KaoTutiId);
                Log.Info(" 顔写真削除処理 開始" + param);

                // 更新処理
                this.Context.SC9L20115Service.DeleteFaceChip(KaoTutiId);

                Log.Info(" 顔写真削除処理 終了");
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                ret = "削除処理に失敗しました。再度操作して下さい。";
            }
            return Content(ret);
        }

        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="RaihoId">来訪リストID</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <param name="SyaryoId">車両ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <param name="RaitenMokutekiCd">来店目的コード</param>
        /// <param name="MatiAzukariKbn">待ち預り区分</param>
        /// <param name="ModoriDate">引渡し希望日</param>
        /// <param name="ModoriTime">引渡し希望時間</param>
        /// <returns></returns>
        public ActionResult ReceptionCompletion(decimal RaitenTutiId, decimal RaihoId, decimal KokyakuId, decimal SyaryoId, string CameraCode
            , string RaitenMokutekiCd, string MatiAzukariKbn, string ModoriDate, string ModoriTime)
        {
            string ret = "0";
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],raihoId=[{1}],KokyakuId=[{2}],SyaryoId=[{3}],CameraCode=[{4}],RaitenMokutekiCd=[{5}],MatiAzukariKbn=[{6}],ModoriDate=[{7}],ModoriTime=[{8}]"
                    , RaitenTutiId, RaihoId, KokyakuId, SyaryoId, CameraCode, RaitenMokutekiCd, MatiAzukariKbn, ModoriDate, ModoriTime);
                Log.Info(" 受付完了処理 開始" + param);

                // 引渡し希望日時をDateTime型へ返還
                DateTime mDate;
                DateTime mTime;
                DateTime.TryParseExact(ModoriDate, "MM/dd", null, System.Globalization.DateTimeStyles.None, out mDate);
                DateTime.TryParseExact(ModoriTime, "HH:mm", null, System.Globalization.DateTimeStyles.None, out mTime);
                DateTime modoriDate = new DateTime(mDate.Year, mDate.Month, mDate.Day, mTime.Hour, mTime.Minute, 0);

                // 受付完了処理
                this.Context.ReceptionService.ReceptionCompletion(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, RaihoId, SyaryoId, KokyakuId, RaitenMokutekiCd, MatiAzukariKbn, modoriDate, UserInfo.CdSyain);

                // Push通知
                this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, CameraCode.TrimEnd(), new string[] { "2140" });

                Log.Info(" 受付完了処理終了");
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                ret = "受付完了処理に失敗しました。再度操作して下さい。";
            }
            return Content(ret);
        }

        /// <summary>
        /// 来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <returns></returns>
        public ActionResult DeleteVisitChip(decimal RaitenTutiId, string CameraCode)
        {
            string ret = "0";
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],CameraCode=[{1}]", RaitenTutiId, CameraCode);
                Log.Info(" 来店通知チップ削除処理 開始" + param);

                // 来店通知チップ削除処理
                this.Context.SC9L20115Service.DeleteVisitChip(RaitenTutiId);

                // Push通知
                this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, CameraCode.TrimEnd(), new string[] { "2120" });

                Log.Info(" 来店通知チップ削除処理");
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                ret = "来店通知チップ削除処理に失敗しました。再度操作して下さい。";
            }
            return Content(ret);
        }

        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <returns></returns>
        public ActionResult DeleteCancelVisitChip(decimal RaitenTutiId, string CameraCode)
        {
            string ret = "0";
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],CameraCode=[{1}]", RaitenTutiId, CameraCode);
                Log.Info(" 来店通知チップ削除取消処理 開始" + param);

                // 来店通知チップ削除取消処理
                this.Context.SC9L20115Service.DeleteCancelVisitChip(RaitenTutiId);

                // Push通知
                this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, CameraCode.TrimEnd(), new string[] { "2130" });

                Log.Info(" 来店通知チップ削除取消処理");
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                ret = "来店通知チップ削除取消処理に失敗しました。再度操作して下さい。";
            }
            return Content(ret);
        }

        /// <summary>
        /// ゲートカメラ情報取得
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <returns></returns>
        public ActionResult GetGateCameraInfo(string[] cameraList)
        {
            try
            {
                Log.Info(" ゲートカメラ情報取得処理 開始");

                this.Model.GateCameraList = this.Context.SC9L20115Service.GetGateCameraList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraList);

                Log.Info(" ゲートカメラ情報取得処理");
                return PartialView("_GateCameraSetting", this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 来店通知チップの検索処理
        /// </summary>
        /// <param name="areaCode">エリアコード</param>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <param name="searchType">検索タイプ</param>
        /// <param name="searchValue">検索値</param>
        /// <returns></returns>
        public ActionResult SearchRaitenChip(string[] cameraList, string searchType, string searchValue)
        {
            string ret = string.Empty;
            try
            {
                Log.Info(" 来店通知チップの検索処理 開始");

                ret = this.Context.SC9L20115Service.SearchRaitenChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, searchType, searchValue, cameraList);

                Log.Info(" 来店通知チップの検索処理 終了");
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
            return Content(ret);
        }
        #endregion

        #region 非公開メソッド

        /// <summary>
        /// エリア情報を取得
        /// </summary>
        /// <param name="areaCode">エリアコード</param>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <param name="searchType">検索タイプ</param>
        /// <param name="searchValue">検索値</param>
        /// <returns></returns>
        private ActionResult GetAreaData(string areaCode, string[] cameraList, string searchType, string searchValue)
        {
            // 対象エリアのチップデータを取得する
            SC9L20115AreaData areaData = this.Context.SC9L20115Service.GetAreaData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, areaCode, searchType, searchValue, cameraList);

            switch (areaCode)
            {
                case "1":
                    Log.Info(" 来店エリア（部分更新）取得 開始");
                    this.Model.VisitAreaData = areaData;
                    Log.Info(" 来店エリア（部分更新）取得 終了");
                    return PartialView("_NotifyVisitList", this.Model);

                case "2":
                    Log.Info(" 店内エリア（部分更新）取得 開始");
                    this.Model.ComingStoreAreaData = areaData;
                    Log.Info(" 店内エリア（部分更新）取得 終了");
                    return PartialView("_ComingStoreList", this.Model);

                case "3":
                    Log.Info(" 退店エリア（部分更新）取得 開始");
                    this.Model.ClosedAreaData = areaData;
                    Log.Info(" 退店エリア（部分更新）取得 終了");
                    return PartialView("_ClosedList", this.Model);

                case "4":
                    Log.Info(" 削除/非通知エリア（部分更新）取得 開始");
                    this.Model.DeleteAreaData = areaData;
                    Log.Info(" 削除/非通知エリア（部分更新）取得 終了");
                    return PartialView("_DeleteList", this.Model);
                
                default:
                    return new EmptyResult();
            }
        }

        #endregion
    }
}
