using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service;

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

        /// <summary>
        /// 各処理毎のPush通知IDを保持
        /// </summary>
        private static class TitiId
        {
            /// <summary>
            /// 来店通知チップの削除処理
            /// </summary>
            public static readonly Dictionary<string, string> RitenChipDelete = new Dictionary<string, string>()
            {
                {"SC9L20115", "2120"},
                {"SC9L30302", "4200"}
            };

            /// <summary>
            /// 来店通知チップの削除取消処理
            /// </summary>
            public static readonly Dictionary<string, string> RitenChipDeleteCancel = new Dictionary<string, string>()
            {
                {"SC9L20115", "2130"},
                {"SC9L30302", "4200"}
            };

            /// <summary>
            /// 来店通知チップの受付完了処理
            /// </summary>
            public static readonly Dictionary<string, string> RitenChipUketukeComplete = new Dictionary<string, string>()
            {
                {"SC9L20115","2140"},
                {"SC9L30302","2030"},
                {"AppleWatch","2080"}
            };

            /// <summary>
            /// 顔画像紐づけ処理
            /// </summary>
            public static readonly Dictionary<string, string> FacePictureAssign = new Dictionary<string, string>()
            {
                {"SC9L20115","2150"},
                {"SC9L30302","4140"}
            };

            /// <summary>
            /// 顔画像削除処理
            /// </summary>
            public static readonly Dictionary<string, string> FacePictureDelete = new Dictionary<string, string>()
            {
                {"SC9L20115","2160"}
            };

            /// <summary>
            /// 来店通知チップの非通知取消処理
            /// </summary>
            public static readonly Dictionary<string, string> RitenChipHitutiCancel = new Dictionary<string, string>()
            {
                {"SC9L20115","2170"},
                {"SC9L30302","4220"}
            };
        }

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
                if (nowDate.Hour >= 0 && nowDate.Hour < 12)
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
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 来店通知情報エリア（部分更新）取得 Not Ajax");
                return new EmptyResult();
            }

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
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" アンドンエリア（部分更新）取得 Not Ajax");
                return new EmptyResult();
            }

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
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 顔認識エリア（部分更新）取得 Not Ajax");
                return new EmptyResult();
            }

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
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 顔写真の紐づけ処理 Not Ajax");
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;


            try
            {
                string param =
                    string.Format("(param:KaoTutiId=[{0}], RaitenTutiId=[{1}], UseKokyakuId=[{2}], KokyakuId=[{3}], CameraCode=[{4}])",
                    KaoTutiId, RaitenTutiId, UseKokyakuId, KokyakuId, CameraCode);

                Log.Info(" 顔写真の紐づけ処理 開始" + param);

                // 更新処理
                L0ServiceContext l0Context = new L0ServiceContext("SC9L20115", this.Context);

                // トランザクション開始
                this.Context.Start();

                // 受付完了処理
                l0Context.FaceAuthenticationService.LinkFacePicToVisitChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, KaoTutiId
                    , string.Empty, string.Empty, string.Empty, string.Empty);

                // AC9L30312_来店者情報登録APIの呼び出し
                // TODO：浅野 提供後実装


                // トランザクション終了[コミット]
                this.Context.Success();

                // Push通知
                this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TitiId.FacePictureAssign);
            }
            catch (ApplicationException appEx)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                // 排他エラー
                if (SC9L20115Service.ResultCode.Success.Equals(appEx.Message))
                {
                    Log.Info(" 顔画像ドラッグ＆ドロップ時の更新処理 排他エラー ");
                    resultCode = appEx.Message;
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                resultCode = "9999";
                message = Message[Msg.MSG20115002];
            }

            Log.Info(" 顔写真の紐づけ処理 終了");
            return Json(new { ResultCode = resultCode,  Message = message });
        }

        /// <summary>
        /// 顔写真削除処理
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns></returns>
        public ActionResult FaceChipDelete(decimal KaoTutiId)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 顔写真削除処理 Not Ajax");
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            try
            {
                string param = string.Format("(param:KaoTutiId=[{0}]", KaoTutiId);
                Log.Info(" 顔写真削除処理 開始" + param);

                // トランザクション開始
                this.Context.Start();

                // 更新処理
                resultCode = this.Context.SC9L20115Service.DeleteFaceChip(KaoTutiId);

                // トランザクション終了[コミット]
                this.Context.Success();

                if (SC9L20115Service.ResultCode.Success.Equals(resultCode))
                {
                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, 0, string.Empty, TitiId.FacePictureDelete);
                }
                else
                {
                    // 排他エラー
                    Log.Info(" 顔写真削除処理 排他エラー ");
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115003];
            }

            Log.Info(" 顔写真削除処理 終了");
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <param name="SyaryoId">車両ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <param name="RaitenMokutekiCd">来店目的コード</param>
        /// <param name="RaitenMokutekiName">来店目的コード</param>
        /// <param name="MatiAzukariKbn">待ち預り区分</param>
        /// <param name="ModoriDate">引渡し希望日</param>
        /// <param name="ModoriTime">引渡し希望時間</param>
        /// <returns></returns>
        public ActionResult ReceptionCompletion(decimal RaitenTutiId, decimal KokyakuId, decimal SyaryoId, string CameraCode
            , string RaitenMokutekiCd, string RaitenMokutekiName, string MatiAzukariKbn, string ModoriDate, string ModoriTime)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 受付完了処理 Not Ajax");
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],KokyakuId=[{1}],SyaryoId=[{2}],CameraCode=[{3}],RaitenMokutekiCd=[{4}],RaitenMokutekiCd=[{5}],MatiAzukariKbn=[{6}],ModoriDate=[{7}],ModoriTime=[{8}]"
                    , RaitenTutiId, KokyakuId, SyaryoId, CameraCode, RaitenMokutekiCd, RaitenMokutekiName, MatiAzukariKbn, ModoriDate, ModoriTime);
                Log.Info(" 受付完了処理 開始" + param);

                // 引渡し希望日時をDateTime型へ変換
                DateTime mDate;
                DateTime mTime;
                DateTime.TryParseExact(ModoriDate, "MM/dd", null, System.Globalization.DateTimeStyles.None, out mDate);
                DateTime.TryParseExact(ModoriTime, "HH:mm", null, System.Globalization.DateTimeStyles.None, out mTime);

                // トランザクション開始
                this.Context.Start();

                // 受付完了処理
                resultCode = this.Context.ReceptionService.ReceptionCompletion(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, SyaryoId, KokyakuId
                        , RaitenMokutekiCd, RaitenMokutekiName, MatiAzukariKbn, mDate.ToString("yyyyMMdd"), mTime.ToString("HHmm"), UserInfo.CdSyain);

                if (ReceptionService.ResultCode.Success.Equals(resultCode))
                {
                    // AC9L30312_来店者情報登録APIの呼び出し
                    // TODO：浅野 提供後実装

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TitiId.RitenChipUketukeComplete);
                }
                else
                {
                    // 排他エラー
                    Log.Info(" 受付完了処理 排他エラー ");
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115004];
            }

            Log.Info(" 受付完了処理終了");
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 受付詳細を開く際の排他制御
        /// </summary>
        /// <param name="areaCode">エリアコード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public ActionResult CanOpenDetails(string areaCode, decimal RaitenTutiId)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 受付詳細を開く際の排他制御 Not Ajax");
                return new EmptyResult();
            }


            string resultCode = "0";
            string message = string.Empty;
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}]", RaitenTutiId);
                Log.Info(" 受付詳細を開く際の排他制御処理 開始" + param);

                if (areaCode == "1")
                {
                    // 受付ステータスが更新可能なステータスかどうかチェック
                    string[] uketukeStaus = { L2Constant.TVWL225TConst.CD_UKEST.Untreated
                                        , L2Constant.TVWL225TConst.CD_UKEST.Welcome
                                        , L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete };

                    if (this.Context.ReceptionService.ReceptionStatusCheck(RaitenTutiId, uketukeStaus))
                    {
                        // 更新可能な場合
                        resultCode = "0";
                    }
                    else
                    {
                        // 排他エラー
                        Log.Info(" 受付詳細を開く際の排他制御処理 排他エラー ");
                        resultCode = "7000";
                        message = Message[Msg.MSG20115001];
                    }
                }
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = "受付詳細を開く際の排他制御処理失敗しました。再度操作して下さい。";
            }

            Log.Info(" 受付詳細を開く際の排他制御処理終了");
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <returns></returns>
        public ActionResult DeleteVisitChip(decimal RaitenTutiId, string CameraCode)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 来店通知チップ削除処理 Not Ajax");
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],CameraCode=[{1}]", RaitenTutiId, CameraCode);
                Log.Info(" 来店通知チップ削除処理 開始" + param);

                // 受付ステータスが更新可能なステータスかどうかチェック
                string[] uketukeStaus = { L2Constant.TVWL225TConst.CD_UKEST.Untreated
                                        , L2Constant.TVWL225TConst.CD_UKEST.Welcome
                                        , L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete };
                // トランザクション開始
                this.Context.Start();

                if (this.Context.ReceptionService.ReceptionStatusCheck(RaitenTutiId, uketukeStaus))
                {
                    // 更新可能な場合
                    // 来店通知チップ削除処理
                    this.Context.SC9L20115Service.DeleteVisitChip(RaitenTutiId);

                    // AC9L30323_お客様チップAPIの呼び出し
                    // TODO：浅野 提供後実装

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TitiId.RitenChipDelete);
                }
                else
                {
                    // 排他エラー
                    Log.Info(" 受付完了処理 排他エラー ");
                    resultCode = "7000";
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115005];
            }

            Log.Info(" 来店通知チップ削除処理");
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <returns></returns>
        public ActionResult DeleteCancelVisitChip(decimal RaitenTutiId, string CameraCode)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 来店通知チップ非通知解除処理 Not Ajax");
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],CameraCode=[{1}]", RaitenTutiId, CameraCode);
                Log.Info(" 来店通知チップ削除取消処理 開始" + param);

                // トランザクション開始
                this.Context.Start();

                // 受付ステータスが更新可能なステータスかどうかチェック
                if (this.Context.ReceptionService.ReceptionStatusCheck(RaitenTutiId, new string[] { L2Constant.TVWL225TConst.CD_UKEST.Delete }))
                {
                    // 来店通知チップ削除取消処理
                    this.Context.SC9L20115Service.DeleteCancelVisitChip(RaitenTutiId);

                    // AC9L30323_お客様チップAPIの呼び出し
                    // TODO：浅野 提供後実装

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TitiId.RitenChipDeleteCancel);
                }
                else
                {
                    // 排他エラー
                    Log.Info(" 受付完了処理 排他エラー ");
                    resultCode = "7000";
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115006];
            }

            Log.Info(" 来店通知チップ削除取消処理 完了");
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 来店通知チップ非通知解除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <returns></returns>
        public ActionResult HitutiCancelVisitChip(decimal RaitenTutiId, decimal HtSyaryoId, string CameraCode)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 来店通知チップ非通知解除処理 Not Ajax");
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],HtSyaryoId=[{1}],CameraCode=[{2}]", RaitenTutiId, HtSyaryoId, CameraCode);
                Log.Info(" 来店通知チップ非通知解除処理 開始" + param);

                // トランザクション開始
                this.Context.Start();

                // 受付ステータスが更新可能なステータスかどうかチェック
                if (this.Context.ReceptionService.ReceptionStatusCheck(RaitenTutiId, new string[] { L2Constant.TVWL225TConst.CD_UKEST.NonNotification }))
                {
                    // 来店通知チップ削除取消処理
                    this.Context.SC9L20115Service.HitutiCancelVisitChip(RaitenTutiId, HtSyaryoId);

                    // AC9L30323_お客様チップAPIの呼び出し
                    // TODO：浅野 提供後実装

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TitiId.RitenChipHitutiCancel);
                }
                else
                {
                    // 排他エラー
                    Log.Info(" 来店通知チップ非通知解除処理 排他エラー ");
                    resultCode = "7000";
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115007];
            }

            Log.Info(" 来店通知チップ非通知解除処理");
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// ゲートカメラ情報取得
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <returns></returns>
        public ActionResult GetGateCameraInfo(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" ゲートカメラ情報取得処理 Not Ajax");
                return new EmptyResult();
            }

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
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 来店通知チップの検索処理 Not Ajax");
                return new EmptyResult();
            }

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

        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <returns></returns>
        public ActionResult GetCarWashWaitTime()
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 洗車待ち時間取得処理 Not Ajax");
                return new EmptyResult();
            }

            string waitTime = "";
            try
            {
                Log.Info(" 洗車待ち時間取得処理 開始");

                // TODO:浅野 仮実装
                waitTime = DateTime.Now.Minute.ToString();
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(" 洗車待ち時間取得処理 終了");
            return Content(waitTime);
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
