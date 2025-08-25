using System;
using System.Configuration;
using System.Diagnostics;
using System.Reflection;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Constant;
using System.Linq;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using System.Collections.Generic;
using static Lexus.Omotenashi.L0Biz.Models.SC9L09915Model;

namespace Lexus.Omotenashi.L0Web.Controllers
{

    /// <summary>
    /// iPhone用_通知設定画面
    /// </summary>
    public class SC9L09915Controller : BaseController<SC9L09915Model>
    {
        #region コンストラクタ
        private const string FUNC_ID = "SC9L09915";

        /// <summary>
        /// 正常終了
        /// </summary>
        private const int SUCCESS = 0;

        /// <summary>
        /// システムエラー
        /// </summary>
        private const int SYSTEMERROR = 9999;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09915Controller()
            : base(new SC9L09915Model())
        {

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理 各セクションごとに取得
        /// ①工程情報取得　表示項目選択
        /// ②初期表示情報、初期表示画面設定
        /// ③エリア情報一覧取得　店内管理表示項目選択
        /// ④作業通知別ウォッチ表示選択状態取得　通知リスト通知項目選択
        /// ⑤ゲートカメラ情報取得　通知受信カメラ選択
        /// ⑥詳細並び順情報取　詳細並び順選択
        /// </summary>
        /// <returns>アクション結果</returns>
        public ActionResult Index()
        {
            // ログ
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Info($"{methodName} WebService Begin.");

            // サービス初期化
            var l0ServiceContext = new L0ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);
            var SC9L09915Service = new SC9L09915Service(l0ServiceContext);

            // メッセージマスタからメッセージを取得
            this.Model.LogOutMessage = Message[Msg.MSG09916001];
            this.Model.ResetMessage = Message[Msg.MSG09915001];
            this.Model.ResetCameraMessage = Message[Msg.MSG09915002];

            try
            {
                Log.Info("★★★★★★★★★" + "蓋フラグ情報取得前会社コード" + UserInfo.CdKaisya);
                Log.Info("★★★★★★★★★" + "蓋フラグ情報取得前社員コード" + UserInfo.CdSyain);
                Log.Info("★★★★★★★★★" + "蓋フラグ情報取得前所属店コード" + UserInfo.CdSyozoTen);
                //蓋フラグ情報
                Model.KbFuta = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.KbFuta.CdSetting, "0");

                //ユーザー情報
                Model.KjSyainMei = UserInfo.KjSyainMei;

                //①工程情報取得　表示項目選択
                var getProcessListDto = SC9L09915Service.GetProcessList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain);
                Model.Process = getProcessListDto.Select(dto => new SC9L09915Model.SC9L09915ModelProcess(dto)).ToList();

                //②初期表示情報、初期表示画面設定
                var getInitialDisplayListDto = SC9L09915Service.GetInitialDisplayList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain);
                Model.InitialDisplay = getInitialDisplayListDto.Select(dto => new SC9L09915Model.SC9L09915ModelInitialDisplay(dto)).ToList();

                //③エリア情報一覧取得　店内管理表示項目選択
                var getTAreaInfoDto = SC9L09915Service.GetTAreaInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain);
                Model.TAreaInfo = getTAreaInfoDto.Select(dto => new SC9L09915Model.SC9L09915AreaInfoData(dto)).ToList();

                Log.Info("★★★★★★★★★" + "4");
                //④作業通知別ウォッチ表示選択状態取得　通知リスト通知項目選択
                var getWorkNotificationWatchDisplaySelection = SC9L09915Service.GetWorkNotificationWatchDisplaySelectionList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain);
                Model.WorkNotificationWatchDisplaySelection = getWorkNotificationWatchDisplaySelection.Select(dto => new SC9L09915Model.SC9L09915WorkNotificationWatchDisplaySelectionData(dto)).ToList();

                Log.Info("★★★★★★★★★" + "5");
                //⑤ゲートカメラ情報取得　通知受信カメラ選択
                var getGateCameraInfo = SC9L09915Service.GetGateCameraInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain);
                Model.GateCameraData = getGateCameraInfo.Select(dto => new SC9L09915Model.SC9L09915GateCameraData(dto)).ToList();

                Log.Info("★★★★★★★★★" + "6");
                //⑥詳細並び順情報取　詳細並び順選択
                var getDetailSortOrder = SC9L09915Service.GetDetailSortOrderList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain);
                Model.DetailSortOrder = getDetailSortOrder.Select(dto => new SC9L09915Model.SC9L09915DetailSortOrderData(dto)).ToList();


                Log.Info("★★★★★★★★★" + "7");
                Model.DisplayModel.Id = methodName;
                Log.Info($"{methodName} End. elapsed:{watch.Elapsed.ToString("s'.'ffff")}");

                Log.Info("★★★★★★★★★" + "8");
                //画面に渡す
                return View(Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 工程別ウォッチ表示選択状態登録　表示項目選択
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult RegisterProcessList(List<SC9L09915ModelProcess> ProcessList)
        {
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Info($"{methodName} WebService Begin.");
            int result = SUCCESS;

            try
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, Context);

                l0ServiceContext.SC9L09915.RegisterProcessWatchDisplaySelection(UserInfo.CdKaisya, UserInfo.CdSyozoTen,UserInfo.CdSyain, ProcessList);
            }
            catch (Exception e)
            {
                result = SYSTEMERROR;
                Log.Error(e);
                Log.Error(e.StackTrace);
            }

            Log.Info($"{methodName} End. elapsed:{watch.Elapsed.ToString("s'.'ffff")}");
            return Json(new { ResultCode = result });
        }

        /// <summary>
        /// 店内エリア別ウォッチ表示選択状態登録　店内管理表示項目選択
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult RegisterInStoreAreaWatchDisplaySelection(List<SC9L09915AreaInfoData> TAreaInfo)
        {
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Info($"{methodName} WebService Begin.");
            int result = SUCCESS;

            try
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, Context);

                l0ServiceContext.SC9L09915.RegisterInStoreAreaWatchDisplaySelection(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain, TAreaInfo);
            }
            catch (Exception e)
            {
                result = SYSTEMERROR;
                Log.Error(e);
                Log.Error(e.StackTrace);
            }

            Log.Info($"{methodName} End. elapsed:{watch.Elapsed.ToString("s'.'ffff")}");
            return Json(new { ResultCode = result });
        }

        /// <summary>
        /// 通知リスト通知項目選択状態登録　通知リスト通知項目選択
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult RegisterWorkNotificationWatchDisplaySelection(List<SC9L09915WorkNotificationWatchDisplaySelectionData> WorkList)
        {
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Info($"{methodName} WebService Begin.");
            int result = SUCCESS;

            try
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, Context);

                l0ServiceContext.SC9L09915.RegisterWorkNotificationWatchDisplaySelection(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain, WorkList);
            }
            catch (Exception e)
            {
                result = SYSTEMERROR;
                Log.Error(e);
                Log.Error(e.StackTrace);
            }

            Log.Info($"{methodName} End. elapsed:{watch.Elapsed.ToString("s'.'ffff")}");
            return Json(new { ResultCode = result });
        }

        /// <summary>
        /// 通知受信カメラ選択状態登録　通知受信カメラ選択
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult RegisterGateCameraWatchDisplaySelection(List<SC9L09915GateCameraData> GateCameraData)
        {
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Info($"{methodName} WebService Begin.");
            int result = SUCCESS;

            try
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, Context);

                l0ServiceContext.SC9L09915.RegisterGateCameraWatchDisplaySelection(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain, GateCameraData);
            }
            catch (Exception e)
            {
                result = SYSTEMERROR;
                Log.Error(e);
                Log.Error(e.StackTrace);
            }

            Log.Info($"{methodName} End. elapsed:{watch.Elapsed.ToString("s'.'ffff")}");
            return Json(new { ResultCode = result });
        }

        /// <summary>
        /// 詳細並び順選択状態登録　詳細並び順選択
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult RegisterDetailSortSelection(List<SC9L09915DetailSortOrderData> DetailSortOrder)
        {
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Info($"{methodName} WebService Begin.");
            int result = SUCCESS;

            try
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, Context);

                l0ServiceContext.SC9L09915.RegisterDetailSortSelection(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdSyain, DetailSortOrder);
            }
            catch (Exception e)
            {
                result = SYSTEMERROR;
                Log.Error(e);
                Log.Error(e.StackTrace);
            }

            Log.Info($"{methodName} End. elapsed:{watch.Elapsed.ToString("s'.'ffff")}");
            return Json(new { ResultCode = result });
        }

        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string cdGmBlock, string cdSetting, string defaultValue)
        {
            var l0SvcCon = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
            var settingData = l0SvcCon.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdGmBlock, cdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK={1}, CD_SETTING={2}]",
                    MethodBase.GetCurrentMethod().Name, cdGmBlock, cdSetting));

                return defaultValue;
            }

            return settingData.SettingValue.Trim();
        }
        #endregion
    }
}
