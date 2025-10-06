using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Constant;
using System.Configuration;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// SC9L09817_CSVログ出力画面
    /// </summary>
    public class SC9L09817Controller : BaseController<SC9L09817Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09817Controller()
            : base(new SC9L09817Model())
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
            /// システムエラー
            /// </summary>
            public static readonly string SystemError = "9999";
        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L09817";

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
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            // メッセージマスタからメッセージを取得
            this.Model.GyakutenMessage = Message[Msg.MSG09817001];
            // // 設定値マスタからCSV最大出力期間取得
            var maxDate = GetSetteingMasterValue(L0Constant.TVWL003MConst.L1.CdGmBlock,
                                                 L0Constant.TVWL003MConst.L1.CsvMaxOutputDate.CdSetting,
                                                 L0Constant.TVWL003MConst.L1.CsvMaxOutputDate.CdSetting);
            this.Model.MaxDateOverMessage = string.Format(Message[Msg.MSG09817002], maxDate);

            return View(this.Model);
        }

        /// <summary>
        /// 読込処理
        /// </summary>
        /// <param name="kbBunrui">分類</param>
        /// <returns></returns>
        public ActionResult Load(string[] kbBunrui)
        {
            var watch = Stopwatch.StartNew();

            ActionResult ret;
            SC9L09817Model data = new SC9L09817Model();

            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // CSV出力ログ取得
                data.CsvOutputLogList = this.Context.SC9L09817.GetCsvOutputLogList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, DateTime.Now.ToString("yyyy/MM/dd"), DateTime.Now.ToString("yyyy/MM/dd"), "", kbBunrui);
                data.ResultCode = ResultCode.Success;
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);

                data.ResultCode = ResultCode.SystemError;
            }

            data.CsvMaxOutputDate = int.Parse(GetSetteingMasterValue(L0Constant.TVWL003MConst.L1.CdGmBlock, L0Constant.TVWL003MConst.L1.CsvMaxOutputDate.CdSetting, "31"));

            ret = Content(JsonConvert.SerializeObject(data), "application/json");

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return ret;
        }

        /// <summary>
        /// CSV出力ログ検索処理
        /// </summary>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        /// <param name="cdSyuturyoku">出力ユーザー</param>
        /// <param name="kbBunrui">分類</param>
        /// <returns></returns>
        public ActionResult Search(string ddSyuturyokuSt, string ddSyuturyokuEd, string cdSyuturyoku, string kbBunrui)
        {
            var watch = Stopwatch.StartNew();

            ActionResult ret;
            SC9L09817Model data = new SC9L09817Model();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                DateTime startDate;
                if (!DateTime.TryParse(ddSyuturyokuSt, out startDate))
                {
                    startDate = DateTime.Parse(ddSyuturyokuSt);
                }
                DateTime endDate;
                if (!DateTime.TryParse(ddSyuturyokuEd, out endDate))
                {
                    endDate = DateTime.Parse(ddSyuturyokuEd);
                }

                // CSV出力ログ取得
                data.CsvOutputLogList = this.Context.SC9L09817.GetCsvOutputLogList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, startDate.ToString("yyyy/MM/dd"), endDate.ToString("yyyy/MM/dd"), cdSyuturyoku, kbBunrui.Split(','));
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

        #endregion

        #region 非公開関数

        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string cdGmBlock, string cdSetting, string defaultValue)
        {
            var l0SvcCon = new L0ServiceContext(FuncId, this.Context.HanbaitenCd);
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
