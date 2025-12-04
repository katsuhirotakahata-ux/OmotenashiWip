using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using System.Reflection;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L1Web.Controllers
{
    /// <summary>
    /// 来店予定リスト(縦)画面用 コントローラ
    /// </summary>
    public class SC9L10109Controller : BaseController<SC9L10109Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L10109Controller()
            : base(new SC9L10109Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L10109";

        #endregion

        #region 公開関数

        /// <summary>
        ///  初期表示
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Index()
        {
            // モデル作成
            if (this.Model != null)
            {
                // プッシュID
                this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdHanbaiten + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');

                // 設定値マスタから洗車管理区分取得
                this.Model.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                                                                 L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                                                                 L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);

                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                var data = l0Context.GetRiyouHanbaitenMasterService.GetConfigValue("MJ_COMMONSVNAME");
                this.Model.commonSvName = data["MJ_COMMONSVNAME"].ToString();
            }

            return View(this.Model);
        }

        /// <summary>
        /// 読込処理
        /// </summary>
        /// <param name="date">予約年月日</param>
        /// <param name="displayMode">画面表示モード 2：名前車番検索の場合, 1：以外の場合</param>
        /// <param name="searchFlag">検索用のフラグ 1：名前, 2：車番</param>
        /// <param name="searchText">検索内容</param>
        /// <returns>結果オブジェクト</returns>
        [HttpPost]
        public ActionResult Load(string date, string displayMode, string searchFlag, string searchText)
        {
            if (string.IsNullOrEmpty(date))
            {
                DateTime today = DateTime.Now;
                date = today.ToString("yyyy/MM/dd");
            }
            if (string.IsNullOrEmpty(displayMode))
            {
                displayMode = "1";
            }
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. date:{0},displayMode:[1],searchFlag:[2],searchText:[3]", date, displayMode, searchFlag, searchText));

            // リストデータ取得部はSC9L10101と共通
            var todoList = this.Context.SC9L10101Service.GetReservationData(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen, date, displayMode, searchFlag, searchText);

            // 設定値マスタから洗車管理区分取得
            todoList.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                                                           L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                                                           L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);
            
            var content = Content(JsonConvert.SerializeObject(todoList), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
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
            var l0SvcCon = new L0ServiceContext(FUNC_ID, this.Context.HanbaitenCd);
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
