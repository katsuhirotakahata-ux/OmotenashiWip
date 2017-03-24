using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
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
        private const string FuncId = "SC9L20115";

        /// <summary>
        /// 各処理毎のPush通知IDを保持
        /// </summary>
        private static class TutiId
        {
            /// <summary>
            /// 来店通知チップの削除処理
            /// </summary>
            public static readonly Dictionary<string, string> RitenChipDelete = new Dictionary<string, string>()
            {
                {"SC9L20115", "2120"},
                {"SC9L30302", "4200"},
                {"AppleWatch", "2120"}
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
                {"SC9L30805","3300"},
                {"AppleWatch","2080"}
            };

            /// <summary>
            /// 来店通知チップの洗車予約取得受付完了処理
            /// </summary>
            public static readonly Dictionary<string, string> RitenChipCarWash = new Dictionary<string, string>()
            {
                {"SC9L20115","2320"}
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
            /// 顔画像紐づけ処理
            /// </summary>
            public static readonly Dictionary<string, string> FacePictureAssignToTaiten = new Dictionary<string, string>()
            {
                {"SC9L20115","2150"}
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

            /// <summary>
            /// 顔画像非通知登録処理
            /// </summary>
            public static readonly Dictionary<string, string> FacePictureNonNotify = new Dictionary<string, string>()
            {
                {"SC9L20115","2270"}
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
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // モデル作成
                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FuncId + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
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

                // カメラ設定画面表示フラグを取得する
                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId);
                SettingMasterModel set = l0SvcCon.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "L02", "0002");

                if (set == null || string.IsNullOrWhiteSpace(set.SettingValue))
                {
                    Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L02,CD_SETTING=0002]", MethodBase.GetCurrentMethod().Name));
                    this.Model.isDispGKSetting = "0";
                }
                else
                {
                    this.Model.isDispGKSetting = set.SettingValue.Trim();
                }

                SettingMasterModel setModoriTime = l0SvcCon.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "L02", "0007");

                if (setModoriTime == null || string.IsNullOrWhiteSpace(setModoriTime.SettingValue))
                {
                    Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L02,CD_SETTING=0007]", MethodBase.GetCurrentMethod().Name));
                    this.Model.ModoriTimeInterval = "5";
                }
                else
                {
                    this.Model.ModoriTimeInterval = setModoriTime.SettingValue.Trim();
                }

                // 顔カメラ設定画面表示フラグを取得する
                SettingMasterModel setFace = l0SvcCon.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "L02", "0004");

                if (setFace == null || string.IsNullOrWhiteSpace(setFace.SettingValue))
                {
                    Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L02,CD_SETTING=0004]", MethodBase.GetCurrentMethod().Name));
                    this.Model.isDispKCSetting = "0";
                }
                else
                {
                    this.Model.isDispKCSetting = setFace.SettingValue.Trim();
                }

                // 設定値マスタ取得APIを使用して「洗車待ち時間取得間隔」を取得する
                SettingMasterModel setDelay = l0SvcCon.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "L02", "0005");

                if (setDelay == null || string.IsNullOrWhiteSpace(setDelay.SettingValue))
                {
                    Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L02,CD_SETTING=0005]", MethodBase.GetCurrentMethod().Name));
                    this.Model.DelayTime = "300";
                }
                else
                {
                    this.Model.DelayTime = setDelay.SettingValue.Trim();
                }
                this.Model.MSG20115009 = Message[Msg.MSG20115009];
                this.Model.MSG20115010 = Message[Msg.MSG20115010];
                this.Model.MSG20115011 = Message[Msg.MSG20115011];
                this.Model.MSG20115012 = Message[Msg.MSG20115012];

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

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
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <returns></returns>
        public ActionResult ReloadNotifyVisitArea(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            ActionResult ret;
            try
            {
                ret =  GetAreaData("00", cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }

        /// <summary>
        /// 削除リストの取得処理
        /// </summary>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <returns></returns>
        public ActionResult GetDeleteChipList(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            ActionResult ret;
            try
            {
                ret = GetAreaData("10", cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }

        /// <summary>
        /// アンドンエリアのリロード処理
        /// </summary>
        /// <returns></returns>
        public ActionResult ReloadAndonArea()
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            try
            {
                this.Model.AndonData = this.Context.SC9L20115Service.GetAndonData(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_AndonArea", this.Model);
        }

        /// <summary>
        /// 顔認識エリアのリロード処理
        /// </summary>
        /// <param name="cameraList">取得除外顔カメラコード</param>
        /// <returns></returns>
        public ActionResult ReloadFaceArea(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            try
            {
                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId);

                SC9L20115FaceAreaData data = new SC9L20115FaceAreaData
                {
                    FaceChipList =
                        l0SvcCon.FaceAuthenticationService.GetUnLinkedFaceInfoList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraList)
                };

                this.Model.FaceAreaData = data;
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_FaceList", this.Model);
        }

        /// <summary>
        /// 顔認識エリアのリロード処理
        /// </summary>
        /// <param name="timeType">取得時間</param>
        /// <param name="cameraList">取得除外顔カメラコード</param>
        /// <returns></returns>
        public ActionResult GroupFaceArea(string timeType, string[] cameraList, string groupCd)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
            try
            {
                this.Model.FaceAreaData = this.Context.SC9L20115Service.GetFaceAreaData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, timeType, null, groupCd);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_FacePopup", this.Model);
        }

        /// <summary>
        /// 顔画像ドラッグ＆ドロップ時の更新処理を実施
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="KokyakuId">顧客ID(使用者)</param>
        /// <param name="CameraCode">顧客ID</param>
        /// <param name="DropChipArea">ドロップした来店チップのエリア</param>
        /// <returns></returns>
        public ActionResult UpdateFaceDrag(decimal KaoTutiId, decimal RaitenTutiId, decimal UseKokyakuId, decimal KokyakuId, string CameraCode, string DropChipArea)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;

            var watch = Stopwatch.StartNew();
            try
            {
                string param =
                    string.Format("(param:KaoTutiId=[{0}], RaitenTutiId=[{1}], UseKokyakuId=[{2}], KokyakuId=[{3}], CameraCode=[{4}], DropChipArea=[{5}])",
                    KaoTutiId, RaitenTutiId, UseKokyakuId, KokyakuId, CameraCode, DropChipArea);

                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 更新処理
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 顔紐づけ処理
                decimal cstId = l0Context.FaceAuthenticationService.LinkFacePicToVisitChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, KaoTutiId
                    , string.Empty, string.Empty, string.Empty, string.Empty);

                if (DropChipArea == "2" || DropChipArea == "1")
                {
                    // AC9L30312_来店者情報登録APIの呼び出し
                    l0Context.VisitorService.CreateVisitor(UserInfo.CdKaisya, UserInfo.CdSyozoTen, new decimal[] { cstId });

                    l0Context.VisitorService.SetMainChipCustomer(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);
                }

                // トランザクション終了[コミット]
                this.Context.Success();

                if (DropChipArea == "2" || DropChipArea == "1")
                {
                    // AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                    l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, false);

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TutiId.FacePictureAssign);
                }
                else
                {
                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TutiId.FacePictureAssignToTaiten);
                }
            }
            catch (ApplicationException appEx)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                // 排他エラー
                if (SC9L20115Service.ResultCode.Success.Equals(appEx.Message))
                {
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                    resultCode = appEx.Message;
                    message = Message[Msg.MSG20115001];
                }
                else
                {
                    Log.Error(appEx.Message);
                    Log.Error(appEx.StackTrace);
                    resultCode = "9999";
                    message = Message[Msg.MSG20115002];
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

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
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
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:KaoTutiId=[{0}])", KaoTutiId);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 更新処理
                resultCode = l0Context.FaceAuthenticationService.FacePicDelete(KaoTutiId);

                if (FaceAuthenticationService.ResultCode.Success.Equals(resultCode))
                {
                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, 0, string.Empty, TutiId.FacePictureDelete);
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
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

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 顔写真非通知設定処理
        /// </summary>
        /// <param name="KaoTutiIdList">非通知対象の顔通知IDリスト</param>
        /// <returns></returns>
        public ActionResult FaceChipNonNotifySetting(decimal[] KaoTutiIdList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:KaoTutiId=[{0}])", KaoTutiIdList == null ? "" : string.Join(",", KaoTutiIdList));
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 更新処理
                bool isSuccess = true;
                foreach (var id in KaoTutiIdList)
                {
                    resultCode = l0Context.FaceAuthenticationService.FacePicNonNotification(id);
                    if (!FaceAuthenticationService.ResultCode.Success.Equals(resultCode))
                    {
                        isSuccess = false;
                        break;
                    }
                }

                if (isSuccess)
                {
                    // 全て成功した場合
                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, 0, string.Empty, TutiId.FacePictureNonNotify);
                    resultCode = FaceAuthenticationService.ResultCode.Success;
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                    resultCode = FaceAuthenticationService.ResultCode.ExclusiveError;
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
                message = Message[Msg.MSG20115008];
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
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
        /// <param name="RaitenMokutekiKbn">来店目的分類</param>
        /// <param name="YoteiFlg">予約有無フラグ</param>
        /// <returns></returns>
        public ActionResult ReceptionCompletion(decimal RaitenTutiId, decimal KokyakuId, decimal SyaryoId, string CameraCode
            , string RaitenMokutekiCd, string RaitenMokutekiName, string MatiAzukariKbn, string ModoriDate, string ModoriTime, string FgRuijiyoyaku, string YoyakuCd
            , string RaitenMokutekiKbn, string YoteiFlg)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],KokyakuId=[{1}],SyaryoId=[{2}],CameraCode=[{3}],RaitenMokutekiCd=[{4}],RaitenMokutekiCd=[{5}],MatiAzukariKbn=[{6}],ModoriDate=[{7}],ModoriTime=[{8}],YoyakuCd=[{9}])"
                    , RaitenTutiId, KokyakuId, SyaryoId, CameraCode, RaitenMokutekiCd, RaitenMokutekiName, MatiAzukariKbn, ModoriDate, ModoriTime, YoyakuCd);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 引渡し希望日時をDateTime型へ変換
                DateTime mDate;
                DateTime mTime;
                DateTime.TryParseExact(ModoriDate, "MM/dd", null, System.Globalization.DateTimeStyles.None, out mDate);
                DateTime.TryParseExact(ModoriTime, "HH:mm", null, System.Globalization.DateTimeStyles.None, out mTime);

                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId, this.Context);

                string ddModori = string.Empty;
                if (mDate != DateTime.MinValue)
                {
                    ddModori = mDate.ToString("yyyyMMdd");
                }

                string tmModori = string.Empty;
                if (mTime != DateTime.MinValue)
                {
                    tmModori = mTime.ToString("HHmm");
                }
                
                // トランザクション開始
                this.Context.Start();

                // 受付完了処理
                resultCode = l0SvcCon.ReceptionService.ReceptionCompletion(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, SyaryoId, KokyakuId
                        , RaitenMokutekiCd, RaitenMokutekiName, MatiAzukariKbn, ddModori, tmModori, UserInfo.CdSyain, FgRuijiyoyaku, YoyakuCd, string.Empty, string.Empty);

                if (ReceptionService.ResultCode.Success.Equals(resultCode))
                {
                    // AC9L10105_予定客ステータス更新APIの呼び出し
                    l0SvcCon.ReservationsCustomer.Visit(SyaryoId, KokyakuId, RaitenTutiId);

                    // 洗車予約の確定処理
                    l0SvcCon.ReceptionService.CarWashReservComplete(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);

                    // 来店通知情報の取得
                    var raitenTuti = l0SvcCon.ReceptionService.GetRaitenTuti(RaitenTutiId);

                    // 来店客リストよりメインとなる顧客の顧客IDを取得する
                    var mainCstId = l0SvcCon.ReceptionService.GetRaitenKyakuMeinKyakuId(RaitenTutiId);
                    var rnt = 0;
                    if (mainCstId == 0)
                    {
                        // 取得できない場合は、名義人の顧客IDを指定
                        mainCstId = KokyakuId;
                    }
                    if (raitenTuti.NoWash == null || raitenTuti.NoWash == 0)
                    {
                        rnt = l0SvcCon.VisitorService.SetInitStatusAcceptComp(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, mainCstId, SyaryoId);
                    }
                    else
                    {
                        rnt = l0SvcCon.VisitorService.SetInitStatusAcceptComp(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, mainCstId, SyaryoId, null, raitenTuti.DdSgyoed, (int)raitenTuti.NoWash);
                    }

                    // 同一顧客車両の来店通知情報を取得
                    var raitenTutiList = l0SvcCon.ReceptionService.GetRaitenTutiInfoToSameCustVcl(KokyakuId, SyaryoId);

                    // 受付完了したチップ以外で、同一顧客車両の来店チップが存在した場合は、削除する
                    List<decimal> delRttId = new List<decimal>();
                    foreach (var item in raitenTutiList.Where(model => model.CdRtt != RaitenTutiId))
                    {
                        // 受付ステータスを更新
                        l0SvcCon.ReceptionService.UpdateUketukeStatus(item.CdRtt, L2Constant.TVWL225TConst.CD_UKEST.ReceptionCompleteOtherChip);

                        // AC9L30323_お客様チップAPIの呼び出し
                        l0SvcCon.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, VisitorChipService.OPERATION.DELETE, item.CdRtt, item.CdCstmr);

                        delRttId.Add(item.CdRtt);
                    }

                    if (rnt == 0)
                    {
                        //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                        l0SvcCon.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, false);
                    }

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知(受付完了)
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TutiId.RitenChipUketukeComplete);

                    // Push通知(受付チップ削除)
                    foreach (var id in delRttId)
                    {
                        this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, id, CameraCode.TrimEnd(), TutiId.RitenChipDelete);
                    }
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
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

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 受付詳細を開く際の排他制御
        /// </summary>
        /// <param name="areaCode">エリアコード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public ActionResult CanOpenDetails(string areaCode, decimal RaitenTutiId, string RaitenMokutekiCd, string RaitenMokutekiName
            , string MatiAzukariKbn, string ModoriDate, string ModoriTime, string FgRuijiyoyaku, string YoyakuCd)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 受付詳細を開く際の排他制御 Not Ajax");
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],RaitenMokutekiCd=[{1}],RaitenMokutekiCd=[{2}],MatiAzukariKbn=[{3}],ModoriDate=[{4}],ModoriTime=[{5}])"
                    , RaitenTutiId, RaitenMokutekiCd, RaitenMokutekiName, MatiAzukariKbn, ModoriDate, ModoriTime);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                if (areaCode == "1")
                {
                    L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId, this.Context);

                    // 引渡し希望日時をDateTime型へ変換
                    DateTime mDate;
                    DateTime mTime;
                    DateTime.TryParseExact(ModoriDate, "MM/dd", null, System.Globalization.DateTimeStyles.None, out mDate);
                    DateTime.TryParseExact(ModoriTime, "HH:mm", null, System.Globalization.DateTimeStyles.None, out mTime);

                    string ddModori = string.Empty;
                    if (mDate != DateTime.MinValue)
                    {
                        ddModori = mDate.ToString("yyyyMMdd");
                    }

                    string tmModori = string.Empty;
                    if (mTime != DateTime.MinValue)
                    {
                        tmModori = mTime.ToString("HHmm");
                    }

                    // トランザクション開始
                    this.Context.Start();

                    // 来店通知情報取得
                    var raitenTuti = l0SvcCon.ReceptionService.GetRaitenTuti(RaitenTutiId);

                    // 受付完了処理
                    resultCode = l0SvcCon.ReceptionService.ReceptionTemporarilyRegister(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId
                            , RaitenMokutekiCd, RaitenMokutekiName, MatiAzukariKbn, ddModori, tmModori, raitenTuti.CdCstmr, raitenTuti.CdVcl);

                    if (ReceptionService.ResultCode.Success.Equals(resultCode))
                    {
                        // トランザクション終了[コミット]
                        //this.Context.Success();
                    }
                    else
                    {
                        // トランザクション終了[ロールバック]
                        this.Context.Abort();

                        // 排他エラー
                        Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                        resultCode = "7000";
                        message = Message[Msg.MSG20115001];
                    }

                    if (FgRuijiyoyaku == L2Constant.TVWL225TConst.FG_RUIJIYOYAKU.Have)
                    {
                        if (string.IsNullOrEmpty(YoyakuCd))
                        {
                            // トランザクション終了[ロールバック]
                            this.Context.Abort();
                            
                            // 入力チェックエラー
                            Log.Info(string.Format("{0} End. Required Error elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                            resultCode = "1001";
                            message = Message[Msg.MSG20115010];
                        }
                        else
                        {
                            l0SvcCon.ReceptionService.KokyakuKakunin(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, FgRuijiyoyaku, YoyakuCd);
                            // トランザクション終了[コミット]
                            this.Context.Success();
                        }
                    }
                    else
                    {
                        // トランザクション終了[コミット]
                        this.Context.Success();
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

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <returns></returns>
        public ActionResult DeleteVisitChip(decimal RaitenTutiId, string CameraCode, decimal KokyakuId)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 来店通知チップ削除処理 Not Ajax");
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}], CameraCode=[{1}], KokyakuId=[{2}])", RaitenTutiId, CameraCode, KokyakuId);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 受付ステータスが更新可能なステータスかどうかチェック
                string[] uketukeStaus = { L2Constant.TVWL225TConst.CD_UKEST.Untreated
                                        , L2Constant.TVWL225TConst.CD_UKEST.Welcome
                                        , L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete };

                // 更新処理
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                if (l0Context.ReceptionService.ReceptionStatusCheck(RaitenTutiId, uketukeStaus))
                {
                    // 更新可能な場合
                    // 削除対象の来店チップに紐づく顔写真の解除処理
                    // この処理は不要になった為戻す。ただし、今後必要になる可能性もあるためコメントアウトにしておく。
                    //l0Context.FaceAuthenticationService.AllUnLinkFacePicFromVisitChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);

                    // 受付情報のクリア処理
                    l0Context.ReceptionService.VisitChipDelOrHttClearReceptionInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);

                    // 無料洗車予約の解除処理
                    l0Context.ReceptionService.CarWashReservationCancel(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);

                    // 来店通知チップ削除処理
                    this.Context.SC9L20115Service.DeleteVisitChip(RaitenTutiId);

                    try
                    {
                        // AC9L30323_お客様チップAPIの呼び出し
                        var rnt = l0Context.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, VisitorChipService.OPERATION.DELETE, RaitenTutiId, KokyakuId);
                        if (rnt == 0)
                        {
                            //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                            l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Info(string.Format("{0} VisitorChipService.SetVisitorChip Error", MethodBase.GetCurrentMethod().Name));
                        Log.Error(e.Message);
                        Log.Error(e.StackTrace);
                    }

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TutiId.RitenChipDelete);
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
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

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <returns></returns>
        public ActionResult DeleteCancelVisitChip(decimal RaitenTutiId, string CameraCode, decimal KokyakuId)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}], CameraCode=[{1}], KokyakuId=[{2}])", RaitenTutiId, CameraCode, KokyakuId);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 受付ステータスが更新可能なステータスかどうかチェック
                if (l0Context.ReceptionService.ReceptionStatusCheck(RaitenTutiId, new string[] { L2Constant.TVWL225TConst.CD_UKEST.Delete }))
                {
                    // 来店通知チップ削除取消処理
                    this.Context.SC9L20115Service.DeleteCancelVisitChip(RaitenTutiId);

                    // 洗車予約情報の復元処理
                    l0Context.ReceptionService.CarWashReservReviveRttChip(RaitenTutiId);

                    // AC9L30323_お客様チップAPIの呼び出し
                    var rnt = l0Context.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, VisitorChipService.OPERATION.RESTORE, RaitenTutiId, KokyakuId);

                    if (rnt == 0)
                    {
                        //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                        l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyRestoreCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);
                    }

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TutiId.RitenChipDeleteCancel);
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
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

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 来店通知チップ非通知解除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="HtSyaryoId">非通知車両ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <returns></returns>
        public ActionResult HitutiCancelVisitChip(decimal RaitenTutiId, decimal HtSyaryoId, string CameraCode, decimal KokyakuId)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}], HtSyaryoId=[{1}], CameraCode=[{2}], KokyakuId=[{3}])", RaitenTutiId, HtSyaryoId, CameraCode, KokyakuId);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 受付ステータスが更新可能なステータスかどうかチェック
                if (l0Context.ReceptionService.ReceptionStatusCheck(RaitenTutiId, new string[] { L2Constant.TVWL225TConst.CD_UKEST.NonNotification }))
                {
                    // 来店通知チップ削除取消処理
                    this.Context.SC9L20115Service.HitutiCancelVisitChip(RaitenTutiId, HtSyaryoId);

                    // 洗車予約情報の復元処理
                    l0Context.ReceptionService.CarWashReservReviveRttChip(RaitenTutiId);

                    // AC9L30323_お客様チップAPIの呼び出し
                    var rnt = l0Context.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, VisitorChipService.OPERATION.RESTORE, RaitenTutiId, KokyakuId);

                    if (rnt == 0)
                    {
                        //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                        l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyRestoreCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);
                    }
                    
                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TutiId.RitenChipHitutiCancel);
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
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

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// ゲートカメラ情報取得
        /// </summary>
        /// <param name="cameraList">カメラコードリスト</param>
        /// <returns></returns>
        public ActionResult GetGateCameraInfo(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "": string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
            
            try
            {
                this.Model.GateCameraList = this.Context.SC9L20115Service.GetGateCameraList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_GateCameraSetting", this.Model);
        }

        /// <summary>
        /// 顔カメラ情報取得
        /// </summary>
        /// <param name="cameraList">カメラコードリスト</param>
        /// <returns></returns>
        public ActionResult GetFaceCameraInfo(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            try
            {
                this.Model.FaceCameraList = this.Context.SC9L20115Service.GetFaceCameraList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_FaceCameraSetting", this.Model);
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
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string ret = string.Empty;
            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}], searchType=[{1}], searchValue=[{2}])"
                , cameraList == null ? "" : string.Join(",", cameraList), searchType, searchValue);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
            try
            {
                ret = this.Context.SC9L20115Service.SearchRaitenChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, searchType, searchValue, cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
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
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string waitTime = "";
            string waitTimeMin = "";
            var watch = Stopwatch.StartNew();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // 洗車待ち時間取得API
                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId, this.Context);
                int carWaitTime = l0SvcCon.VehicleWash.GetWashWaitTime(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                // 差分を分へ
                waitTimeMin = carWaitTime.ToString();
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { WaitTime = waitTime, WaitTimeMin = waitTimeMin });
        }

        /// <summary>
        /// 洗車時の戻り予定時間を取得
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <param name="SyaryoId">車両ID</param>
        /// <returns></returns>
        public ActionResult GetModoriTimeAtCarWash(decimal RaitenTutiId, decimal KokyakuId, decimal SyaryoId, string RaitenMokutekiCd
            , string RaitenMokutekiName, string MatiAzukariKbn)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            string washNo = "";
            string modoriTime = "";
            string modoriDate = "";
            var watch = Stopwatch.StartNew();

            string param = string.Format("(param:RaitenTutiId=[{0}], KokyakuId=[{1}], SyaryoId=[{2}])", RaitenTutiId, KokyakuId, SyaryoId);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
            
            try
            {
                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 洗車予約取得
                WashWaitInfo washInfo = l0SvcCon.ReceptionService.GetCarWashReservation(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);
                washNo = washInfo.WashNo.ToString();
                modoriDate = washInfo.WashEndTime.ToString("MM/dd");
                modoriTime = washInfo.WashEndTime.ToString("HH:mm");

                // 受付情報の仮登録
                resultCode = l0SvcCon.ReceptionService.ReceptionTemporarilyRegister(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId
                        , RaitenMokutekiCd, RaitenMokutekiName, MatiAzukariKbn, washInfo.WashEndTime.ToString("yyyyMMdd"), washInfo.WashEndTime.ToString("HHmm")
                        , KokyakuId, SyaryoId);

                // トランザクション終了[コミット]
                this.Context.Success();

                // 管理ﾓﾆﾀｰへPushする
                // Push通知
                this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, string.Empty, TutiId.RitenChipCarWash);
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                resultCode = "9999";
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message, ModoriDate = modoriDate, ModoriTime = modoriTime, WashNo = washNo });
        }

        /// <summary>
        /// 洗車予約をキャンセルするか判断
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public ActionResult IsDeleteCarWashReserv(decimal cdRtt)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string result = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
                var l0SvcCon = new L0ServiceContext(FuncId, this.Context);
                var targetRtt = l0SvcCon.ReceptionService.GetRaitenTuti(cdRtt);

                if (targetRtt.NoWash == null || targetRtt.NoWash == 0)
                {
                    result = "FALSE";
                }
                else
                {
                    var otherRttList = l0SvcCon.ReceptionService.GetRaitenTutiInfoToSameCustVcl(targetRtt.CdCstmr, targetRtt.CdVcl);
                    // 削除対象の来店通知チップ以外に存在しない場合
                    result = otherRttList.Count(p => p.CdRtt != cdRtt) == 0 ? "TURE" : "FALSE";
                }
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { Result = result});
        }

        #endregion

        #region 非公開メソッド

        /// <summary>
        /// エリア情報を取得
        /// </summary>
        /// <param name="areaCode">エリアコード</param>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <returns></returns>
        private ActionResult GetAreaData(string areaCode, string[] cameraList)
        {
            // 対象エリアのチップデータを取得する
            SC9L20115AreaData areaData = this.Context.SC9L20115Service.GetAreaData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, areaCode, cameraList);

            switch (areaCode)
            {
                case "00":
                    this.Model.VisitAreaData = areaData;
                    return PartialView("_NotifyVisitList", this.Model);

                case "10":
                    this.Model.DeleteAreaData = areaData;
                    return PartialView("_DeleteList", this.Model);
                
                default:
                    return new EmptyResult();
            }
        }

        #endregion
    }
}
