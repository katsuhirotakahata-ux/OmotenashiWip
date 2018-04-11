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
                this.Model.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                        L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                        L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);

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
        /// <param name="displayTime">取得対象時間</param>
        /// <param name="isGetPlanData">予定取得フラグ</param>
        /// <param name="isGetActualData">実績取得フラグ</param>
        /// <returns></returns>
        public ActionResult GetGraphData(string displayDate, string displayTime, string isGetPlanData, string isGetActualData)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:displayDate=[{0}], displayTime=[{1}], isGetPlanData=[{2}], isGetActualData=[{3}])", 
                displayDate, displayTime, isGetPlanData, isGetActualData);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            ActionResult ret;

            try
            {
                DateTime stDate;
                DateTime.TryParseExact(displayDate, "yyyy/MM/dd", null, DateTimeStyles.None, out stDate);

                DateTime edDate;
                if (string.IsNullOrWhiteSpace(displayTime))
                {
                    // 取得対象時間未指定時、取得対象日の23:59:59までとする
                    edDate = new DateTime(stDate.Year, stDate.Month, stDate.Day, 23, 59, 59);
                }
                else
                {
                    DateTime.TryParseExact(displayDate + displayTime, "yyyy/MM/ddHH:mm", null, DateTimeStyles.None, out edDate);
                }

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
                data.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                        L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                        L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);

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
        /// <param name="displayDate">取得対象日</param>
        /// <param name="displayTime">取得対象時間</param>
        /// <param name="isGetPlanData">予定取得フラグ</param>
        /// <param name="isGetActualData">実績取得フラグ</param>
        /// <returns></returns>
        public ActionResult OutputCsv(string displayDate, string displayTime, string isGetPlanData, string isGetActualData)
        {
            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:displayDate=[{0}], displayTime=[{1}], isGetPlanData=[{2}], isGetActualData=[{3}])",
                displayDate, displayTime, isGetPlanData, isGetActualData);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            try
            {
                string csvFileNamePrefix = string.Empty;

                // 取得開始日時
                DateTime stDate;
                DateTime.TryParseExact(displayDate, "yyyy/MM/dd", null, DateTimeStyles.None, out stDate);

                // 取得終了日時
                DateTime edDate;
                if (string.IsNullOrWhiteSpace(displayTime))
                {
                    // 取得対象時間未指定時、取得対象日の23:59:59までとする
                    edDate = new DateTime(stDate.Year, stDate.Month, stDate.Day, 23, 59, 59);
                    csvFileNamePrefix = stDate.ToString("yyyyMMdd_HHmm_");
                }
                else
                {
                    DateTime.TryParseExact(displayDate + displayTime, "yyyy/MM/ddHH:mm", null, DateTimeStyles.None, out edDate);
                    csvFileNamePrefix = edDate.ToString("yyyyMMdd_HHmm_");
                }

                var zip = new Ionic.Zip.ZipFile(Encoding.GetEncoding("shift_jis"));

                // 来店予定データ取得
                if (isGetPlanData == "1")
                {
                    string csvDataPln = this.Context.SC9L10108Service.GetPlanCsvData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, stDate, edDate);
                    zip.AddEntry(csvFileNamePrefix + "来店予定.csv", Encoding.GetEncoding("Shift_JIS").GetBytes(csvDataPln));
                }

                // 来店実績データ取得
                if (isGetActualData == "1")
                {
                    string csvDataAct = this.Context.SC9L10108Service.GetActualCsvData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, stDate, edDate);
                    zip.AddEntry(csvFileNamePrefix + "来店実績.csv", Encoding.GetEncoding("Shift_JIS").GetBytes(csvDataAct));
                }

                var ms = new MemoryStream();
                zip.Save(ms);
                ms.Position = 0;

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return File(ms, System.Net.Mime.MediaTypeNames.Application.Zip, csvFileNamePrefix + "来店情報.zip");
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
            var l0SvcCon = new L0ServiceContext(FuncId);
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
