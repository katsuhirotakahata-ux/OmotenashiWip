using System;
using System.Collections.Generic;
using System.Configuration;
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
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Text;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L1Biz.Service;
using System.Reflection;
using Lexus.Omotenashi.Common.Constant;
using System.IO;


namespace Lexus.Omotenashi.L1Web.Controllers
{
    /// <summary>
    /// 来店予定リストコントローラ
    /// </summary>
    public class SC9L10101Controller : BaseController<SC9L10101Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L10101Controller()
            : base(new SC9L10101Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L10101";

        /// <summary>
        /// 文字コード
        /// </summary>
        private const string CharacterCode = "Shift_JIS";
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
                this.Model.PushUserId = "SC9L10101@" + UserInfo.CdHanbaiten + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                // 設定値マスタから洗車管理区分取得
                this.Model.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                                                                 L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                                                                 L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);
                // メッセージマスタからメッセージを取得
                this.Model.GyakutenMessage = Message[Msg.MSG10101004];
                // // 設定値マスタからCSV最大出力期間取得
                var maxDate = GetSetteingMasterValue(L0Constant.TVWL003MConst.L1.CdGmBlock,
                                                     L0Constant.TVWL003MConst.L1.CsvMaxOutputDate.CdSetting,
                                                     L0Constant.TVWL003MConst.L1.CsvMaxOutputDate.CdSetting);
                this.Model.MaxDateOverMessage = string.Format(Message[Msg.MSG10101005], maxDate);

                // 設定値マスタからカレンダー過去日付選択不可期間
                this.Model.CalendarNotSelectDate = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                                                    L0Constant.TVWL003MConst.L0.CalendarNotSelectDate.CdSetting,
                                                    "3");
                this.Model.CdHanbaiten = UserInfo.CdHanbaiten;

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.UserInfo.CdHanbaiten);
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
            
            SC9L10101Model todoList = this.Context.SC9L10101Service.GetReservationData(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen, date, displayMode, searchFlag, searchText);

            // 入出庫区分の編集
            foreach (SC9L10101DTO reservation in todoList.reservationList)
            {
                // 登録元区分を取得する
                string kbTorokmot = this.Context.SC9L10101Service.GetKbTorokmot(reservation.CdYoyaku);

                // 登録元区分が現行i-CROP-Jまたは次期i-CROP-Jである場合
                // 入出庫区分と名称を空固定に変更する
                if (kbTorokmot == L1Constant.TVWL101TConst.KB_TOROKMOT.CurrentICJ
                    || kbTorokmot == L1Constant.TVWL101TConst.KB_TOROKMOT.NextICJ)
                {
                    reservation.CdNyusyukko = string.Empty;
                    reservation.MjNyusyukko = string.Empty;
                }
            }

            // 設定値マスタから洗車管理区分取得
            todoList.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                                                           L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                                                           L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);

            todoList.CsvMaxOutputDate = int.Parse(GetSetteingMasterValue(L0Constant.TVWL003MConst.L1.CdGmBlock, L0Constant.TVWL003MConst.L1.CsvMaxOutputDate.CdSetting, "31"));

            var content = Content(JsonConvert.SerializeObject(todoList), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }
        /// <summary>
        /// 重要メモ検索
        /// </summary>
        /// <param name="searchText">検索内容</param>
        /// <returns>結果オブジェクト</returns>
        [HttpPost]
        public ActionResult SearchZyuyo(List<SC9L10101DTO> reservationList, string searchText)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. searchText:{0},reservationList:{1}", searchText, reservationList));
            List<string> cdYoyakus = new List<string>();
            L0ServiceContext l0Context = new L0ServiceContext("SC9L10101", this.Context);
            if (reservationList != null && reservationList.Count > 0 && !String.IsNullOrEmpty(searchText))
            {
                foreach (SC9L10101DTO dto in reservationList)
                {
                    if (!string.IsNullOrEmpty(dto.CdCstmr))
                    {
                        int i = l0Context.ZyuyoMemoService.SearchZyuyo(this.UserInfo.CdKaisya, Convert.ToDecimal(dto.CdCstmr.Trim()), searchText);
                        if (i > 0)
                        {
                            cdYoyakus.Add(dto.CdYoyaku);
                            continue;
                        }
                    }
                }
            }
            var content = Content(JsonConvert.SerializeObject(cdYoyakus), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }
        /// <summary>
        /// グラフ表示処理
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Graph()
        {
            DateTime date;
            if (!DateTime.TryParse(Request["date"], out date))
            {
                date = DateTime.Now;
            }

            var model = this.Context.SC9L10101Service.GetGraphData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, date.ToString("yyyy/MM/dd"));
            model.Date = date.ToString("yyyy年MM月dd日");
            model.DateParam = date.ToString("yyyy/MM/dd");

            return View(model);
        }

        /// <summary>
        /// CSV出力処理
        /// </summary>
        /// <returns>CSVファイル</returns>
        public ActionResult Csv()
        {
            DateTime dateFrom;
            if (!DateTime.TryParse(Request["dateFrom"], out dateFrom))
            {
                dateFrom = DateTime.Parse(Request["dateFrom"]);
            }
            DateTime dateTo;
            if (!DateTime.TryParse(Request["dateTo"], out dateTo))
            {
                dateTo = DateTime.Parse(Request["dateTo"]);
            }
            string displayMode = "1";
            if (!string.IsNullOrEmpty(Request["displayMode"]))
            {
                displayMode = Request["displayMode"];
            }
            string searchFlag = "1";
            if (!string.IsNullOrEmpty(Request["searchFlag"]))
            {
                searchFlag = Request["searchFlag"];
            }
            string searchText = "";
            if (!string.IsNullOrEmpty(Request["searchText"]))
            {
                searchText = Request["searchText"];
            }
            string password = "";
            if (!string.IsNullOrEmpty(Request["password"]))
            {
                password = Request["password"];
            }

            var csv = this.Context.SC9L10101Service.GetCsv(UserInfo.CdKaisya, UserInfo.CdSyozoTen,
                dateFrom.ToString("yyyy/MM/dd"), dateTo.ToString("yyyy/MM/dd"), displayMode, searchFlag, searchText);

            this.Context.SC9L10101Service.CreatCsvOutputLog(UserInfo.CdKaisya, UserInfo.CdSyozoTen, L0Constant.TVWL046TConst.KbBunrui.YoyakuIchiran, dateFrom.ToString("yyyy/MM/dd"), dateTo.ToString("yyyy/MM/dd"));

            var zip = new Ionic.Zip.ZipFile(Encoding.GetEncoding(CharacterCode))
            {
                Password = password
            };

            zip.AddEntry(this.Context.UserId + "_" + dateFrom.ToString("yyyyMMdd") + "-" + dateTo.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("HHmm") + "_来店予定.csv", Encoding.GetEncoding(CharacterCode).GetBytes(csv));

            var ms = new MemoryStream();
            zip.Save(ms);
            ms.Position = 0;

            return File(ms, System.Net.Mime.MediaTypeNames.Application.Zip, this.Context.UserId + "_" + dateFrom.ToString("yyyyMMdd") + "-" + dateTo.ToString("yyyyMMdd") + "-" + DateTime.Now.ToString("HHmm") + "_来店予定.zip");
        }

        /// <summary>
        /// 車両情報と顧客関連性情報と顧客情報を削除
        /// </summary>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        [HttpPost]
        public void DeleteVclAndCstmr(decimal vclCd, decimal cstmrCd)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. vclCd:{0}, cstmrCd:{1}", vclCd, cstmrCd));

                this.Context.Start();
                this.Context.SC9L10101Service.DeleteVclAndCstmr(this.UserInfo.CdKaisya, vclCd, cstmrCd);
                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
            }
        }

        /// <summary>
        /// 予約削除処理
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>処理結果</returns>
        [HttpPost]
        public ActionResult DeleteReservation(string yoyakuCd)
        {
            string message = string.Empty;
            string result = "0";

            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. yoyakuCd:{0}", yoyakuCd));

                L0ServiceContext l0Context = new L0ServiceContext("SC9L10101", this.Context);

                this.Context.Start();

                var cdyoyakus = yoyakuCd.Split(',');
                //代表予約ID
                decimal repCdYoyaku = decimal.Parse(cdyoyakus[0]);

                var dto = l0Context.ReservationService.GetReservationCustomerInfo(repCdYoyaku);

                int delete = 0;

                // 来店中か判断
                if (l0Context.ReservationService.IsVisit(repCdYoyaku, "2"))
                {
                    result = "7000";
                    message = Message[Msg.MSG10101002];
                }
                else
                {
                    foreach (var cdyoyaku in cdyoyakus)
                    {

                        delete = this.Context.SC9L10101Service.DeleteReservation(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen, cdyoyaku);

                        if (delete != 0)
                        {
                            result = "8000";
                            break;
                        }
                    }
                    if (delete == 0)
                    {
                        //ご用命情報の更新
                        l0Context.GoyomeiService.UpdateKbDelReserve(dto.CdKaisya, dto.CdTenpo, dto.CdCstmr, dto.CdVcl, dto.DtYoyaku, dto.TmYotei, L0Constant.TVWL021TConst.KB_DELRESERVE.Delete);
                        l0Context.GoyomeiService.UpdateGoyomeiAggregation(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen, repCdYoyaku);

                        // メモ内容を来店目的件数分複製する
                        l0Context.TransferOfService.CopyTransferOfList(repCdYoyaku, yoyakuCd);
                    }
                }

                // 正常終了時
                if (result == "0")
                {
                    // コミット
                    this.Context.Success();

                    // ReservationBoardへのPush
                    L0ServiceContext l0ServiceContext = new L0ServiceContext("SC9L10101", this.UserInfo.CdHanbaiten);
                    l0ServiceContext.SendNotifyUpdateReservationInfo.Update(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen);
                }
                else
                {
                    // ロールバック
                    this.Context.Abort();
                }

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                Log.Error(string.Format("予約削除処理失敗 yoyakuCd:{0}", yoyakuCd));
                result = "9999";
                message = WebUtil.GetErrorMessage(3, "予約情報", string.Empty);
            }

            return Json(new { ResultCode = result, Message = message });
        }

        /// <summary>
        /// 来店処理
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>処理結果</returns>
        [HttpPost]
        public ActionResult Raiten(string yoyakuCd)
        {
            string message = string.Empty;
            string result = "0";

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. yoyakuCd:{0}", yoyakuCd));
            
            try
            {
                // 既に来店しているかチェック
                L0ServiceContext l0Context = new L0ServiceContext("SC9L10101", this.Context);

                if (l0Context.ReservationService.IsVisit(decimal.Parse(yoyakuCd), "1"))
                {
                    result = "7000";
                    message = Message[Msg.MSG10101001];
                }
                else
                {
                    this.Context.Start();
                    l0Context.ReservationService.CreateNotifyVisit(decimal.Parse(yoyakuCd));
                    this.Context.Success();

                    // 受付管理モニターへPushを送信する
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters["CAMERACODE"] = "";
                    l0Context.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), "2110", parameters);
                }

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                Log.Error(string.Format("来店処理失敗 yoyakuCd:{0}", yoyakuCd));
                result = "9999";
                message = WebUtil.GetErrorMessage(1, "来店情報", string.Empty);
            }

            return Json(new { ResultCode = result, Message = message });
        }

        /// <summary>
        /// 最新更新日時取得
        /// </summary>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <returns>最新更新日時</returns>
        [HttpPost]
        public string GetLatestUpdateDate(string yoyakuDt)
        {
            return this.Context.SC9L10101Service.GetLatestUpdateDate(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen, yoyakuDt);
        }

        /// <summary>
        /// 予約チップの復元処理
        /// </summary>
        /// <param name="yoyakuCd">復元対象の予約ID(複数の場合は[,]区切り)</param>
        /// <param name="aliveSameReserveFlg">同日同時刻の同一顧客予約有無</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DeleteCancelReservation(string yoyakuCd, bool aliveSameReserveFlg)
        {
            string message = string.Empty;
            string result = "0";

            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. yoyakuCd:{0}", yoyakuCd));

                L0ServiceContext l0Context = new L0ServiceContext("SC9L10101", this.Context);

                this.Context.Start();

                var cdyoyakus = yoyakuCd.Split(',');
                //代表予約ID
                decimal repCdYoyaku = decimal.Parse(cdyoyakus[0]);

                ReservationCustomerDTO dto = l0Context.ReservationService.GetReservationCustomerInfo(repCdYoyaku);

                // 復元前の代表予約IDを取得する
                var beforeRepCdYoyaku = l0Context.ReservationService.GetRepresentYoyakuId(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdCstmr, dto.DtYoyaku, dto.TmYotei);

                bool deleteFlg = true;
                foreach (var cdyoyaku in cdyoyakus)
                {
                    int ret = this.Context.SC9L10101Service.DeleteCancelReservation(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen, cdyoyaku);
                    if (ret == 0)
                    {
                        deleteFlg = false;
                        break;
                    }
                }
                //ご用命情報の更新
                l0Context.GoyomeiService.UpdateKbDelReserve(dto.CdKaisya, dto.CdTenpo, dto.CdCstmr, dto.CdVcl, dto.DtYoyaku, dto.TmYotei, L0Constant.TVWL021TConst.KB_DELRESERVE.Alive);
                if (aliveSameReserveFlg == true)
                {
                    l0Context.GoyomeiService.DeleteOverlappingGoyomei(dto.CdKaisya, dto.CdTenpo, dto.CdCstmr, dto.CdVcl, dto.DtYoyaku, dto.TmYotei);
                }
                l0Context.GoyomeiService.UpdateGoyomeiAggregation(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen, repCdYoyaku);

                // 復元後の代表予約IDを取得する
                var afterRepCdYoyaku = l0Context.ReservationService.GetRepresentYoyakuId(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdCstmr, dto.DtYoyaku, dto.TmYotei);

                //申し送りリスト(TVWL022T)の予約IDを巻き替える 
                if (beforeRepCdYoyaku == afterRepCdYoyaku)
                {
                    // 復元前の代表予約IDと復元後の代表予約IDが同じ場合
                    l0Context.TransferOfService.UpdateCdYoyaku(repCdYoyaku, afterRepCdYoyaku);
                }
                else
                {
                    // 復元前の代表予約IDと復元後の代表予約IDが違う場合
                    l0Context.TransferOfService.UpdateCdYoyaku(beforeRepCdYoyaku, afterRepCdYoyaku);
                }

                if (deleteFlg)
                {
                    // コミット
                    this.Context.Success();

                    // ReservationBoardへのPush
                    L0ServiceContext l0ServiceContext = new L0ServiceContext("SC9L10101", this.UserInfo.CdHanbaiten);
                    l0ServiceContext.SendNotifyUpdateReservationInfo.Update(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen);

                    Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
                }
                else
                {
                    this.Context.Abort();
                    Log.Info(string.Format("復元処理失敗(既に別端末にて復元済み) yoyakuCd:{0}", yoyakuCd));
                    result = "7000";
                    message = "既に別端末にて、復元済みです。";
                }
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                Log.Error(string.Format("復元処理失敗 yoyakuCd:{0}", yoyakuCd));
                result = "9999";
                message = WebUtil.GetErrorMessage(2, "予約情報", string.Empty);
            }

            return Json(new { ResultCode = result, Message = message });
        }

        /// <summary>
        /// 同日同時刻に同一顧客車両の予約が存在するかチェック
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>同日同時刻の同一顧客予約有無</returns>
        public ActionResult CheckAlive(string yoyakuCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. yoyakuCd:{0}", yoyakuCd));

            string message = string.Empty;

            L0ServiceContext l0Context = new L0ServiceContext("SC9L10101", this.Context);
            ReservationCustomerDTO dto = l0Context.ReservationService.GetReservationCustomerInfo(decimal.Parse(yoyakuCd));

            bool aliveSameReserveFlg = l0Context.PurposeService.CheckAlive(dto.CdKaisya, dto.CdTenpo, dto.CdCstmr, dto.CdVcl, dto.DtYoyaku, dto.TmYotei);

            if (aliveSameReserveFlg)
            {
                message = Message[Msg.MSG10101003];
            }

            return Content(JsonConvert.SerializeObject(new { AliveSameReserveFlg = aliveSameReserveFlg, Message = message }), "application/json");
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

        #endregion
    }
}
