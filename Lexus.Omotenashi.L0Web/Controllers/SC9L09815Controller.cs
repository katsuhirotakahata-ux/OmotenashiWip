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
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// SC9L09815_その他目的入力補助画面
    /// </summary>
    public class SC9L09815Controller : BaseController<SC9L09815Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09815Controller()
            : base(new SC9L09815Model())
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

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L09815";

        /// <summary>
        /// その他目的登録最大件数(初期値)
        /// </summary>
        private const string MaxDefaultValue = "12";
        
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

                // システム設定より値を取得
                string settingVal = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                    L0Constant.TVWL003MConst.L0.MaximumNumberOfSonotaMokuteki.CdSetting,
                    MaxDefaultValue);

                decimal result = 0;
                if (decimal.TryParse(settingVal, out result))
                {
                    // 数値変換可能な場合
                    this.Model.MaximumNumber = settingVal;
                }
                else
                {
                    // 数値変化不可能
                    this.Model.MaximumNumber = MaxDefaultValue;
                }

                // エラーメッセージを取得
                SetErrMsg(this.Model.MaximumNumber);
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
            SC9L09815Model data = new SC9L09815Model();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // その他目的情報取得
                data.SonotaMokutekiList = this.Context.SC9L09815.GetSonotaMokutekiList(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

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
        /// 追加時の入力値チェック
        /// </summary>
        /// <param name="addData">追加対象データ</param>
        /// <returns></returns>
        public ActionResult InputCheck(SC9L09815SonotaMokuteki addData)
        {
            var watch = Stopwatch.StartNew();

            string resCode = ResultCode.Success;
            string message = string.Empty;
            string param = string.Empty;
            try
            {
                param = string.Format("(param:addData=[{0}])", CreateLogMassage(addData));
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 各種入力値のチェックを行う
                // ボタン名称
                if (string.IsNullOrWhiteSpace(addData.MjText))
                {
                    resCode = ResultCode.InputError;
                    message = Message[Msg.MSG09815001];
                }
                else if (Encoding.GetEncoding("Shift_JIS").GetByteCount(Uri.UnescapeDataString(addData.MjText)) > 20)
                {
                    resCode = ResultCode.InputError;
                    message = Message[Msg.MSG09815002];
                }
                // 登録文字列
                if (string.IsNullOrWhiteSpace(addData.MjValue))
                {
                    resCode = ResultCode.InputError;
                    message = Message[Msg.MSG09815004];
                }
                else if (Encoding.GetEncoding("Shift_JIS").GetByteCount(Uri.UnescapeDataString(addData.MjValue)) > 40)
                {
                    resCode = ResultCode.InputError;
                    message = Message[Msg.MSG09815005];
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                Log.Error(string.Format("{0} SystemError. {1}", MethodBase.GetCurrentMethod().Name, param));

                resCode = ResultCode.SystemError;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resCode, Message = message });
        }
        
        /// <summary>
        /// 登録処理処理
        /// </summary>
        /// <param name="updateList">その他目的リスト</param>
        /// <returns></returns>
        public ActionResult Registration(List<SC9L09815SonotaMokuteki> updateList)
        {
            var watch = Stopwatch.StartNew();
            string resCode = ResultCode.Success;
            string message = string.Empty;
            string param = string.Empty;
            try
            {
                // トランザクション開始
                this.Context.Start();

                string logMsg1 = CreateLogMassage(updateList);

                param = string.Format("(param:updateList=[{0}])", logMsg1);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // その他目的情報の削除
                this.Context.SC9L09815.DeleteSonotaMokutekiInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                // その他目的情報の作成/更新
                this.Context.SC9L09815.CreateSonotaMokutekiInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, updateList);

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
                message = WebUtil.GetErrorMessage(2, "その他目的情報", string.Empty); ;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resCode, Message = message });
        }

        #endregion

        #region 非公開関数
        /// <summary>
        /// 指定のメッセージを複数取得
        /// </summary>
        private void SetErrMsg(string maxNumber)
        {
            ViewBag.errMsg1 = Message[Msg.MSG09815001];    // 入力エラー：ボタン名称
            ViewBag.errMsg2 = Message[Msg.MSG09815002];    // 入力エラー：登録文字列
            ViewBag.errMsg3 = Message[Msg.MSG09815003];    // 登録エラー：重複
            ViewBag.errMsg4 = Message[Msg.MSG09815004];    // 入力エラー：ボタン名称
            ViewBag.errMsg5 = Message[Msg.MSG09815005];    // 入力エラー：登録文字列
            ViewBag.errMsg6 = Message[Msg.MSG09815006];    // 登録エラー：重複
            string msg7 = Message[Msg.MSG09815007];        // 登録エラー：最大件数越え
            ViewBag.errMsg7 = string.Format(msg7, maxNumber);    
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
            var l0SvcCon = new L0ServiceContext(FuncId, this.UserInfo.CdHanbaiten);
            var settingData = l0SvcCon.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdGmBlock, cdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK={1}, CD_SETTING={2}]",
                    MethodBase.GetCurrentMethod().Name, cdGmBlock, cdSetting));

                return defaultValue;
            }

            return settingData.SettingValue.Trim();
        }

        /// <summary>
        /// ログ出力用文字列を作成
        /// </summary>
        /// <param name="list">その他目的情報リスト</param>
        /// <returns>ログ出力用文字列</returns>
        private string CreateLogMassage(List<SC9L09815SonotaMokuteki> list)
        {
            if (list == null)
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            foreach (var item in list)
            {
                sb.Append("[");
                sb.AppendFormat("CdSMokuteki:{0},", item.CdSMokuteki);
                sb.AppendFormat("MjText:{0},", item.MjText);
                sb.AppendFormat("MjValue:{0},", item.MjValue);
                sb.AppendFormat("CdSort:{0},", item.CdSort);
                sb.AppendLine("],");
            }

            return sb.ToString();
        }

        /// <summary>
        /// ログ出力用文字列を作成
        /// </summary>
        /// <param name="data">その他目的情報</param>
        /// <returns>ログ出力用文字列</returns>
        private string CreateLogMassage(SC9L09815SonotaMokuteki data)
        {
            if (data == null)
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            sb.AppendFormat("CdSMokuteki:{0},", data.CdSMokuteki);
            sb.AppendFormat("MjText:{0},", data.MjText);
            sb.AppendFormat("MjValue:{0},", data.MjValue);
            sb.AppendFormat("CdSort:{0},", data.CdSort);
            sb.Append("]");

            return sb.ToString();
        }
        #endregion
    }
}
