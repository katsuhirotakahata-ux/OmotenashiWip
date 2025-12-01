using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Web.Mvc;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    /// <summary>
    /// 来店詳細コントローラ
    /// </summary>
    public class SC9L00243Controller : BaseController<SC9L00243Model>
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00243Controller()
            : base(new SC9L00243Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L00243";

        /// <summary>
        /// 業務ブロックコード
        /// </summary>
        private const string CD_GMBLOCK_L0 = "L00";

        /// <summary>
        /// 設定値コード
        /// </summary>
        private const string CD_SETTING_TEICYA_MAX_ROW = "0009";

        /// <summary>
        /// 編集モード
        /// </summary>
        private const string MODE_EDIT = "2";

        /// <summary>
        /// 参照モード
        /// </summary>
        private const string MODE_VIEW = "1";

        /// <summary>
        /// 削除フラグ
        /// </summary>
        private const string DEL_FLG = "1";

        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 排他エラー
            /// </summary>
            public static readonly string ExclusiveError = "7000";

        }

        #endregion

        #region 公開関数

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
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdHanbaiten + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                // パラメータ取得
                this.Model.CdRtt = GetId("rttId");
                this.Model.ChipNo = GetId("chipNo");
                decimal cstmrCd = GetId("cstmrCd");
                this.Model.BackUrl = Request["backUrl"];
                this.Model.ModeM = Request["modeM"];
                this.Model.ModeD = Request["modeD"];
                this.Model.ModeG = Request["modeG"];
                this.Model.ModeT = Request["modeT"];
                this.Model.ModeR = Request["modeR"];
                this.Model.ModeC = Request["modeC"];

                // ユーザ情報(呈茶実績呼出用)
                this.Model.CdKaisya = UserInfo.CdKaisya;
                this.Model.CdTenpo = UserInfo.CdSyozoTen;

                // メッセージマスタからメッセージを取得
                Model.LimitMessage = Message[Msg.MSG00230002];

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);

                // 詳細共通ヘッダー作成処理
                this.Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(null, this.Model.CdRtt, null, cstmrCd, UserInfo.CdSyozoTen, "1");
                this.Model.CstmrCd = this.Model.DetailCommonHeader.CdCstmr;
                this.Model.VclCd = this.Model.DetailCommonHeader.CdVcl;

                // 予約情報取得
                this.Model.Reservation = l0Context.SC9L00243Service.GetReservationInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, this.Model.CdRtt);

                // 設定値マスタから洗車管理区分取得
                this.Model.Reservation.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                    L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                    L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);

                // 設定値マスタから作業進捗管理区分取得
                this.Model.Reservation.KbWorkProgressManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                    L0Constant.TVWL003MConst.L0.WorkProgressManageKbn.CdSetting,
                    L0Constant.TVWL003MConst.L0.WorkProgressManageKbn.Off);

                DeleteCarWashFromWorkSequence();

                this.Model.Reservation.ModeM = this.Model.ModeM;

                // 来店者情報取得
                this.Model.Comstore = new SC9L00243Comstore();
                this.Model.Comstore.FaceList = l0Context.FaceAuthenticationService.GetLinkedFaceInfoList(this.Model.CdRtt);
                this.Model.Comstore.ModeD = this.Model.ModeD;

                // 呈茶情報取得
                this.Model.Teicya = new SC9L00243Teicya();
                // お好み取得
                this.Model.Teicya.Okonomi = l0Context.SC9L00243Service.GetOkonomiJoho(this.Model.CstmrCd);
                this.Model.Teicya.ModeC = this.Model.ModeC;

                // 呈茶実績リスト取得

                // 呈茶実績の最大出力行数を設定値マスタから取得
                SettingMasterModel setting = l0Context.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, CD_GMBLOCK_L0, CD_SETTING_TEICYA_MAX_ROW);
                int maxRow = 0;
                if (setting != null)
                {
                    int.TryParse(setting.SettingValue, out maxRow);
                }

                this.Model.Teicya.TeicyaList = l0Context.TeicyaService.GetTeicyaActual(UserInfo.CdKaisya, UserInfo.CdSyozoTen, this.Model.CdRtt, this.Model.ChipNo, maxRow);

                // 呈茶実績リストをClientで利用するためJsonで保存
                this.Model.InitTeicyaJsonData = JsonConvert.SerializeObject(this.Model.Teicya.TeicyaList);

                // 画面でやり取りするJsonを初期状態で作成する
                SC9L00243JsonData jsonData = new SC9L00243JsonData();
                jsonData.RttId = this.Model.CdRtt;
                jsonData.KyakuList = new List<SC9L00243KyakuData>();
                int tureCnt = 1; // お連れ様人数
                foreach (FaceChipData faceChipData in this.Model.Comstore.FaceList)
                {
                    SC9L00243KyakuData kyaku = new SC9L00243KyakuData();
                    kyaku.KaoTutiId = faceChipData.CdKaotuti;
                    kyaku.KokyakuId = faceChipData.CdCstmr;
                    kyaku.ZokugaraKb = faceChipData.KbZokugara;
                    if (faceChipData.KbZokugara == "0")
                    {
                        kyaku.ZokugaraMj = "ご本人様";
                    }
                    else if (faceChipData.KbZokugara == "9")
                    {
                        kyaku.ZokugaraMj = "お連れ様" + tureCnt++;
                    }
                    kyaku.KaoPath = faceChipData.MjSkaoimg;
                    kyaku.DrinkCdList = new string[] { "" };
                    kyaku.DrinkNameList = new string[] { "" };
                    kyaku.TFuyoFlag = string.Empty;

                    jsonData.KyakuList.Add(kyaku);
                }

                this.Model.InitJsonData = JsonConvert.SerializeObject(jsonData);

                var msgMSG00243002 = Message[Msg.MSG00243002];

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
        /// 登録処理
        /// </summary>
        /// <returns>正常終了時は"OK"</returns>
        [HttpPost]
        public ActionResult Commit()
        {
            string resultCode = "9999";
            string message = string.Empty;

            string jsonStr = string.Empty;

            try
            {
                var watch = Stopwatch.StartNew();
                jsonStr = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var data = JsonConvert.DeserializeObject<SC9L00243Model>(jsonStr);

                if (Encoding.GetEncoding("Shift_JIS").GetByteCount(data.Teicya.Okonomi) > 250)
                {
                    return Json(new { ResultCode = "9999", Message = Message[Msg.MSG00243001] });
                }

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);

                if (!l0Context.ReceptionService.CheckWelcomeExclusiveControl(data.Json.RttId))
                {
                    Log.Trace(string.Format("登録排他エラー cdRtt:{0}", data.Json.RttId));
                    return Json(new { ResultCode = "HAITA", Message = Message[Msg.MSG00228003] });
                }

                // トランザクション開始
                this.Context.Start();

                // 未採番の顧客IDを採番
                data.Json.KyakuList.ForEach(kyaku => kyaku.KokyakuId = GetCdCstmr(l0Context, kyaku));

                // 来店者情報
                VisitNoticeLinkedFaceData faceData = new VisitNoticeLinkedFaceData();
                faceData.CdRtt = data.Json.RttId;
                List<FaceChipData> faceChipDataList = new List<FaceChipData>();

                foreach (SC9L00243KyakuData kyaku in data.Json.KyakuList)
                {
                    // 来店者情報
                    FaceChipData faceChipData = new FaceChipData()
                    {
                        CdCstmr = kyaku.KokyakuId,
                        CdKaotuti = kyaku.KaoTutiId,
                        KbZokugara = kyaku.ZokugaraKb
                    };

                    faceChipDataList.Add(faceChipData);

                }

                // 来店者情報登録
                faceData.FaceChipList = faceChipDataList;
                // おもてなし-1094 sh.ka 2019/08/22 START
                string ret = l0Context.FaceAuthenticationService.UpdateLinkedFaceInfo(faceData);
                if (ret.Equals(ResultCode.ExclusiveError))
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();
                    resultCode = ResultCode.ExclusiveError;

                    // 排他エラー(顔排他エラー)
                    message = Message[Msg.MSG00243002];

                    return Json(new { ResultCode = resultCode, Message = message });
                }
                // おもてなし-1094 sh.ka 2019/08/22 END

                // 呈茶情報
                List<CustomerTeicyaInfo> customerTeicyaInfoList = new List<CustomerTeicyaInfo>();

                foreach (SC9L00243KyakuData kyaku in data.Json.KyakuList)
                {
                    // 呈茶情報
                    if (kyaku.DrinkCdList != null && kyaku.DrinkCdList.Length > 0 && !string.IsNullOrEmpty(kyaku.DrinkCdList[0]))
                    {
                        int drinkIndex = 0;

                        CustomerTeicyaInfo customerTeicyaInfo = new CustomerTeicyaInfo()
                        {
                            CstmrCd = kyaku.KokyakuId,
                            DrinkId = kyaku.DrinkCdList[drinkIndex++],
                            DrinkId2 = GetDrink(kyaku.DrinkCdList, drinkIndex++),
                            HuyoKbn = kyaku.TFuyoFlag
                        };
                        customerTeicyaInfoList.Add(customerTeicyaInfo);
                    }
                }

                // 再呈茶通知実施フラグの作成
                bool IsAlert = IsRePresentationAlertFlag(customerTeicyaInfoList.Count, data.CdRtt, UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                // 呈茶実績削除
                CommonParameter cp = new CommonParameter(FUNC_ID)
                {
                    cdKaisya = UserInfo.CdKaisya,
                    cdTenpo = UserInfo.CdSyozoTen
                };

                if (DEL_FLG.Equals(data.Teicya.TeicyaDelFlg))
                {
                    // 削除処理呼出
                    l0Context.TeicyaService.DeleteJisseki(cp, data.Json.RttId);
                }

                // 呈茶実績登録
                if (customerTeicyaInfoList.Count > 0)
                {
                    ServingResultInfo servingResultInfo = new ServingResultInfo()
                    {
                        RttCd = data.Json.RttId,
                        RchipNo = data.ChipNo,
                        TAreaCd = string.Empty,
                        TableNo = string.Empty,
                        CustomerTeicyaInfoArray = customerTeicyaInfoList.ToArray()
                    };

                    l0Context.TeicyaService.SetJisseki(cp, servingResultInfo);
                }

                // お好み更新
                l0Context.SC9L00243Service.UpdateOkonomiJoho(data.CstmrCd, data.Teicya.Okonomi);

                if (data.GoyomeiList != null)
                {
                    data.GoyomeiList.DtYoyaku = l0Context.PurposeService.GetDtYoyaku(data.GoyomeiList.CdYoyaku);
                    data.GoyomeiList.TmYotei = l0Context.PurposeService.GetTmYotei(data.GoyomeiList.CdYoyaku);
                }
                string goyomeiResult = l0Context.GoyomeiService.CommitGoyomeiList(data.GoyomeiList);

                // ご用命リストの登録に失敗した場合、処理を中断
                if ("OK" != goyomeiResult)
                {
                    this.Context.Abort();
                    resultCode = "9999";

                    // タイムアウトエラーが発生した場合とそれ以外とで
                    // ログレベルとメッセージを変える
                    if (DBUtil.IsTransactionTimeoutException(goyomeiResult))
                    {
                        Log.Info("来店詳細更新失敗データ:" + jsonStr);
                        message = Message[Msg.MSG00243003];
                    }
                    else
                    {
                        Log.Error("来店詳細更新失敗データ:" + jsonStr);
                        message = WebUtil.GetErrorMessage(2, "来店情報", string.Empty);
                    }
                    return Json(new { ResultCode = resultCode, Message = message });
                }

                data.TransferOfList.CdRtt = data.Json.RttId;
                // 来店通知IDから新代表予約IDを取得
                data.TransferOfList.CdYoyaku = l0Context.NotifyVisitInfomationService.GetRepresentYoyakuCdFromRttCd(data.Json.RttId);
                l0Context.TransferOfService.CommitTransferOfList(data.TransferOfList);
                string cautionResult = l0Context.CautionService.CommitCautionList(data.CautionList);

                // 留意事項の登録に失敗した場合、処理を中断
                if ("OK" != cautionResult)
                {
                    this.Context.Abort();
                    resultCode = "9999";

                    // タイムアウトエラーが発生した場合とそれ以外とで
                    // ログレベルとメッセージを変える
                    if (DBUtil.IsTransactionTimeoutException(cautionResult))
                    {
                        Log.Info("来店詳細更新失敗データ:" + jsonStr);
                        message = Message[Msg.MSG00243003];
                    }
                    else
                    {
                        Log.Error("来店詳細更新失敗データ:" + jsonStr);
                        message = WebUtil.GetErrorMessage(2, "来店情報", string.Empty);
                    }
                    return Json(new { ResultCode = resultCode, Message = message });
                }

                this.Context.Success();
                
                // PUSH送信
                Dictionary<string, string> pushParams = new Dictionary<string, string>();
                SendNotify("2150", UserInfo.CdKaisya, UserInfo.CdSyozoTen, pushParams);

                pushParams.Add("kaisyaCd", UserInfo.CdKaisya);
                pushParams.Add("tenpoCd", UserInfo.CdSyozoTen);
                pushParams.Add("rttCd", data.CdRtt.ToString());
                pushParams.Add("vclId", data.VclCd.ToString());

                SendNotify("4240", UserInfo.CdKaisya, UserInfo.CdSyozoTen, pushParams);

                // AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, data.CdRtt, false);

                // 再呈茶実績完了
                if (IsAlert == true)
                {
                     pushParams.Add("TUTI", data.CdRtt.ToString());
                     pushParams.Add("OTAIKBN", Common.Constant.L3Constant.API_CONST.KB_WORK_OTAI.WORKCOMP_WATCH);
                     pushParams.Add("CHIPNO", data.ChipNo.ToString());

                     SendNotify("4330", UserInfo.CdKaisya, UserInfo.CdSyozoTen, pushParams);
                 }
             
                // ReservationBoardへのPush
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                l0ServiceContext.SendNotifyUpdateReservationInfo.Update(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen);

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                resultCode = "OK";
                message = string.Empty;
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                // トランザクションのロックによるタイムアウトである場合、
                // ログ出力をINFOレベルにして専用のメッセージを設定する
                if (DBUtil.IsTransactionTimeoutException(ex))
                {
                    Log.Info(ex);
                    Log.Info("来店詳細更新失敗データ:" + jsonStr);
                    message = Message[Msg.MSG00243003];
                }
                else
                {
                    Log.Error(ex);
                    Log.Error("来店詳細更新失敗データ:" + jsonStr);
                    message = WebUtil.GetErrorMessage(2, "来店情報", string.Empty);
                }

                resultCode = "9999";
            }

            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 予約情報画面再描画処理
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public ActionResult ReloadReservation(decimal cdRtt)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("()");
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                // 予約情報取得
                this.Model.Reservation = l0Context.SC9L00243Service.GetReservationInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdRtt);

                // 設定値マスタから洗車管理区分取得
                this.Model.Reservation.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                    L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                    L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);

                // 設定値マスタから作業進捗管理区分取得
                this.Model.Reservation.KbWorkProgressManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                    L0Constant.TVWL003MConst.L0.WorkProgressManageKbn.CdSetting,
                    L0Constant.TVWL003MConst.L0.WorkProgressManageKbn.Off);

                DeleteCarWashFromWorkSequence();

                // 目的動作モード:編集モード
                this.Model.Reservation.ModeM = MODE_EDIT;

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return PartialView("_SC9L00243_Reservation", Model.Reservation);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// ヘッダー再描画処理
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public ActionResult ReloadHeader(decimal cdRtt, decimal cstmrCd)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("()");
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);

                // 詳細共通ヘッダー作成処理
                this.Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(null, cdRtt, null, cstmrCd, UserInfo.CdSyozoTen, "1");

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return PartialView("_OC9L00229", this.Model.DetailCommonHeader);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// お好み再描画処理
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns></returns>
        public ActionResult ReloadOkonomi(decimal cstmrCd)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("()");
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);

                // お好み取得
                string Okonomi = l0Context.SC9L00243Service.GetOkonomiJoho(cstmrCd);

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return Json(new { Okonomi = Okonomi });
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// データを読み込みます。
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="yoyakuId">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="modeG">ご用命動作モード（1:参照、2:編集）</param>
        /// <param name="modeT">申し送り作モード（1:参照、2:編集）</param>
        /// <param name="modeR">留意事項動作モード（1:参照、2:編集）</param>
        /// <returns>Jsonデータ</returns>
        public ActionResult LoadAll(decimal cstmrCd, decimal vclCd, decimal yoyakuId, decimal rttCd, string modeG, string modeT, string modeR)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cstmrCd:{0}, vclCd:{1}, yoyakuId:{2}, rttCd:{3}, modeG:{4}, modeT:{5}, modeR:{6}",
                cstmrCd, vclCd, yoyakuId, rttCd, modeG, modeT, modeR));

            // データ取得
            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);
            var model = new SC9L00243Model();
            string kaisyaCd = UserInfo.CdKaisya;
            string tenpoCd = UserInfo.CdSyozoTen;

            string dtYoyaku = l0Context.PurposeService.GetDtYoyaku(yoyakuId);
            string tmYotei = l0Context.PurposeService.GetTmYotei(yoyakuId);

            model.GoyomeiList = l0Context.GoyomeiService.LoadGoyomeiList(yoyakuId, rttCd, kaisyaCd, tenpoCd, cstmrCd, vclCd, dtYoyaku, tmYotei, (modeG == "2") ? 1 : 0);
            model.TransferOfList = l0Context.TransferOfService.LoadTransferOfList(kaisyaCd, tenpoCd, cstmrCd, vclCd, DateTime.Now.ToString("yyyyMMdd"), rttCd, (modeT == "2") ? 1 : 0, cdRtt: rttCd);
            model.CautionList = l0Context.CautionService.LoadCautionList(kaisyaCd, tenpoCd, vclCd, cstmrCd, (modeR == "2") ? 1 : 0);
            model.ZyuyoMemoModelList = new ZyuyoMemoListModel();
            model.ZyuyoMemoModelList.ZyuyoMemoModelList = l0Context.ZyuyoMemoService.GetZyuyoMemoList(kaisyaCd, cstmrCd);
            model.ZyuyoMemoModelList.EditMode = 1;
            model.JikiJRenkeiKbn = l0Context.ZyuyoMemoService.GetJikiJRenkeiKbn(kaisyaCd, tenpoCd, cstmrCd);
            model.JikiJErrorMessage = "";

            if (model.JikiJRenkeiKbn == "1")
            {
                model.ZyuyoMemoRecordJikiJUrl = l0Context.ZyuyoMemoService.GetZyuyoMemoRecordJikiJUrl(kaisyaCd, cstmrCd);

                if (String.IsNullOrEmpty(model.ZyuyoMemoRecordJikiJUrl))
                {
                    model.JikiJErrorMessage = l0Context.GetMessage.GetMessage(Msg.MSG00230001, kaisyaCd, tenpoCd);
                }
            }

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 再呈茶アラートフラグを作成する
        /// </summary>
        /// <param name="count">呈茶登録カウント</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaisyaCd">会社ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <returns>True/False</returns>
        public bool IsRePresentationAlertFlag(decimal count, decimal rttCd, string kaisyaCd, string tenpoCd)
        {
            // データ取得
            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
            // 来店者情報取得
            DataTable visitorInformation = l0Context.SC9L00243Service.GetVisitorInformation(rttCd, kaisyaCd, tenpoCd);
            // 再呈茶アラートフラグ(isAlert)
            bool isAlert = false;

            // 呈茶登録をしているか
            if (count <= 0)
            {
                // 処理終了
                return isAlert;
            }

            if (visitorInformation.Rows.Count > 0)
            {
                // 以下条件を満たす際にのみ再呈茶アラートフラグを作成する。
                if (visitorInformation.Rows[0]["TeaFlag"].ToString()    == Common.Constant.L3Constant.DB.KB_THUYO.UN_NECESSARY &&
                    visitorInformation.Rows[0]["FL_NTEICYA"].ToString() == Common.Constant.L3Constant.DB.FL_NTEICHA.DISP &&
                    visitorInformation.Rows[0]["FL_FTEICYA"].ToString() == Common.Constant.L3Constant.DB.FL_FTEICHA.COMP &&
                    visitorInformation.Rows[0]["KB_RCHIP"].ToString()   == Common.Constant.L3Constant.DB.KB_RCHIP.PARENT &&
                    visitorInformation.Rows[0]["KB_TSIJI"].ToString()   == Common.Constant.L3Constant.DB.KB_TSIJI.NONE)
                   
                {
                    isAlert = true;
                }else
                {
                   // 処理終了
                    return isAlert;
                }
            }

            // 再呈茶アラートフラグの値設定
            string dtNteicya = visitorInformation.Rows[0]["DT_NTEICYA"].ToString();
            SettingMasterModel settingData = l0Context.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "L03", "0016");
            if (visitorInformation.Rows.Count > 0 && dtNteicya != "" && settingData != null)
            {
                if (DateTime.Now > DateTime.Parse(dtNteicya).AddMinutes(int.Parse(settingData.SettingValue)))
                {
                    isAlert = true;
                }
                else
                {
                    // 「以下条件...」の際にisAlert = trueになっている可能性があるため。
                    isAlert = false;
                }
            }
            return isAlert;
        }

        /// <summary>
        /// 重要メモを読み込みます。
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>Jsonデータ</returns>
        public ActionResult LoadZyuyoMemo(decimal cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cstmrCd:{0}", cstmrCd));

            // データ取得
            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);
            var model = new SC9L00243Model();
            string kaisyaCd = UserInfo.CdKaisya;
            string tenpoCd = UserInfo.CdSyozoTen;

            model.ZyuyoMemoModelList = new ZyuyoMemoListModel();
            model.ZyuyoMemoModelList.ZyuyoMemoModelList = l0Context.ZyuyoMemoService.GetZyuyoMemoList(kaisyaCd, cstmrCd);
            model.ZyuyoMemoModelList.EditMode = 1;
            model.JikiJRenkeiKbn = l0Context.ZyuyoMemoService.GetJikiJRenkeiKbn(kaisyaCd, tenpoCd, cstmrCd);
            model.JikiJErrorMessage = "";

            if (model.JikiJRenkeiKbn == "1")
            {
                model.ZyuyoMemoRecordJikiJUrl = l0Context.ZyuyoMemoService.GetZyuyoMemoRecordJikiJUrl(kaisyaCd, cstmrCd);
                if (String.IsNullOrEmpty(model.ZyuyoMemoRecordJikiJUrl))
                {
                    model.JikiJErrorMessage = l0Context.GetMessage.GetMessage(Msg.MSG00230001, kaisyaCd, tenpoCd);
                }
            }

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// リクエストの各種IDを数値で取得します。
        /// </summary>
        /// <param name="name">パラメータ名</param>
        /// <returns></returns>
        private decimal GetId(string name)
        {
            decimal result = 0;
            if (decimal.TryParse(Request[name], out result))
            {
                return result;
            }
            return 0;
        }

        /// <summary>
        /// 通知送信処理
        /// </summary>
        private void SendNotify(string pushId, string KaisyaCd, string TenpoCd, Dictionary<string, string> param)
        {
            try
            {
                // 通知送信
                L0ServiceContext context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                context.GeneralPurposeNotification.Notify(KaisyaCd, TenpoCd, pushId, param);
                Log.Info(String.Format("Push Notify Send Complete (Id:" + pushId + ")"));
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("Push Notify Send Err pushId:{0}, FuncId:{1}, UserID:{2}, ErrMsg:{3}, StackTrace:{4}", pushId, FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
        }

        /// <summary>
        /// 呈茶を取得
        /// </summary>
        /// <param name="drinkCdList">呈茶配列</param>
        /// <param name="index">取得する呈茶のインデックス</param>
        /// <returns>指定されたインデックスの呈茶(存在しない場合はnull)</returns>
        private string GetDrink(string[] drinkCdList, int index)
        {
            if (drinkCdList.Length < index + 1)
            {
                return null;
            }

            if (string.IsNullOrEmpty(drinkCdList[index]))
            {
                return null;
            }

            return drinkCdList[index];
        }

        /// <summary>
        /// 顧客IDを取得する。採番済みの場合は設定値、未採番の場合は新規採番する。
        /// </summary>
        /// <param name="l0Context">コンテキスト</param>
        /// <param name="kyakuData">顧客データ</param>
        /// <returns>顧客ID</returns>
        private decimal GetCdCstmr(L0ServiceContext l0Context, SC9L00243KyakuData kyakuData)
        {
            if (kyakuData.KokyakuId != 0)
            {
                return kyakuData.KokyakuId;
            }
            else
            {
                return l0Context.OmotenashiKokyakuService.GetCdCstmr();
            }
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

        /// <summary>
        /// 作業進捗状況から洗車関連情報を削除する
        /// </summary>
        private void DeleteCarWashFromWorkSequence()
        {
            if (this.Model.Reservation == null || this.Model.Reservation.WorkSequence == null)
            {
                return;
            }

            if (L0Constant.TVWL003MConst.L0.WashManageKbn.ON.Equals(this.Model.Reservation.KbWashManage))
            {
                return;
            }

            // 洗車管理を実施しない場合は、「洗車」又は「拭上」工程を除外する
            foreach (var item in this.Model.Reservation.WorkSequence.workSequenceInfoList.ToArray())
            {
                // 工程名が「洗車無し」の場合は、無視する
                if (item.workSeqName == "洗車なし")
                {
                    continue;
                }

                if (item.workSeqName.IndexOf("洗車") >= 0 || item.workSeqName.IndexOf("拭上") >= 0)
                {
                    this.Model.Reservation.WorkSequence.workSequenceInfoList.Remove(item);
                }
            }

            return;
        }

        #endregion
    }
}
