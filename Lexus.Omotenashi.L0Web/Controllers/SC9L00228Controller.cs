using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// 予約登録コントローラ
    /// </summary>
    public class SC9L00228Controller : BaseController<SC9L00228Model>
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00228Controller()
            : base(new SC9L00228Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L00228";

        /// <summary>
        /// 同一時刻予約登録エラーメッセージID
        /// </summary>
        private const string ErrMsgId_SameTime = "MSG00228002";

        /// <summary>
        /// 共通メッセージパラメータ
        /// </summary>
        private const string CarWashPara = "洗車予約";
        #endregion

        #region 公開関数

        /// <summary>
        /// 予約登録画面 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var watch = Stopwatch.StartNew();

                Model.CdKaisya = UserInfo.CdKaisya;
                Model.CdTenpo = UserInfo.CdSyozoTen;
                Model.CdCstmr = GetId("CdCstmr");
                Model.CdVcl = GetId("CdVcl");
                Model.CdYoyaku = GetId("CdYoyaku");
                Model.CdRtt = GetId("CdRtt");
                Model.ChipNo = GetId("ChipNo");
                Model.FgCallResave = "0";
                // メッセージマスタからメッセージを取得
                Model.LimitMessage = Message[Msg.MSG00230002];

                if (!string.IsNullOrEmpty(Request["FgCallResave"]))
                {
                    Model.FgCallResave = Request["FgCallResave"];
                }

                Log.Info(string.Format("Begin. CdCstmr:{0}, CdVcl:{1}, CdYoyaku:{2}, CdRtt:{3}, ChipNo:{4}",
                    Model.CdCstmr, Model.CdVcl, Model.CdYoyaku, Model.CdRtt, Model.ChipNo));

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(
                    GetNullableId(Model.CdYoyaku),
                    GetNullableId(Model.CdRtt),
                    GetNullableId(Model.CdVcl),
                    GetNullableId(Model.CdCstmr),
                    Model.CdTenpo, "1");
                // 来店目的
                this.Model.MokutekiMasterList =
                    l0Context.PurposeService.GetMokutekiMasterList(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                //メッセージ情報取得
                this.Model.MSG00228004 = Message[Msg.MSG00228004];

                Log.Info(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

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
        /// リクエストの各種IDを数値で取得します。
        /// </summary>
        /// <param name="name">パラメータ名</param>
        /// <returns></returns>
        private decimal GetId(string name)
        {
            if (!string.IsNullOrEmpty(Request[name]))
            {
                return decimal.Parse(Request[name]);
            }
            return 0;
        }

        /// <summary>
        /// IDが0の場合はnullとして扱う
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private decimal? GetNullableId(decimal id)
        {
            if (id == 0)
            {
                return null;
            }
            else
            {
                return id;
            }
        }

        /// <summary>
        /// データを読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="yoyakuId">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public ActionResult LoadAll(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, decimal yoyakuId, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuId:{4}, rttCd:{5}",
                kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuId, rttCd));

            // サービスコンテキスト
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

            // データ取得
            var model = new SC9L00228Model();

            if (yoyakuId != 0)
            {
                // 予約時間取得
                model.DtYoyaku = l0Context.PurposeService.GetDtYoyaku(yoyakuId);
                model.TmYotei = l0Context.PurposeService.GetTmYotei(yoyakuId);
                model.OldDtYoyaku = model.DtYoyaku;
                model.OldTmYotei = model.TmYotei;
            }

            model.MokutekiMasterList = l0Context.PurposeService.GetMokutekiMasterList(kaisyaCd, tenpoCd);
            model.OtherMokutekiMasterList = l0Context.PurposeService.GetOtherMokutekiMasterList(kaisyaCd, tenpoCd);
            model.TimeInterval = l0Context.PurposeService.GetTimeInterval(kaisyaCd, tenpoCd);
            model.PurposeList = l0Context.PurposeService.GetPurposeList(yoyakuId, rttCd);
            model.WashWaitTime = l0Context.VehicleWash.GetWashWaitTime(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
            model.GoyomeiList = l0Context.GoyomeiService.LoadGoyomeiList(yoyakuId, rttCd, kaisyaCd, tenpoCd, cstmrCd, vclCd, model.DtYoyaku, model.TmYotei, 1, 1);
            model.TransferOfList = l0Context.TransferOfService.LoadTransferOfList(kaisyaCd, tenpoCd, cstmrCd, vclCd, DateTime.Now.ToString("yyyyMMdd"), rttCd, 1, cdYoyaku: yoyakuId, cdRtt: rttCd);
            model.CautionList = l0Context.CautionService.LoadCautionList(kaisyaCd, tenpoCd, vclCd, cstmrCd, 1);
            model.CatNameList = l0Context.SyameiService.GetSyamei(kaisyaCd, tenpoCd);

            model.TestCarList = l0Context.FacilityReservationService.GetFacilityList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive, model.DtYoyaku);
            model.DeliveryCarRoomList = l0Context.FacilityReservationService.GetFacilityList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery, model.DtYoyaku);
            model.LoungeList = l0Context.FacilityReservationService.GetFacilityList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge, model.DtYoyaku);
            model.TestCarReservationList = l0Context.FacilityReservationService.GetFacilityOtherReservationList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive, yoyakuId, model.DtYoyaku, rttCd);
            model.DeliveryCarRoomReservationList = l0Context.FacilityReservationService.GetFacilityOtherReservationList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery, yoyakuId, model.DtYoyaku, rttCd);
            model.LoungeReservationList = l0Context.FacilityReservationService.GetFacilityOtherReservationList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge, yoyakuId, model.DtYoyaku, rttCd);

            // お好み取得
            model.Okonomi = l0Context.SC9L00243Service.GetOkonomiJoho(cstmrCd);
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
        /// 配下のパーシャルのサービスを呼び出し、予約登録画面の入力内容を保存する
        /// </summary>
        /// <returns>正常終了時は"OK"</returns>
        public object CommitAll()
        {
            string jsonStr = string.Empty;
            string msgKino = string.Empty;

            try
            {
                var watch = Stopwatch.StartNew();
                jsonStr = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var model = JsonConvert.DeserializeObject<SC9L00228Model>(jsonStr);
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuId:{4}, rttCd:{5}, chipNo:{6}",
                    model.CdKaisya, model.CdTenpo, model.CdCstmr, model.CdVcl, model.CdYoyaku, model.CdRtt, model.ChipNo));

                // エラーメッセージに表示する機能名を判定
                if (model.CdRtt == 0)
                {
                    msgKino = "予約情報";
                }
                else
                {
                    msgKino = "来店目的";
                }

                //チェックを外出ししたため、不要
                //if (Encoding.GetEncoding("Shift_JIS").GetByteCount(model.Okonomi) > 250)
                //{
                //    return Json(new { ResultCode = "NG", Message = Message[Msg.MSG00243001] });
                //}
                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                this.Context.Start();

                //チェックを外出ししたため、不要
                //// 入力チェック
                //Boolean newFlg = true;
                //foreach (PurposeModel purpose in model.PurposeList)
                //{
                //    if (purpose.CdYoyaku != 0)
                //    {
                //        // 予約IDが振られていたら更新
                //        newFlg = false;
                //    }
                //}

                //if (newFlg)
                //{
                //    // 新設のみ
                //    bool alive = l0Context.PurposeService.CheckAlive(UserInfo.CdKaisya, UserInfo.CdSyozoTen, model.CdCstmr,
                //        model.CdVcl, model.PurposeList[0].DdRaiten, model.PurposeList[0].TmRaiten);
                //    if (alive)
                //    {
                //        throw new ApplicationException(ErrMsgId_SameTime);
                //    }
                //}

                // 腹持ちDB更新処理を呼出
                bool updResult = l0Context.PurposeService.Ai21ImportDBUpdate(model.CdKaisya, model.CdCstmr);
                if (!updResult)
                {
                    Log.Error("登録失敗データ:" + jsonStr);
                    return Json(new { ResultCode = "NG", Message = "予約登録に失敗しました。<br>再度操作してください。" });
                }

                // 排他チェック
                if (model.CdRtt != 0)
                {
                    if (!l0Context.ReceptionService.CheckWelcomeExclusiveControl(model.CdRtt))
                    {
                        Log.Trace(string.Format("登録排他エラー cdRtt:{0}", model.CdRtt));
                        return Json(new { ResultCode = "HAITA", Message = Message[Msg.MSG00228003] });
                    }
                }

                // データ登録
                var updateResultDto = l0Context.PurposeService.UpdatePurposeList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, model.CdCstmr, model.CdVcl, model.CdRtt, model.CdYoyaku, model.PurposeList);

                if (model.PurposeList != null)
                {
                    model.GoyomeiList.CdYoyaku = updateResultDto.CdYoyaku != 0 ? updateResultDto.CdYoyaku : model.CdYoyaku;
                    if (model.CdYoyaku == 0 && model.CdRtt != 0)
                    {
                        model.GoyomeiList.CdYoyaku = 0;
                    }
                    model.GoyomeiList.DtYoyaku = model.PurposeList[0].DdRaiten;
                    model.GoyomeiList.TmYotei = model.PurposeList[0].TmRaiten;
                }
                if (!"1".Equals(model.FgCallResave))
                {
                    // 予約からの呼び出し以外は、予約IDを0にする
                    model.GoyomeiList.CdYoyaku = 0;
                }
                l0Context.GoyomeiService.CommitGoyomeiList(model.GoyomeiList, model.FgCallResave);
                l0Context.GoyomeiService.DeleteOverlappingGoyomei(UserInfo.CdKaisya, UserInfo.CdSyozoTen, model.CdCstmr, model.CdVcl, model.PurposeList[0].DdRaiten, model.PurposeList[0].TmRaiten);
                l0Context.GoyomeiService.UpdateGoyomeiAggregation(model.PurposeList[0].CdKaisya, model.PurposeList[0].CdTenpo, model.CdYoyaku);
                model.TransferOfList.CdRtt = model.CdRtt;

                if (model.CdRtt == 0)
                {
                    // 来店通知ID=0の場合(予約確認画面からの呼び出し) 
                    // 車両、顧客、予約時間から新代表予約IDを取得
                    model.TransferOfList.CdYoyaku = l0Context.ReservationService.GetRepresentYoyakuId(UserInfo.CdKaisya, UserInfo.CdSyozoTen, model.CdVcl, model.CdCstmr, model.PurposeList[0].DdRaiten, model.PurposeList[0].TmRaiten);
                }
                else
                {
                    // 来店通知ID<>0の場合(予約確認画面以外からの呼び出し)
                    // 来店通知IDから新代表予約IDを取得
                    model.TransferOfList.CdYoyaku = l0Context.NotifyVisitInfomationService.GetRepresentYoyakuCdFromRttCd(model.CdRtt);
                }

                l0Context.TransferOfService.CommitTransferOfList(model.TransferOfList);
                l0Context.CautionService.CommitCautionList(model.CautionList);

                // お好み更新
                l0Context.SC9L00243Service.UpdateOkonomiJoho(model.CdCstmr, model.Okonomi);

                this.Context.Success();

                // PUSH通知
                // 受付完了時の外出通知
                if (updateResultDto.IsPushOutput)
                {
                    // 外出エリア移動API呼び出し
                    CommonParameter cp = new CommonParameter("SC9L00228")
                    {
                        cdKaisya = UserInfo.CdKaisya,
                        cdTenpo = UserInfo.CdSyozoTen
                    };

                    var ret = l0Context.VisitorService.SetOutArea(cp, model.CdRtt, model.ChipNo);

                    // APIの実行結果が0:成功の場合
                    if (ret.Result == 0)
                    {
                        Dictionary<string, string> param = new Dictionary<string, string>();
                        param["kaisyaCd"] = UserInfo.CdKaisya;
                        param["tenpoCd"] = UserInfo.CdSyozoTen;
                        param["rttCd"] = ret.RttCd.ToString();
                        param["ChipNo"] = ret.ChipNo.ToString();
                        param["movePrevTenpoFloor"] = ret.prevTFloorCd;
                        param["moveNextTenpoFloor"] = ret.nextTFloorCd;
                        param["movePrevTenpoArea"] = ret.prevTAreaCd;
                        param["moveNextTenpoArea"] = ret.nextTAreaCd;
                        param["tableNo"] = null;

                        // 顧客情報更新通知
                        l0Context.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "4030", param);
                    }
                }

                // 目的が変更されたらPUSH通知を行う
                if (updateResultDto.IsPushPurposeChange)
                {
                    if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(updateResultDto.CdUkest))
                    {
                        // 受付完了時
                        // 店内管理更新
                        Dictionary<string, string> pushParams = new Dictionary<string, string>();
                        pushParams.Add("kaisyaCd", UserInfo.CdKaisya);
                        pushParams.Add("tenpoCd", UserInfo.CdSyozoTen);
                        pushParams.Add("rttCd", model.CdRtt.ToString());
                        pushParams.Add("vclId", model.CdVcl.ToString());

                        l0Context.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "2040", pushParams);

                        //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する 4260
                        l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, model.CdRtt, false);

                        // 洗車ボード：3300
                        // パラメータ作成
                        Dictionary<string, string> param = new Dictionary<string, string>();
                        param.Add("TUTI", model.CdRtt.ToString());
                        l0Context.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "3300", param);
                    }
                    //else
                    //{
                    // 受付完了前
                    // 管理モニター更新（あんどん＋チップ）
                    l0Context.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "2210");
                    //}
                }

                // ReservationBoardへのPush
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FuncId, this.UserInfo.CdHanbaiten);
                l0ServiceContext.SendNotifyUpdateReservationInfo.Update(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen);

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return Json(new { ResultCode = "OK", Message = string.Empty });
            }
            catch (ApplicationException aex)
            {
                //おもてなし-972,978 a.yoneda 2018/11/22 ST
                Log.Info(aex);
                Log.Info("登録失敗データ:" + jsonStr);
                //Log.Error(aex);
                //Log.Error("登録失敗データ:" + jsonStr);
                //おもてなし-972,978 a.yoneda 2018/11/22 ED
                string msg = WebUtil.GetErrorMessage(1, msgKino, string.Empty);

                //おもてなし-972,978 a.yoneda 2018/11/22 ST
                if (PurposeService.MSG_ID_FAILED_WASH_PLAN_LINK.Equals(aex.Message))
                //if (PurposeService.MSG_ID_FAILED_WASH_PLAN_LINK.Equals(msg))
                {
                    msg = Message[Msg.MSG00228001];
                }
                else if (ErrMsgId_SameTime.Equals(aex.Message))
                //else if (ErrMsgId_SameTime.Equals(msg))
                {
                    msg = Message[Msg.MSG00228002];
                }
                //おもてなし-972,978 a.yoneda 2018/11/22 ED

                this.Context.Abort();
                return Json(new { ResultCode = "NG", Message = msg });
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                Log.Error("登録失敗データ:" + jsonStr);

                return Json(new { ResultCode = "NG", Message = WebUtil.GetErrorMessage(1, msgKino, string.Empty) });
            }
        }

        /// <summary>
        /// 洗車予約を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public object GetCarWashReservation(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));

            try
            {
                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                l0Context.Start();
                // 排他チェック
                if (!l0Context.ReceptionService.CheckWelcomeExclusiveControl(rttCd))
                {
                    Log.Trace(string.Format("洗車予約取得排他エラー cdRtt:{0}", rttCd));
                    return Json(new { ResultCode = "HAITA", Message = Message[Msg.MSG00228003] });
                }
                l0Context.PurposeService.UpdateCarWashInfo(kaisyaCd, tenpoCd, rttCd);
                l0Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
                return Json(new { ResultCode = "OK", Message = string.Empty });
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                Log.Error(string.Format("洗車予約取得エラー:kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));
                return Json(new { ResultCode = "NG", Message = WebUtil.GetErrorMessage(1, CarWashPara, string.Empty) });
            }
        }

        /// <summary>
        /// 洗車予約をキャンセルします。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public object CancelCarWashReservation(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));

            try
            {
                L0ServiceContext l0Context = new L0ServiceContext("SC9L00228", this.Context);
                l0Context.Start();
                var ret = l0Context.PurposeService.CancelCarWashInfo(kaisyaCd, tenpoCd, rttCd);

                string resultCode = string.Empty;
                string msg = string.Empty;

                if ("OK".Equals(ret))
                {
                    resultCode = "OK";
                    l0Context.Success();
                }
                else
                {
                    resultCode = "NG";
                    if (PurposeService.MSG_ID_FAILED_WASH_PLAN_LINK.Equals(ret))
                    {
                        Log.Error(string.Format("洗車予約キャンセルエラー:kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));
                        msg = Message[Msg.MSG00228001];
                    }
                    else if ("HAITA".Equals(ret))
                    {
                        resultCode = "HAITA";
                        // おもてなし-1193 sh.ka 2019/07/25 START
                        //Log.Error(string.Format("洗車予約キャンセル排他エラー:kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));
                        Log.Info(string.Format("洗車予約キャンセル排他制御(お出迎え中のため中断):kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));
                        // おもてなし-1193 sh.ka 2019/07/25 END
                        msg = Message[Msg.MSG00228003];
                    }
                    else
                    {
                        msg = WebUtil.GetErrorMessage(2, CarWashPara, string.Empty);
                    }
                    l0Context.Abort();
                }

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
                return Json(new { ResultCode = resultCode, Message = msg });
            }
            catch (ApplicationException aex)
            {
                Log.Error(aex);
                Log.Error(string.Format("洗車予約キャンセルエラー:kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));
                string msg = aex.Message;
                if (PurposeService.MSG_ID_FAILED_WASH_PLAN_LINK.Equals(msg))
                {
                    msg = Message[Msg.MSG00228001];
                }
                else
                {
                    msg = WebUtil.GetErrorMessage(2, CarWashPara, string.Empty);
                }
                this.Context.Abort();
                return Json(new { ResultCode = "NG", Message = msg });
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                Log.Error(string.Format("洗車予約キャンセルエラー:kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));
                return Json(new { ResultCode = "NG", Message = WebUtil.GetErrorMessage(2, CarWashPara, string.Empty) });
            }
        }

        /// <summary>
        /// 指定された日付けの施設予約情報を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuId">予約ID</param>
        /// <param name="date">取得日</param>
        /// <param name="mokutekiCd">取得対象の来店目的コード。未入力時は全種別のデータを取得。</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public ActionResult GetFacilityReservation(string kaisyaCd, string tenpoCd, decimal yoyakuId, string date, string mokutekiCd, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, yoyakuId:{2}, date:{3}, mokutekiCd:{4}",
                kaisyaCd, tenpoCd, yoyakuId, date, mokutekiCd));

            // サービスコンテキスト
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

            // データ取得
            var model = new SC9L00228Model();

            // 試乗車予約情報取得
            if (string.IsNullOrEmpty(mokutekiCd) || mokutekiCd == L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive)
            {
                model.TestCarList = l0Context.FacilityReservationService.GetFacilityList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive, date);
                model.TestCarReservationList = l0Context.FacilityReservationService.GetFacilityOtherReservationList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive, yoyakuId, date, rttCd);
            }

            // 納車予約情報取得
            if (string.IsNullOrEmpty(mokutekiCd) || mokutekiCd == L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery)
            {
                model.DeliveryCarRoomList = l0Context.FacilityReservationService.GetFacilityList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery, date);
                model.DeliveryCarRoomReservationList = l0Context.FacilityReservationService.GetFacilityOtherReservationList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery, yoyakuId, date, rttCd);
            }

            // ラウンジ予約情報取得
            if (string.IsNullOrEmpty(mokutekiCd) || mokutekiCd == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge)
            {
                model.LoungeList = l0Context.FacilityReservationService.GetFacilityList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge, date);
                model.LoungeReservationList = l0Context.FacilityReservationService.GetFacilityOtherReservationList(kaisyaCd, tenpoCd, L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge, yoyakuId, date, rttCd);
            }

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 指定した施設の予約が重複しているか確認します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuId">予約ID</param>
        /// <param name="mokutekiCd">来店目的分類</param>
        /// <param name="FacilityId">施設コード</param>
        /// <param name="kaisiDd">利用開始日</param>
        /// <param name="kaisiTm">利用開始時刻</param>
        /// <param name="syuryoDd">利用終了日</param>
        /// <param name="syuryoTm">利用終了時刻</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public object CheckFacilityReservation(string kaisyaCd, string tenpoCd, decimal yoyakuId, string mokutekiCd, decimal facilityId, string kaisiDd, string kaisiTm, string syuryoDd, string syuryoTm, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. yoyakuId:{0}, mokutekiCd:{1}", yoyakuId, mokutekiCd));
            try
            {
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
                FacilityReservationModel model = new FacilityReservationModel();
                model.YoyakuId = yoyakuId;
                model.FacilityId = facilityId;
                model.DdKaisi = kaisiDd;
                model.TmKaisi = kaisiTm;
                model.DdSyuryo = syuryoDd;
                model.TmSyuryo = syuryoTm;
                return l0Context.FacilityReservationService.CheckFacilityReservation(kaisyaCd, tenpoCd, mokutekiCd, model, rttCd);
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// 同日同時刻に同一顧客車両の予約が存在するかチェック
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>同日同時刻の同一顧客予約有無</returns>
        public ActionResult CheckAlive()
        {
            string jsonStr = string.Empty;
            string msgKino = string.Empty;
            string resultCode = "OK";

            var watch = Stopwatch.StartNew();
            jsonStr = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
            var model = JsonConvert.DeserializeObject<SC9L00228Model>(jsonStr);
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuId:{4}, rttCd:{5}, chipNo:{6}",
                model.CdKaisya, model.CdTenpo, model.CdCstmr, model.CdVcl, model.CdYoyaku, model.CdRtt, model.ChipNo));

            // エラーメッセージに表示する機能名を判定
            if (model.CdRtt == 0)
            {
                msgKino = "予約情報";
            }
            else
            {
                msgKino = "来店目的";
            }
            string msg = WebUtil.GetErrorMessage(1, msgKino, string.Empty);

            if (Encoding.GetEncoding("Shift_JIS").GetByteCount(model.Okonomi) > 250)
            {
                return Json(new { ResultCode = "NG", Message = Message[Msg.MSG00243001] });
            }
            // サービスコンテキスト
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

            this.Context.Start();

            // 入力チェック
            Boolean newFlg = true;
            foreach (PurposeModel purpose in model.PurposeList)
            {
                if (purpose.CdYoyaku != 0)
                {
                    // 予約IDが振られていたら更新
                    newFlg = false;
                }
            }

            bool alive = false;

            if (newFlg)
            {
                alive = l0Context.PurposeService.CheckAlive(UserInfo.CdKaisya, UserInfo.CdSyozoTen, model.CdCstmr,
                    model.CdVcl, model.PurposeList[0].DdRaiten, model.PurposeList[0].TmRaiten);
                if (alive)
                {
                    resultCode = "NEW";
                    msg = Message[Msg.MSG00228002];
                }
            }
            else
            {
                string dtYoyaku = l0Context.PurposeService.GetDtYoyaku(model.CdYoyaku);
                string tmYotei = l0Context.PurposeService.GetTmYotei(model.CdYoyaku);

                //予約時間の変更があるかどうかチェック
                if (dtYoyaku != model.PurposeList[0].DdRaiten || tmYotei != model.PurposeList[0].TmRaiten)
                {
                    alive = l0Context.PurposeService.CheckAlive(UserInfo.CdKaisya, UserInfo.CdSyozoTen, model.CdCstmr,
                    model.CdVcl, model.PurposeList[0].DdRaiten, model.PurposeList[0].TmRaiten);

                    if (alive)
                    {
                        resultCode = "SAME";
                        msg = Message[Msg.MSG00228005];
                    }
                }
            }

            return Content(JsonConvert.SerializeObject(new { AliveSameReserveFlg = alive, ResultCode = resultCode, Message = msg }), "application/json");
        }

        /// <summary>
        /// 重要メモを読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns></returns>
        public ActionResult LoadZyuyoMemo(string kaisyaCd, string tenpoCd, decimal cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}", kaisyaCd, tenpoCd, cstmrCd));

            // サービスコンテキスト
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

            // データ取得
            var model = new SC9L00228Model();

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
    }
}
