using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30341;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using TAITEN_CODE = Lexus.Omotenashi.L3Biz.Service.L3VisitorService.TAITEN_CODE;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30341Controller : BaseController<SC9L30341Model>
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30341Controller()
            : base(new SC9L30341Model())
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30341";

        /// <summary>
        /// 定義値
        /// </summary>

        #endregion

        private CommonParameter _cp = null;
        private CommonParameter CommonParam
        {
            get
            {
                if (_cp == null)
                {
                    _cp = new CommonParameter(FUNC_ID, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
                }
                return _cp;
            }
        }

        //
        // GET: /SC9L30341/
        public ActionResult Index()
        {
            Log.Trace(CommonParam.TraceStart("Index"));

            try
            {
                // アプリケーションパス
                ViewBag.BaseUrl = "https://" + Request.Url.Authority +
                    Request.ApplicationPath.TrimEnd('/');

                // 会社コード、店舗コード取得
                ViewBag.HanbaitenCd = UserInfo.CdHanbaiten;
                ViewBag.CdKaisya = CommonParam.cdKaisya;
                ViewBag.CdTenpo = CommonParam.cdTenpo;

                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                var data = l0Context.GetRiyouHanbaitenMasterService.GetConfigValue("MJ_COMMONSVNAME");
                ViewBag.commonSvName = data["MJ_COMMONSVNAME"].ToString();

                // エラーメッセージ
                ViewBag.ErrMsg = Message[Msg.MSG30303341];
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(CommonParam.TraceEnd());
            return View();
        }

        /// <summary>
        /// 外出客リストデータ取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]          
        public ActionResult GetOutSideCustomerData()
        {
            Log.Trace(CommonParam.TraceStart("GetClosedCustomerData"));

            var ret = new SC9L30341Model();

            try
            {
                Log.Trace(CommonParam.TraceProgress("GetViewInfo"));
                //洗車管理機能有無の情報取得
                CommonParam.GetSettingMaster(L3Constant.L00, new L0ServiceContext(FUNC_ID, Context));
                string washManage = CommonParam.GetDbSettingVal(L3Constant.L00, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);
                ret = this.Context.SC9L30341.GetViewInfo(CommonParam, washManage);
                ret.KbServiceDisp = this.GetKbServiceDispVal(CommonParam.cdKaisya, CommonParam.cdTenpo);
                return PartialView("_TenpoOutList", ret);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(CommonParam.TraceEnd());

            return null;
        }

        /// <summary>
        /// 外出客リストデータ取得（検索）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetSearchOutSideCustomerData(int target, string word)
        {
            Log.Trace(CommonParam.TraceStart("GetSearchClosedCustomerData"));

            var ret = new SC9L30341Model();

            try
            {
                Log.Trace(CommonParam.TraceProgress("GetViewInfo"));
                //洗車管理機能の取得
                CommonParam.GetSettingMaster(L3Constant.L00, new L0ServiceContext(FUNC_ID, Context));
                string washManage = CommonParam.GetDbSettingVal(L3Constant.L00, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);
                ret = this.Context.SC9L30341.GetViewInfo(CommonParam, washManage, target, word);
                ret.KbServiceDisp = this.GetKbServiceDispVal(CommonParam.cdKaisya, CommonParam.cdTenpo);
                ret.WashManage = washManage;
                return PartialView("_TenpoOutList", ret);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(CommonParam.TraceEnd());

            return null;
        }

        /// <summary>
        /// 外出客リストデータ取得（顧客指定）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetAssignOutSideCustomerData(int target, string word, decimal rttId, decimal chipNo)
        {
            Log.Trace(CommonParam.TraceStart("GetSearchClosedCustomerData"));

            var ret = new SC9L30341Model();

            try
            {
                Log.Trace(CommonParam.TraceProgress("GetViewInfo"));
                //洗車管理機能の取得
                CommonParam.GetSettingMaster(L3Constant.L00, new L0ServiceContext(FUNC_ID, Context));
                string washManage = CommonParam.GetDbSettingVal(L3Constant.L00, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);

                ret = this.Context.SC9L30341.GetViewInfo(CommonParam, washManage, target, word, rttId, chipNo);
                return PartialView("_TenpoOutList", ret);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            Log.Trace(CommonParam.TraceEnd());

            return null;
        }

        /// <summary>
        /// 外出戻り客　店内エリア移動
        /// </summary>
        /// <param name="rttid">来店通知ID</param>
        /// <param name="chipNo">チップNo</param>
        /// <param name="dstTArea">移動先エリアID</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetMoveVisitor(string rttid, string chipNo,
                                           string orgTFloor, string orgTArea)
        {
            Log.Trace(CommonParam.TraceStart("SetVisitorMove"));

            int ret = -ReturnCode.ERR_MODULE;
            decimal rtt = 0;
            decimal chipno = 0;

            var l0context = new L0ServiceContext(FUNC_ID, Context);
            OutTAreaCode outTenpoData = null;

            try
            {
                rtt = decimal.Parse(rttid);
                chipno = decimal.Parse(chipNo);

                // トランザクション処理の開始
                this.Context.Start();

                //設定値マスタにある外出客戻り先を取得
                CommonParam.GetSettingMaster(L3Constant.L03, l0context);
                string tAreaCd = CommonParam.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.RETURN_VISITOR_AREA);

                //外出客戻り先のフロアコードを取得
                outTenpoData = Context.SC9L30341.GetReturnTFloorCd(CommonParam, tAreaCd);

                var va = new VisitorAreaInfo()
                {
                    RttCd = decimal.Parse(rttid),
                    ChipNo = Int32.Parse(chipNo),
                    TAreaCd = outTenpoData.CdTArea,
                    TSijiFlag = false,
                };

                // 外出戻り客時のエリア移動処理
                ret = Context.SC9L30341.ReturnVisitor(CommonParam, va);
                
                // 外出戻り日時更新APIを呼び出す
                l0context.NotifyVisitInfomationService.UpdateGaisyutuModoriDataTime(rtt, DateTime.Now);

                if (ret == ReturnCode.SUCCESS)
                {
                    l0context.NotifyVisitInfomationService.UpdateMatiGaisyutu(decimal.Parse(rttid), "1", "", "");
                    Log.Info(String.Format("待ち外出フラグ更新"));
                }

                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, Context.UserId, String.Format("Visitor Return prevTArea[{0}] -> nextTArea[{1}]", "外出", outTenpoData.CdTArea)));

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                this.Context.Abort();
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
            }

            if (ret == ReturnCode.SUCCESS)
            {
                // 人エリア移動通知
                Context.L3PushNotify.SendNotifyVisitorPos(FUNC_ID, this.CommonParam, rtt, chipno, orgTFloor, orgTArea, outTenpoData.CdTFloor, outTenpoData.CdTArea, "");

                // 顧客情報更新通知
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(CommonParam.cdKaisya, CommonParam.cdTenpo, decimal.Parse(rttid), decimal.Parse(chipNo), outTenpoData.CdTArea, "");
            }

            return Json(ret);
        }

        /// <summary>
        /// 外出戻時間更新
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UpdateReturnDate(decimal rttId, string  returnDate, string returnTime)
        {
            Log.Trace(CommonParam.TraceStart());

            try
            {
                var l0context = new L0ServiceContext(FUNC_ID, Context);

                // トランザクション処理の開始
                this.Context.Start();

                // おもてなし-1278 add start 戻り時間変更判定
                var result = l0context.VisitorChipService.JudgeChangeReturnDate(CommonParam.cdKaisya, CommonParam.cdTenpo, rttId, returnDate.Replace("/", ""), System.Text.RegularExpressions.Regex.Replace(returnTime, ":|-", ""));
                // おもてなし-1278 add end

                // 戻時間を更新する
                var ret = l0context.NotifyVisitInfomationService.UpdateMatiGaisyutu(rttId, "2", returnDate, returnTime);

                if (ret == ReturnCode.SUCCESS.ToString()) 
                {
                    WashWaitInfo washInfo = new WashWaitInfo();
                    washInfo.Result = (int)VehicleWashService.RetakeErr.OK;

                    DateTime cnvOutTime;
                    var isValidDate = DateTime.TryParse(String.Format("{0} {1}", Util.CnvDBDateToString(returnDate), Util.CnvDBTimeToString(returnTime)), out cnvOutTime);

                    if (isValidDate && !string.IsNullOrEmpty(returnTime))
                    {
                        // おもてなし-1278 add start 戻り時間変更判定
                        if (result)
                        {
                        // おもてなし-1278 add end 戻り時間変更判定
                            // 外出時洗車枠取り直し
                            washInfo = l0context.VehicleWash.SetReservWashRetake(CommonParam, rttId, cnvOutTime);
                        // おもてなし-1278 add start 戻り時間変更判定
                        }
                        // おもてなし-1278 add end 戻り時間変更判定
                    }

                    if (washInfo.Result == (int)VehicleWashService.RetakeErr.OK)
                    {
                        //　戻時間更新通知
                        var l3context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                        l3context.L3PushNotify.SendNotifyRetuenTimeUpdate(FUNC_ID, CommonParam, rttId);
                    }
                }

                // コミット
                this.Context.Success();

                return Json(ret);
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(_cp.TraceProgress(ex.ToString()));
                return Json(-2);
            }
            finally
            {
                Log.Trace(_cp.TraceEnd());
            }
        }

        /// <summary>
        /// 外出キャンセル
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CancelOutside(string id, string chipNo, string cstmrId)
        {
            Log.Trace(CommonParam.TraceStart("RegistInside"));

            var ret = ReturnCode.SUCCESS;
            try
            {
                var l0context = new L0ServiceContext(FUNC_ID, Context);

                // トランザクション処理の開始
                this.Context.Start();

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                ret = ReturnCode.ERR_ARG;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                ret = ReturnCode.ERR_DB_UPDATE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                ret = ReturnCode.ERR_SEQUENCE;
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
                this.Context.Abort();
            }

            Log.Trace(CommonParam.TraceEnd());
            return Json(ret);
        }

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetPushNofityNo()
        {
            Log.Trace(CommonParam.TraceStart("GetPushNofityNo"));

            Log.Trace(CommonParam.TraceProgress("GetPushNofityNo"));
            var ret = this.Context.SC9L30341.GetPushNofityNo();

            Log.Trace(CommonParam.TraceEnd());

            return Json(ret, JsonRequestBehavior.AllowGet);
        }

        #region 洗車予約キャンセル

        /// <summary>
        /// 洗車枠保持対象取得
        /// </summary>
        /// <param name="tList">選択中顧客情報</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetFreeWash(List<TaitenCustomer> tList)
        {
            Log.Trace(CommonParam.TraceStart());

            try
            {
                var ret = Context.SC9L30341.GetFreeWash(_cp, tList);
                return Json(ret);
            }
            catch (Exception ex)
            {
                Log.Error(_cp.TraceProgress(ex.ToString()));
                return Json(-2);
            }
            finally
            {
                Log.Trace(_cp.TraceEnd());
            }
        }

        /// <summary>
        /// 予約キャンセル実行
        /// </summary>
        /// <param name="tList">選択中顧客情報</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CancelWash(List<TaitenCustomer> tList)
        {
            Log.Trace(CommonParam.TraceStart("CancelWash"));

            try
            {
                int ret = 0;
                Context.Start();

                var result = Context.SC9L30341.CancelWash(_cp, tList);
                Log.Trace(CommonParam.TraceProgress("CancelWash"));

                Context.Success();

                foreach (var item in tList)
                {
                    // 洗車ボードへ通知送信
                    Dictionary<string, string> param = new Dictionary<string, string>();
                    param.Add("TUTI", item.CdRtt.ToString());
                    L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                    l0Context.GeneralPurposeNotification.Notify(_cp.cdKaisya, _cp.cdTenpo, "3300", param);
                }

                return Json(ret);
            }
            catch (Exception ex)
            {
                Context.Abort();
                Log.Error(_cp.TraceProgress(ex.ToString()));
                return Json(-1);
            }
            finally
            {
                Log.Trace(_cp.TraceEnd());
            }
        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistOutside(List<TaitenCustomer> tList)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            int result = 0;

            try
            {
                List<RegistOutside> workTaitenList = new List<RegistOutside>();
                foreach (TaitenCustomer data in tList) 
                {
                    workTaitenList.Add(new RegistOutside 
                    {
                        RttCd = data.CdRtt,
                        ChipNo = data.NoRchip,
                        CstmrCd = data.CdCstmr,
                        ExistKbn = "1",
                        kbRChip = L3Constant.DB.KB_RCHIP.PARENT,
                    });
                }

                // トランザクション開始
                Context.Start();

                string ret = L3VisitorService.TAITEN_CODE.RECEP_COMP_ERR;
                foreach (RegistOutside ro in workTaitenList)
                {
                    ret = Context.L3Visitor.SetTaiten(cp, ro);
                    if (ret != L3VisitorService.TAITEN_CODE.OK)
                    {
                        break;
                    }
                }

                if(ret == L3VisitorService.TAITEN_CODE.OK)
                {
                    // コミット
                    Context.Success();
                    result = ReturnCode.SUCCESS;
                }
                else
                {
                    // ロールバック
                    Context.Abort();
                    result = -2;
                }

                // 通知処理
                if (ret == L3VisitorService.TAITEN_CODE.OK)
                {
                    // 通知送信
                    foreach (RegistOutside ro in workTaitenList)
                    {
                        // 退店通知送信
                        L3ServiceContext l3context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                        l3context.L3PushNotify.SendNotifyTaiten(FUNC_ID, cp, ro.RttCd, ro.ChipNo, ro.CstmrCd, ro.ExistKbn, ro.kbRChip);
                    }
                    // ReservationBoard_Push
                    var l0context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                    l0context.SendNotifyUpdateReservationInfo.Leave(cp.cdKaisya, cp.cdTenpo);
                }
            }
            catch (Exception ex)
            {
                Context.Abort();
                Log.Error(cp.TraceProgress(ex.ToString()));
                result = -1;
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }

            return Json(result);
        }

        /// <summary>
        /// 外出エリアコード、フロアコード取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetOutTenpo()
        {
            Log.Trace(CommonParam.TraceStart("GetTAreaKbn"));

            var l0context = new L0ServiceContext(FUNC_ID, Context);
            OutTAreaCode outTenpoData = null;

            try
            {
                // トランザクション処理の開始
                this.Context.Start();

                outTenpoData = Context.SC9L30341.GetOutTenpo(CommonParam);

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                this.Context.Abort();
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
            }

            return Json(outTenpoData);

        }

        /// <summary>
        /// 駐車エリアマスタ取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetPAreaMaster()
        {
            Log.Trace(CommonParam.TraceStart("GetPAreaMaster"));

            var l0context = new L0ServiceContext(FUNC_ID, Context);
            List<PAreaMasterCode> pAreaMaster = null;

            try
            {
                pAreaMaster = Context.SC9L30341.GetPAreaMaster(CommonParam);
            }
            catch (ArgumentException ex)
            {
                this.Context.Abort();
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
            }

            return Json(pAreaMaster);

        }
        
        #endregion

        #region カギ、駐車エリアコード更新
        /// <summary>
        ///     カギ、駐車エリアコード更新
        /// </summary>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UpdateVehicleData(decimal rttId, decimal vclCd, int updateClm, string param)
        {
            Log.Trace(CommonParam.TraceStart("UpdateVehicleData"));

            var l0context = new L0ServiceContext(FUNC_ID, Context);

            try
            {
                // トランザクション処理の開始
                this.Context.Start();

                decimal rttCdL306T = Context.SC9L30341.SelectVehicleData(CommonParam, vclCd);
                if (-1 != rttCdL306T)
                {   // 車両ステータスにデータが存在している場合（来店履歴有り）

                    if (rttId == rttCdL306T)    // 受付が完了している場合
                    {
                        // ロケーション・カギのみを更新する
                        var ret = Context.SC9L30341.UpdateVehicleData(CommonParam, rttId, updateClm, param);
                        if (ret <= 0)
                        {
                            throw new Exception("UpdateVehicleData DbUpdate Err (SC9L30341:UpdateVehicleData UpdateFail)" 
                                + " kaisya=" + CommonParam.cdKaisya 
                                + " tenpo=" + CommonParam.cdTenpo
                                + " rttId=" + rttId.ToString()
                                + " updateClm=" + updateClm.ToString()
                                + " param=" + param
                                );
                        }
                    }
                    else    // 受付が完了していない場合
                    {
                        //// 車両ステータスを更新する
                        var ret = Context.SC9L30341.ResetVehicleData(CommonParam, vclCd, rttId, updateClm, param);
                        if (ret <= 0)
                        {
                            throw new Exception("ResetVehicleData DbUpdate Err (SC9L30341:UpdateVehicleData UpdateFail)"
                                + " kaisya=" + CommonParam.cdKaisya 
                                + " tenpo=" + CommonParam.cdTenpo
                                + " vclCd=" + vclCd.ToString()
                                + " rttId=" + rttId.ToString()
                                + " updateClm=" + updateClm.ToString()
                                + " param=" + param
                                );
                        }
                    }
                }
                else 
                {   // 車両ステータスにデータが存在していない場合(初回来店時で、受付完了がされていない場合)
                    var ret = Context.SC9L30341.InsertVehicleData(CommonParam, vclCd, rttId, updateClm, param);

                    if (ret <= 0)
                    {
                        throw new Exception("InsertVehicleData DbUpdate Err (SC9L30341:UpdateVehicleData  UpdateFail)"
                                + " kaisya=" + CommonParam.cdKaisya
                                + " tenpo=" + CommonParam.cdTenpo
                                + " vclCd=" + vclCd.ToString()
                                + " rttId=" + rttId.ToString()
                                + " updateClm=" + updateClm.ToString()
                                + " param=" + param
                                );
                    }
                }

                // コミット
                this.Context.Success();

                // コンテキスト再生成
                var l3context = new L3ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                //通知送信
                l3context.L3PushNotify.SendNotifyKeyOrLocationUpdate(FUNC_ID, CommonParam, rttId);

            }
            catch (ArgumentException ex)
            {
                this.Context.Abort();
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
                return Json(-1);
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}", FUNC_ID, Context.UserId, ex.Message, ex.StackTrace));
                return Json(-1);
            }

            return Json(0);

        }
        
        #endregion


        #region サービス表示区分取得処理
        /// <summary>
        /// 駐車エリアマスタ取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        private string GetKbServiceDispVal(string CdKaisya, string CdTenpo)
        {
            var l0context = new L0ServiceContext(FUNC_ID , this.UserInfo.CdHanbaiten);
            SettingMasterModel KbServiceDisp = l0context.SettingMaster.GetSettingMaster(CdKaisya, CdTenpo, L3Constant.DB.CD_GMBLOCK.L01, L3Constant.CD_SETTING.KB_SERVICE_DISP);

            return KbServiceDisp.SettingValue;
        }

        #endregion
    }
}
