using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// SC9L09802_表示時間設定画面
    /// </summary>
    public class SC9L09802Controller : BaseController<SC9L09802Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09802Controller()
            : base(new SC9L09802Model())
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
            /// 必須入力エラー
            /// </summary>
            public static readonly string InputError = "1001";

            /// <summary>
            /// システムエラー
            /// </summary>
            public static readonly string SystemError = "9999";
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var watch = Stopwatch.StartNew();

            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // エラーメッセージを取得
                SetErrMsg();
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return View(this.Model);
        }

        /// <summary>
        /// 読込処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Load()
        {
            var watch = Stopwatch.StartNew();

            ActionResult ret;
            SC9L09802Model data = new SC9L09802Model();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // 設定値一覧情報を取得
                data.SettingListInfo = this.Context.SC9L09802.GetSettingListInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
                
                data.ResultCode = ResultCode.Success;
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);

                data.ResultCode = ResultCode.SystemError;
            }

            ret = Content(JsonConvert.SerializeObject(data), "application/json");

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return ret;
        }

        /// <summary>
        /// 更新時の入力値チェック
        /// </summary>
        /// <param name="updateData">更新対象の設定値マスタ情報</param>
        /// <returns></returns>
        public ActionResult InputCheck(List<SC9L09802SettingMaster> settingMasterList)
        {
            var watch = Stopwatch.StartNew();

            string resCode = ResultCode.Success;
            string message = string.Empty;
            string param = string.Empty;

            try
            {
                param = string.Format("(param:settingMasterList=[{0}])", CreateLogMassage(settingMasterList));
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 設定値のチェックを行う
                foreach (var item in settingMasterList)
                {
                    // 設定値が未設定
                    if (string.IsNullOrWhiteSpace(item.MjSetvalue))
                    {
                        resCode = ResultCode.InputError;
                        message = string.Format(Message[Msg.MSG09802001], item.KjTitle);
                        break;
                    }
                    else if (!System.Text.RegularExpressions.Regex.IsMatch(item.MjSetvalue, @"^[0-9]+$"))
                    {
                        // 数字以外が入っているか
                        resCode = ResultCode.InputError;
                        message = string.Format(Message[Msg.MSG09802003], item.KjTitle);
                        break;
                    }

                    // 設定値を数値変換
                    long setValue = long.Parse(item.MjSetvalue);
                    long minValue = long.Parse(item.NuMin);
                    long maxValue = long.Parse(item.NuMax);

                    // 設定値がしきい値外
                    if (setValue < minValue || setValue > maxValue)
                    {
                        resCode = ResultCode.InputError;
                        message = string.Format(Message[Msg.MSG09802002], item.KjTitle, item.NuMin, item.NuMax);
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                Log.Error(string.Format("{0} SystemError. {1}", MethodBase.GetCurrentMethod().Name, param));

                resCode = ResultCode.SystemError;
                message = WebUtil.GetErrorMessage(2, "表示時間設定", string.Empty);
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resCode, Message = message });
        }

        /// <summary>
        /// 登録処理処理
        /// </summary>
        /// <param name="settingMasterList">登録設定値マスタリスト</param>
        /// <returns></returns>
        public ActionResult Registration(List<SC9L09802SettingMaster> settingMasterList)
        {
            var watch = Stopwatch.StartNew();
            string resCode = ResultCode.Success;
            string message = string.Empty;
            string param = string.Empty;

            try
            {
                // トランザクション開始
                this.Context.Start();

                string logMsg1 = CreateLogMassage(settingMasterList);

                param = string.Format("(param:settingMasterList=[{0}])", logMsg1);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 設定値マスタの更新
                this.Context.SC9L09802.UpdateSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, settingMasterList);

                // トランザクション終了[コミット]
                this.Context.Success();
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e);
                Log.Error(e.StackTrace);
                Log.Error(string.Format("{0} SystemError. {1}", MethodBase.GetCurrentMethod().Name, param));

                resCode = ResultCode.SystemError;
                message = WebUtil.GetErrorMessage(2, "表示時間設定", string.Empty);
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resCode, Message = message });
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 指定のメッセージを複数取得
        /// </summary>
        private void SetErrMsg()
        {
            ViewBag.errMsg1 = Message[Msg.MSG09802001];    // 入力エラー：入力値が未入力
            ViewBag.errMsg2 = Message[Msg.MSG09802002];    // 入力エラー：入力値がしきい値外
            ViewBag.errMsg3 = Message[Msg.MSG09802003];    // 入力エラー：数字以外が入力
        }

        /// <summary>
        /// ログ出力用文字列を作成
        /// </summary>
        /// <param name="list">設定値マスタリスト</param>
        /// <returns>ログ出力用文字列</returns>
        private string CreateLogMassage(List<SC9L09802SettingMaster> list)
        {
            if (list == null)
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            foreach (var item in list)
            {
                sb.Append("[");
                sb.AppendFormat("KjTitle:{0},", item.KjTitle);
                sb.AppendFormat("CdGmblock:{0},", item.CdGmblock);
                sb.AppendFormat("CdSetting:{0},", item.CdSetting);
                sb.AppendFormat("NuMin:{0},", item.NuMin);
                sb.AppendFormat("NuMax:{0},", item.NuMax);
                sb.AppendFormat("MjSetvalue:{0}", item.MjSetvalue);
                sb.AppendLine("],");
            }

            return sb.ToString();
        }

        #endregion
    }
}
