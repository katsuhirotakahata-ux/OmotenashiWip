using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using Lexus.Omotenashi.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;
using Lexus.Omotenashi.L3Biz.Models.ScStaff;
using Lexus.Omotenashi.L3Biz.Service;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30332Controller : BaseController<SC9L30332Model>
    {

        private const string FUNC_ID = "SC9L30332";

        #region 定数
        /// <summary>
        /// エラーコード(戻り値)
        /// </summary>
        private const int RET_ERROR = -1;
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30332Controller()
            : base(new SC9L30332Model())
        {
        }
        #endregion

        #region ローカル変数/定数
        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter cp = null;
        private void SetCommonParam(string func)
        {
            cp = new CommonParameter(func, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
        }
        /// <summary>
        /// エラーコード
        /// </summary>
        private const int OTHER_ERROR = -1;     //その他エラー
        private const int DB_DUPLICATE = -2;    //データ重複エラー

        /// <summary>
        /// 外出エリア移動かの区分
        /// </summary>
        private const string VISITOR_MOVE_OUT_NONE = "0";
        private const string VISITOR_MOVE_OUT = "1";
        #endregion

        #region ローカルクラス
        #endregion

        /// <summary>
        /// 初期描画
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());


            // 設定値を取得する
            L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
            cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
            cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);

            //洗車管理機能有無の情報取得
            string washManage = this.cp.GetDbSettingVal(L3Constant.L00, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);
            // 初期パラメータ取得
            this.Model = this.Context.SC9L30332.GetInitParameter(this.cp, washManage);

            Model.hanbaitenCd = UserInfo.CdHanbaiten;        // 販売店コード
            Model.cdKaisya = cp.cdKaisya;        // 会社コード
            Model.cdTenpo = cp.cdTenpo;          // 店舗コード

            // 設定値を保持
            ViewBag.Setting0005 = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.AUTO_REFRESH_INTERVAL);

            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
            var data = l0Context.GetRiyouHanbaitenMasterService.GetConfigValue("MJ_COMMONSVNAME");
            this.Model.commonSvName = data["MJ_COMMONSVNAME"].ToString();

            Log.Trace(cp.TraceEnd());
            return View(this.Model);

        }

        #region お客様情報取得処理
        /// <summary>
        /// 全フロアのお客様情報を取得
        /// </summary>
        [HttpPost]
        public ActionResult GetAllCstmrInfo()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            // 設定値を取得する
            L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
            cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
            cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);

            // フロア毎のデータを渡す
            List<PartialFloor> ret = new List<PartialFloor>();

            try
            {
                // 全顧客情報を取得する
                List<SC9L30337Model> cstmr = Context.SC9L30332.GetAllCstmrInfo(cp);

                double dtea = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.TEA_WARNING));
                double ddelay = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.DELAY_WARNING));
                double dcomp = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.COMPLETE_WARNING));

                // フロアのリストを取得する
                for (int i = 0; i < cstmr.Count; i++)
                {

                    if ((ret.Where(o => o.cdTFloor == cstmr[i].FloorCode).ToList().Count) > 0)
                        continue;

                    // フロア追加
                    ret.Add(new PartialFloor()
                    {
                        cdTFloor = cstmr[i].FloorCode
                    });

                }

                // フロアに顧客情報を紐づける
                for (int i = 0; i < ret.Count; i++)
                {
                    List<SC9L30337Model> targetCstmr = cstmr.Where(o => o.FloorCode == ret[i].cdTFloor).ToList();
                    for (int j = 0; j < targetCstmr.Count; j++)
                    {
                        ret[i].chip.Add(targetCstmr[j]);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return PartialView("TFloor", new PartialFloorList() { tFloor = ret });
        }

        /// <summary>
        /// 各フロアのお客様情報を取得
        /// </summary>
        [HttpPost]
        public ActionResult GetTFloorCstmrInfo(string cdTFloor)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            // 設定値マスタを取得
            L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
            cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
            cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);

            List<PartialFloor> ret = new List<PartialFloor>();

            try
            {
                // 顧客情報取得
                List<SC9L30337Model> cstmr = Context.SC9L30332.GetTFloorCstmrInfo(cp, cdTFloor);

                // フロアコード登録
                PartialFloor data = new PartialFloor();
                data.cdTFloor = cdTFloor;
                for (int i = 0; i < cstmr.Count; i++)
                {
                    data.chip.Add(cstmr[i]);
                }
                ret.Add(data);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return PartialView("TFloor", new PartialFloorList() { tFloor = ret });
        }

        /// <summary>
        /// 来店毎のお客様情報を取得
        /// </summary>
        [HttpPost]
        public ActionResult GetRttCstmrInfo(decimal rttId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            List<PartialViewResult> ret = new List<PartialViewResult>();

            try
            {
                // 設定値を取得する
                L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
                cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
                cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);

                List<SC9L30337Model> cstmr = Context.SC9L30332.GetRttCstmrInfo(cp, rttId);
                for (int i = 0; i < cstmr.Count; i++)
                {
                    ret.Add(ConvertChip(cstmr[i]));
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// 来店毎のお客様情報を取得
        /// </summary>
        [HttpPost]
        public ActionResult GetRttCstmrInfoFloor(decimal rttId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            List<PartialFloor> ret = new List<PartialFloor>();

            try
            {
                // 設定値を取得する
                L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
                cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
                cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);

                List<SC9L30337Model> cstmr = Context.SC9L30332.GetRttCstmrInfo(cp, rttId);

                // フロアのリストを取得する
                for (int i = 0; i < cstmr.Count; i++)
                {

                    if ((ret.Where(o => o.cdTFloor == cstmr[i].FloorCode).ToList().Count) > 0)
                        continue;

                    // フロア追加
                    ret.Add(new PartialFloor()
                    {
                        cdTFloor = cstmr[i].FloorCode
                    });

                }

                // フロアに顧客情報を紐づける
                for (int i = 0; i < ret.Count; i++)
                {
                    List<SC9L30337Model> targetCstmr = cstmr.Where(o => o.FloorCode == ret[i].cdTFloor).ToList();
                    for (int j = 0; j < targetCstmr.Count; j++)
                    {
                        ret[i].chip.Add(targetCstmr[j]);
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return PartialView("TFloor", new PartialFloorList() { tFloor = ret });
        }

        /// <summary>
        /// チップ毎のお客様情報を取得
        /// </summary>
        [HttpPost]
        public ActionResult GetChipCstmrInfo(decimal rttId, decimal noChip)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            SC9L30337Model ret = new SC9L30337Model();

            try
            {
                // 設定値を取得する
                L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
                cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
                cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);

                ret = Context.SC9L30332.GetChipCstmrInfo(cp, rttId, noChip);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return Json(ConvertChip(ret));

        }

        /// <summary>
        /// チップをhtmlにコンバートする
        /// </summary>
        /// <param name="cstmr"></param>
        /// <returns></returns>
        private PartialViewResult ConvertChip(SC9L30337Model cstmr)
        {
            return PartialView("_SC9L30337", cstmr);
        }


        /// <summary>
        /// 同伴者の写真を取得する
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetCompanionData(decimal rttId, int chipNo)
        {
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            if (Request.IsAjaxRequest())
            {
                var model = new SC9L30337Model();
                model.Id = rttId;
                model.ChipNo = chipNo;
                model.Companions = Context.SC9L30332.GetCompanions(cp, rttId, chipNo);

                return PartialView("_SC9L30337_PopUp", model);
            }
            else
            {
                return new EmptyResult();
            }
        }

        #endregion

        #region お客様検索リスト取得
        /// <summary>
        /// お客様検索リスト取得
        /// </summary>
        [HttpPost]
        public ActionResult GetSearchCstmrInfo(string mode, string keyWord)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            SC9L30342Model searchModel = null;
            try
            {
                switch (mode)
                {
                    case "0":       // 顧客検索
                        searchModel = Context.SC9L30342.GetSearchCstmrInfo(cp, SC9L30342Service.SearchMode.CstmrName, keyWord);
                        break;
                    case "1":       // 車名検索
                        searchModel = Context.SC9L30342.GetSearchCstmrInfo(cp, SC9L30342Service.SearchMode.NoSeiri, keyWord);
                        break;
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(-1);
            }

            // 検索結果によっては戻り値を変える
            switch (searchModel.searchCustomers.Count)
            {
                case 0:
                    return Json(0);
                case 1:
                    return Json(searchModel.searchCustomers[0]);
                default:
                    return PartialView("_SC9L30342", searchModel);
            }
        }
        #endregion

        #region お客様移動処理
        /// <summary>
        /// フロア移動
        /// </summary>
        [HttpPost]
        public ActionResult SetMoveVisitor(SC9L30332MoveVisitor data)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);

            // 設定値を取得する
            cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, Context));

            Log.Trace(cp.TraceStart());

            int ret = RET_ERROR;

            var l0context = new L0ServiceContext(FUNC_ID, Context);

            decimal rtt = 0;
            decimal chipno = 0;
            WashWaitInfo washInfo = new WashWaitInfo();
            washInfo.Result = (int)VehicleWashService.RetakeErr.Err;

            // メインチップの外出
            bool MainOut = (data.flgGaisyutu == VISITOR_MOVE_OUT && data.chipType == L3Constant.DB.KB_RCHIP.PARENT);

            try
            {

                rtt = decimal.Parse(data.rttid);
                chipno = decimal.Parse(data.chipNo);

                this.Context.Start();

                // 外出時
                if (data.flgGaisyutu == VISITOR_MOVE_OUT)
                {
                    // メインチップの外出
                    if (MainOut)
                    {
                        ret = l0context.ScStaffControlService.SetScOutaiCancel(cp, rtt);
                    }

                    // おもてなし-1278 add start 戻り時間変更判定
                    var result = l0context.VisitorChipService.JudgeChangeReturnDate(cp.cdKaisya, cp.cdTenpo, rtt, data.dtOutTime.Replace("/", ""), System.Text.RegularExpressions.Regex.Replace(data.tmOutTime, ":|-", ""));
                    // おもてなし-1278 add end

                    // 戻り時間入力
                    SetOutReturnTime(l0context, rtt, data.dtOutTime.Replace("/", ""), System.Text.RegularExpressions.Regex.Replace(data.tmOutTime, ":|-", ""));

                    if (MainOut)
                    {
                        DateTime cnvOutTime;
                        var isValidDate = DateTime.TryParse(String.Format("{0} {1}", data.dtOutTime, data.tmOutTime), out cnvOutTime);

                        if (isValidDate)
                        {
                            // おもてなし-1278 add start 戻り時間変更判定
                            if (result)
                            {
                                // おもてなし-1278 add end 戻り時間変更判定
                                // 外出時洗車枠取り直し
                                washInfo = l0context.VehicleWash.SetReservWashRetake(cp, rtt, cnvOutTime);
                                ret = washInfo.Result;
                                // おもてなし-1278 add start 戻り時間変更判定
                            }
                            // おもてなし-1278 add end 戻り時間変更判定
                        }
                    }
                    try
                    {
                        Context.SC9L30332.CreateMoveHistory(cp, rtt, data.dstTArea, null, data.dstTFloor, data.chipNo, L3Constant.DB.KB_FLOOR.OUTSIDE);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                        this.Context.Abort();
                        return Json(-2);
                    }

                }

                try
                {
                    // 受付カウンターの場合
                    if (data.dstTAreaKb == L3Constant.DB.KB_TAREA.RECEPTION_COUNTER)
                    {
                        Context.SC9L30332.CreateMoveHistory(cp, rtt, data.dstTArea, null, data.dstTFloor, data.chipNo, L3Constant.DB.KB_FLOOR.RECEPTION);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    this.Context.Abort();
                    return Json(-2);
                }

                // お客様移動登録
                var va = new VisitorAreaInfo();
                va.RttCd = decimal.Parse(data.rttid);
                va.ChipNo = Int32.Parse(data.chipNo);
                va.TAreaCd = data.dstTArea;
                va.TAreaKb = data.dstTAreaKb;
                va.PrevTAreaCd = data.orgTArea;
                va.PrevTAreaKb = data.orgTAreaKb;
                va.TSijiFlag = false;
                ret = Context.SC9L30332.MoveVisitor(this.cp, va, data.orgTArea);
                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, Context.UserId, String.Format("Visitor Move prevTArea[{0}] -> nextTArea[{1}]", data.orgTArea, data.dstTArea)));

                this.Context.Success();

            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
                ret = RET_ERROR;
            }

            try
            {
                if (ret == ReturnCode.SUCCESS)
                {
                    // 人エリア移動通知
                    Context.L3PushNotify.SendNotifyVisitorPos(FUNC_ID, this.cp, rtt, chipno, data.orgTFloor, data.orgTArea, data.dstTFloor, data.dstTArea, "");

                    if (MainOut)
                    {
                        // SC在店設定変更通知
                        Context.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, cp);

                        // 洗車ボード：3300
                        // パラメータ作成
                        if (washInfo.Result == (int)VehicleWashService.RetakeErr.OK)
                        {
                            Dictionary<string, string> param = new Dictionary<string, string>();
                            param.Add("TUTI", data.rttid);
                            l0context.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "3300", param);
                        }
                    }

                    // 顧客情報更新通知
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(cp.cdKaisya, cp.cdTenpo, decimal.Parse(data.rttid), decimal.Parse(data.chipNo), data.orgTArea, "");
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ret = RET_ERROR;
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// 外出戻り時間の登録
        /// </summary>
        /// <param name="rtt"></param>
        /// <param name="outTime"></param>
        /// <returns></returns>
        private void SetOutReturnTime(L0ServiceContext l0context, decimal rtt, string date, string time)
        {
            // 戻り時間を登録する
            date = (date != null ? date.Replace("/", "").Trim() : null);
            time = (time != null ? time.Replace(":", "").Trim() : null);
            if (time != null && time.Equals("---"))
                time = null;

            string ret = l0context.NotifyVisitInfomationService.UpdateMatiGaisyutu(rtt, "2", date, time);
            if (int.Parse(ret) != ReturnCode.SUCCESS)
            {
                throw new ApplicationException(string.Format("Set OutReturnTime Update, rtt:{0}, day:{1}, time:{2}", rtt, date, time));
            }
        }

        /// <summary>
        /// 退店処理
        /// </summary>
        /// <param name="rttid"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetTaitenVisitor(string rttid, string chipNo, string chipkb, string cstmrId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            string ret = L3VisitorService.TAITEN_CODE.ERR;

            // 退店登録データ
            RegistOutside ro = new RegistOutside()
            {
                RttCd = Decimal.Parse(rttid),
                ChipNo = Decimal.Parse(chipNo),
                CstmrCd = Decimal.Parse(cstmrId),
                kbRChip = chipkb,
                ExistKbn = "1"
            };

            try
            {

                this.Context.Start();

                // 退店登録
                ret = Context.L3Visitor.SetTaiten(cp, ro);

                this.Context.Success();

            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }

            if (ret == L3VisitorService.TAITEN_CODE.OK)
            {
                // 退店通知送信
                L3ServiceContext l3context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                l3context.L3PushNotify.SendNotifyTaiten(FUNC_ID, cp, ro.RttCd, ro.ChipNo, ro.CstmrCd, ro.ExistKbn, ro.kbRChip);

                // ReservationBoard_Push
                var l0context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                l0context.SendNotifyUpdateReservationInfo.Leave(cp.cdKaisya, cp.cdTenpo);
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// コピーチップ作成
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <param name="areaCd"></param>
        /// <param name="tableNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetCopyChip(decimal rttId, int chipNo, decimal cstmrId, string tFloor, string areaCd, string tableNo)
        {
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            decimal ret = 0;

            var l0context = new L0ServiceContext(FUNC_ID, Context);

            try
            {
                this.Context.Start();

                // コピーチップ作成
                ret = Context.SC9L30332.SetCopyChip(cp, rttId, chipNo, cstmrId, tFloor, areaCd, tableNo);

                this.Context.Success();

            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, Context.UserId, ex));
                return Json(-1);
            }
            finally
            {
                // コピーチップ作成完了
                if (ret != 0)
                {
                    // コンテキスト再生成
                    L3ServiceContext l3context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);

                    // お客様行先管理へのPush通知
                    l3context.L3PushNotify.SendNotifyVisitorChipCopy(FUNC_ID, cp, rttId, decimal.ToInt32(ret), tFloor, areaCd, tableNo, "0");

                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(cp.cdKaisya, cp.cdTenpo, rttId);
                }

                Log.Trace(cp.TraceEnd());
            }

            return Json((ret == 0 ? "-1" : "0"));
        }

        /// <summary>
        /// チップ統合処理
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <param name="tableNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetMergeChip(decimal rttId, int chipNo, string tFloor, string areaCd, string tableNo)
        {
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            try
            {
                this.Context.Start();

                var ret = Context.SC9L30332.SetMergeChip(cp, rttId, chipNo, tFloor, areaCd);

                // 来店者チップの最終移動情報取得
                SC9L30332LastMove lastMoveInfo = Context.SC9L30332.GetLastMove(cp.cdKaisya, cp.cdTenpo, rttId);

                try
                {
                    if (lastMoveInfo.IsMoveInfo && !(lastMoveInfo.CdTarea == areaCd && lastMoveInfo.CdTableNo == tableNo))
                    {
                        Context.SC9L30332.CreateMoveHistory(cp, rttId, lastMoveInfo.CdTarea, lastMoveInfo.CdTableNo, lastMoveInfo.CdTfloor, chipNo.ToString(), lastMoveInfo.KbTfloor);
                    }
                }
                catch (Exception ex)
                {
                    this.Context.Abort();

                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, Context.UserId, ex));
                    return Json(-2);
                }

                this.Context.Success();

                return Json(ret);
            }
            catch (Exception ex)
            {
                this.Context.Abort();

                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, Context.UserId, ex));
                return Json(-1);
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }
        #endregion

        #region お客様作業状況登録
        /// <summary>
        /// 作業状況報告登録
        /// </summary>
        [HttpPost]
        public ActionResult SetWorkStatus(string rttid, string delay, string comp, decimal chipno)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            decimal rtt = decimal.Parse(rttid);

            int ret = -ReturnCode.ERR_MODULE;

            //var l0context = new L0ServiceContext(FUNC_ID, Context);

            try
            {
                this.Context.Start();

                Context.L3Visitor.SetWorkCompleteStatus(FUNC_ID, cp, rtt, delay, comp);

                ret = ReturnCode.SUCCESS;

                this.Context.Success();

                if (ReturnCode.SUCCESS == ret)
                {
                    var l3context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                    string kbn = "0";
                    if (delay == "1")
                    {
                        kbn = "1";
                    }

                    // 顧客管理画面へ作業応対通知を送信する
                    l3context.L3PushNotify.SendNotifyWorkCompletedReport(FUNC_ID, cp, rtt, chipno, kbn);

                    string watchKbn = comp == "1" && delay == "0" ? "1"
                                    : comp == "0" && delay == "1" ? "2"
                                                                     : "0";
                    if (watchKbn != "-1")
                    {
                        // AppleWatchへ作業完了通知を送信する
                        l3context.L3PushNotify.SendNotifyWorkCompletedReportWatch(FUNC_ID, cp, rtt, chipno, watchKbn);
                    }
                }
            }
            catch (Exception ex)
            {

                // 一意制約違反でcatchされた場合はデータ重複エラーのエラーコードをセットする
                if (ex.Message.Contains(PgConst.OracleErrCode.UniqueConstraint))
                {
                    ret = DB_DUPLICATE;
                }

                // 一意制約違反の場合はInfoログに出力する
                switch (ret)
                {
                    case DB_DUPLICATE:
                        Log.Info(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                        break;
                    default:
                        ret = OTHER_ERROR;
                        Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                        break;
                }

                this.Context.Abort();
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// 再呈茶応答
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetTeicyaResponce(decimal rttId, int chipNo)
        {
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            try
            {
                var l0context = new L0ServiceContext(FUNC_ID, Context);

                ServingInstructInfo sevInfo = new ServingInstructInfo();
                sevInfo.rttCd = rttId;
                sevInfo.chipNo = chipNo;
                sevInfo.instructKbn = L3Constant.DB.KB_TSIJI.CHECKED;

                this.Context.Start();

                // 再呈茶応答
                var ret = l0context.TeicyaService.SetSiji(cp.cdKaisya, cp.cdTenpo, new ServingInstructInfo[] { sevInfo });

                this.Context.Success();

                L3ServiceContext l3Context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);

                // 顧客画面へ通知を送信する
                l3Context.L3PushNotify.SendNotifyWorkCompletedReport(FUNC_ID, cp, rttId, chipNo, "2");

                // AppleWatchへ再呈茶完了通知を送信する
                l3Context.L3PushNotify.SendNotifyWorkCompletedReportWatch(FUNC_ID, cp, rttId, chipNo, "3");

                return Json(ret);
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, Context.UserId, ex));
                return Json(-1);
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }
        #endregion

        #region スタッフ情報
        /// <summary>
        /// SC情報取得
        /// </summary>
        [HttpPost]
        public ActionResult GetScInfo()
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            List<ScStaffModel> staffList = new List<ScStaffModel>();
            List<StaffActionModel> actionList = new List<StaffActionModel>();
            OutTimeScheduleModel outTimeList = new OutTimeScheduleModel();

            try
            {
                // 設定値を取得する
                cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, Context));

                // スタッフ情報取得
                staffList = Context.scStaff.GetStaffData(cp);

                // スタッフステータス一覧取得
                actionList = Context.scStaff.GetStaffAction(cp);

                // 外出時戻り時間リスト取得
                outTimeList = Context.scStaff.GetOutTimeList(cp);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(cp.TraceEnd());
            return PartialView("_ScStaffChip", new StaffList() { staff = staffList, actionList = actionList, outTimeList = outTimeList });

        }

        /// <summary>
        /// スタッフ紐づけ
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetStaffBind(string rttId, List<string> scId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            int ret = 0;

            // SC紐づけ
            List<SetScInfo> scOutai = new List<SetScInfo>();

            // SCリスト作成
            for (int i = 0; i < scId.Count; i++)
            {
                // SC情報追加
                scOutai.Add(new SetScInfo(scId[i]));
            }

            // SC紐づけ処理
            decimal dRttId = 0;
            if (Util.IsNullOrEmpty(rttId) == false && decimal.TryParse(rttId, out dRttId))
            {
                try
                {
                    this.Context.Start();

                    ret = this.Context.scStaff.SetScOutai(cp, dRttId, scOutai);

                    this.Context.Success();

                    // 通知送信
                    if (ret == ReturnCode.SUCCESS)
                    {
                        // コンテキスト再生成
                        L3ServiceContext l3context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);

                        // SC紐づけ通知
                        l3context.L3PushNotify.SendNotifyVisitorSetSc(FUNC_ID, cp, dRttId, true);

                        // SC在店設定変更通知
                        l3context.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, cp);
                    }

                }
                catch (Exception ex)
                {
                    this.Context.Abort();
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                }
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// スタッフ紐づけ解除
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetStaffUnbind(string rttId)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            // SC紐づけ解除
            int ret = 0;
            decimal aRttId = 0;
            if (Util.IsNullOrEmpty(rttId) == false && decimal.TryParse(rttId, out aRttId))
            {
                try
                {
                    this.Context.Start();

                    // L0のコンテキスト生成
                    L0ServiceContext l0context = new L0ServiceContext(FUNC_ID, this.Context);

                    // SC紐づけ解除
                    ret = l0context.ScStaffControlService.SetScOutaiCancel(cp, aRttId);

                    this.Context.Success();

                    // 通知送信
                    if (ret == ReturnCode.SUCCESS)
                    {
                        // コンテキスト再生成
                        L3ServiceContext l3context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);

                        // SC紐づけ通知
                        l3context.L3PushNotify.SendNotifyVisitorSetSc(FUNC_ID, cp, aRttId, false);

                        // SC在店設定変更通知
                        l3context.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, cp);
                    }


                }
                catch (Exception ex)
                {
                    this.Context.Abort();
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                }
            }

            Log.Trace(cp.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// スタッフステータス更新
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetScStatus(string SyainCd, string ActionKb, string ScModoriKb = null, string RetTIme = null)
        {
            // 共通パラメータ
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            int ret = 0;
            try
            {
                this.Context.Start();

                ret = this.Context.scStaff.SetScStatus(cp, SyainCd, ActionKb, ScModoriKb, RetTIme);

                this.Context.Success();

                if (ret == ReturnCode.SUCCESS)
                {
                    // コンテキスト再生成
                    L3ServiceContext l3context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);

                    // SC在店設定変更通知
                    l3context.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, cp);
                }
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            return Json(ret);
        }
        #endregion

        #region 洗車予約キャンセル
        /// <summary>
        /// 洗車No取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetFreeWash(decimal rttId)
        {
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            try
            {
                decimal ret = 0;
                var l0context = new L0ServiceContext(Context.DbContext.ProgramId, Context);
                if (l0context.ReceptionService.IsReceptionAcceptComp(rttId) != ReceptionService.ResultCode.Success)
                {
                    ret = -2;
                }
                else
                {
                    ret = Context.SC9L30332.GetFreeWash(cp, rttId);
                }

                return Json(ret);
            }
            catch (Exception ex)
            {
                Log.Error(cp.TraceProgress(ex.ToString()));
                return Json(-1);
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// 予約キャンセル実行
        /// </summary>
        /// <param name="washNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetCancelWash(decimal rttId)
        {
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();
                var ret = Context.SC9L30332.CancelWash(cp, rttId);
                Context.Success();

                // 洗車ボードへ通知送信
                Dictionary<string, string> param = new Dictionary<string, string>();
                param.Add("TUTI", rttId.ToString());
                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                l0Context.GeneralPurposeNotification.Notify(cp.cdKaisya, cp.cdTenpo, "3300", param);

                return Json(ret);
            }
            catch (Exception ex)
            {
                Context.Abort();
                Log.Error(cp.TraceProgress(ex.ToString()));
                return Json(-1);
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }
        #endregion

        #region RFIDポップアップ表示
        /// <summary>
        /// RFIDポップアップ表示
        /// </summary>
        /// <param name="target"></param>
        /// <param name="word"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ShowRFID(decimal rttId)
        {
            SetCommonParam(System.Reflection.MethodBase.GetCurrentMethod().Name);
            Log.Trace(cp.TraceStart());

            try
            {
                var l0context = new L0ServiceContext(Context.DbContext.ProgramId, Context);
                if (l0context.ReceptionService.IsReceptionAcceptComp(rttId) != ReceptionService.ResultCode.Success)
                {
                    return Json(-2);
                }

                //マスタからRFIDタグ情報を取得する(使用中のIDは除く)
                SC9L30918Model ret = Context.SC9L30918.GetRFIDList(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));

                if (ret.RFIDTagInfo.Count == 0)
                {
                    return Json(1);
                }

                return PartialView("_SC9L30918", ret);
            }
            catch (Exception ex)
            {
                Log.Error(cp.TraceProgress(ex.ToString()));
                return Json(-1);
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }

        }
        /// <summary>
        /// RFID更新
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="mjTagInfo">RFIDタグ情報</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UpdateRFID(decimal cdRtt, string mjTagInfo)
        {
            bool result;
            L0ServiceContext context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
            result = context.RFtagInfo.UpdateRFID(UserInfo.CdKaisya,
                                                  UserInfo.CdSyozoTen.PadRight(3, ' '),
                                                  cdRtt,
                                                  mjTagInfo,
                                                  FUNC_ID);
            if (!result)
            {
                return Json(-1);
            }

            return Json(0);

        }

        /// <summary>
        /// RFID削除
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DeleteRFID(decimal cdRtt)
        {

            bool result;
            L0ServiceContext context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
            result = context.RFtagInfo.DeleteRFID(UserInfo.CdKaisya,
                                                  UserInfo.CdSyozoTen.PadRight(3, ' '),
                                                  cdRtt,
                                                  FUNC_ID);
            if (!result)
            {
                return Json(-1);
            }

            return Json(0);

        }

        #endregion
    }
}
