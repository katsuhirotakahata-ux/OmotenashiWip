using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.IO;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;

namespace Lexus.Omotenashi.L1Web.Controllers
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のコントローラ
    /// </summary>
    public class SC9L10108Controller : BaseController<SC9L10108Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L10108Controller()
            : base(new SC9L10108Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L10108";

        /// <summary>
        /// 文字コード
        /// </summary>
        private const string CharacterCode = "Shift_JIS";
        #endregion

        #region 公開関数

        /// <summary>
        /// SC9L10108 来店グラフ画面 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // リクエストパラメータより表示対象日を取得
                string displayDate = Request["displayDate"];

                if (string.IsNullOrEmpty(displayDate))
                {
                    // パラメータ未設定時
                    // 表示対象日を本日とする。
                    this.Model.DtDisplay = DateTime.Now.ToString("yyyy/MM/dd");
                }
                else
                {
                    this.Model.DtDisplay = displayDate;
                }

                // 各種設定値取得
                this.Model.TmDisplayStartTime = GetSetteingMasterValueToInt(L0Constant.TVWL003MConst.L1.CdGmBlock,
                        L0Constant.TVWL003MConst.L1.TmDisplayStartTime.CdSetting, "8");
                this.Model.TmDisplayEndTime = GetSetteingMasterValueToInt(L0Constant.TVWL003MConst.L1.CdGmBlock,
                        L0Constant.TVWL003MConst.L1.TmDisplayEndTime.CdSetting, "20");
                this.Model.TmDisplayIntervalTime = GetSetteingMasterValueToInt(L0Constant.TVWL003MConst.L1.CdGmBlock,
                        L0Constant.TVWL003MConst.L1.TmDisplayIntervalTime.CdSetting, "60");
                this.Model.CalendarNotSelectDate = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock, 
                        L0Constant.TVWL003MConst.L0.CalendarNotSelectDate.CdSetting, "3");
                // 設定値マスタからCSV最大出力期間取得
                var maxDate = GetSetteingMasterValue(L0Constant.TVWL003MConst.L1.CdGmBlock,
                        L0Constant.TVWL003MConst.L1.CsvMaxOutputDate.CdSetting,"31");
                this.Model.CsvMaxOutputDate = int.Parse(maxDate);

                // メッセージマスタからメッセージを取得
                this.Model.GyakutenMessage = Message[Msg.MSG10101004];
                this.Model.MaxDateOverMessage = string.Format(Message[Msg.MSG10101005], maxDate);

                // 表示対象時間情報を取得
                this.Context.SC9L10108Service.SetTmDisplayData(this.Model);

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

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
        /// グラフ情報取得処理
        /// </summary>
        /// <param name="displayDate">取得対象日</param>
        /// <param name="isGetPlanData">予定取得フラグ</param>
        /// <param name="isGetActualData">実績取得フラグ</param>
        /// <returns></returns>
        public ActionResult GetGraphData(string displayDate, string isGetPlanData, string isGetActualData)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:displayDate=[{0}], isGetPlanData=[{1}], isGetActualData=[{2}])",
                displayDate, isGetPlanData, isGetActualData);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            ActionResult ret;

            try
            {
                DateTime stDate;
                DateTime.TryParseExact(displayDate, "yyyy/MM/dd", null, DateTimeStyles.None, out stDate);

                DateTime edDate;
                edDate = new DateTime(stDate.Year, stDate.Month, stDate.Day, 23, 59, 59);

                SC9L10108Model data = new SC9L10108Model() {
                    AndonData = new SC9L10108Andon(),
                    GraphData = new SC9L10108Graph()
                };

                // 各種設定値取得
                data.GraphData.GraphStartTime = GetSetteingMasterValueToInt(L0Constant.TVWL003MConst.L1.CdGmBlock,
                        L0Constant.TVWL003MConst.L1.GraphStartTime.CdSetting, "8");
                data.GraphData.GraphEndTime = GetSetteingMasterValueToInt(L0Constant.TVWL003MConst.L1.CdGmBlock,
                        L0Constant.TVWL003MConst.L1.GraphEndTime.CdSetting, "20");
                data.GraphData.GraphIntervalTime = GetSetteingMasterValueToInt(L0Constant.TVWL003MConst.L1.CdGmBlock,
                        L0Constant.TVWL003MConst.L1.GraphIntervalTime.CdSetting, "30");

                // ラベル情報を取得
                this.Context.SC9L10108Service.SetGraphLabelData(data);

                // 来店予定データ取得
                if (isGetPlanData == "1")
                {
                    this.Context.SC9L10108Service.GetPlanDataForGraph(data, UserInfo.CdKaisya, UserInfo.CdSyozoTen, stDate, edDate);
                }

                // 来店実績データ取得
                if (isGetActualData == "1")
                {
                    this.Context.SC9L10108Service.GetActualDataForGraph(data, UserInfo.CdKaisya, UserInfo.CdSyozoTen, stDate, edDate);
                }

                ret = Content(JsonConvert.SerializeObject(data), "application/json");
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return ret;
        }

        /// <summary>
        /// CSVファイルの出力処理
        /// </summary>
        /// <param name="isGetPlanData">予定取得フラグ</param>
        /// <param name="isGetActualData">実績取得フラグ</param>
        /// <param name="dateFrom">CSV出力開始日</param>
        /// <param name="dateTo">CSV出力終了日</param>
        /// <param name="password">パスワード</param>
        /// <returns></returns>
        public ActionResult OutputCsv(string isGetPlanData, string isGetActualData, string dateFrom, string dateTo, string password)
        {
            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:isGetPlanData=[{0}], isGetActualData=[{1}]), dateFrom=[{2}], dateTo=[{3}], password=[{4}]",
                isGetPlanData, isGetActualData, dateFrom, dateTo, password);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            try
            {
                // 取得開始日付
                DateTime stDate;
                DateTime.TryParseExact(dateFrom, "yyyy/MM/dd", null, DateTimeStyles.None, out stDate);

                // 取得終了日付
                DateTime edDate;
                DateTime.TryParseExact(dateTo, "yyyy/MM/dd", null, DateTimeStyles.None, out edDate);
                edDate = new DateTime(edDate.Year, edDate.Month, edDate.Day, 23, 59, 59);

                var zip = new Ionic.Zip.ZipFile(Encoding.GetEncoding(CharacterCode))
                {
                    Password = password
                };

                // 来店予定データ取得
                if (isGetPlanData == "1")
                {
                    string csvDataPln = this.Context.SC9L10108Service.GetPlanCsvData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, stDate, edDate);
                    zip.AddEntry(this.Context.UserId + "_" + stDate.ToString("yyyyMMdd") + "-" + edDate.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("HHmm") + "_来店予定.csv", Encoding.GetEncoding(CharacterCode).GetBytes(csvDataPln));

                    this.Context.SC9L10108Service.CreatCsvOutputLog(UserInfo.CdKaisya, UserInfo.CdSyozoTen, L0Constant.TVWL046TConst.KbBunrui.raitenGraphYoteiItiran, stDate.ToString("yyyy/MM/dd"), edDate.ToString("yyyy/MM/dd"));
                }

                // 来店実績データ取得
                if (isGetActualData == "1")
                {
                    string csvDataAct = this.Context.SC9L10108Service.GetActualCsvData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, stDate, edDate);
                    zip.AddEntry(this.Context.UserId + "_" + stDate.ToString("yyyyMMdd") + "-" + edDate.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("HHmm") + "_来店実績.csv", Encoding.GetEncoding("Shift_JIS").GetBytes(csvDataAct));

                    this.Context.SC9L10108Service.CreatCsvOutputLog(UserInfo.CdKaisya, UserInfo.CdSyozoTen, L0Constant.TVWL046TConst.KbBunrui.raitenGraphJissekiItiran, stDate.ToString("yyyy/MM/dd"), edDate.ToString("yyyy/MM/dd"));
                }

                var ms = new MemoryStream();
                zip.Save(ms);
                ms.Position = 0;

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return File(ms, System.Net.Mime.MediaTypeNames.Application.Zip, this.Context.UserId + "_" + stDate.ToString("yyyyMMdd") + "-" + edDate.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("HHmm") + "_来店情報.zip");
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 設定値マスタより値を取得しint型で返却します。
        /// </summary>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private int GetSetteingMasterValueToInt(string cdGmBlock, string cdSetting, string defaultValue)
        {
            string settingVal = GetSetteingMasterValue(cdGmBlock, cdSetting, defaultValue);

            int ret = 0;

            if (int.TryParse(settingVal, out ret))
            {
                return ret;
            }

            if (int.TryParse(defaultValue, out ret))
            {
                return ret;
            }

            return 0;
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
