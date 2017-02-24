using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30302;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30302Controller : BaseController<SC9L30302Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30302";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30302Controller()
            : base(new SC9L30302Model())
        {
        }

        private CommonKey _ck = null;
        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CommonKey
        {
            get
            {
                if (_ck == null)
                {
                    _ck = new CommonKey();
                    _ck.KaisyaCd = UserInfo.CdKaisya;
                    _ck.TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ');
                    _ck.SettingMaster = SettingMaster.ToList();
                }
                return _ck;
            }
        }

        private const string SETTING_MASTER_KEY = "L3SettingMaster";
        /// <summary>
        /// 設定値マスタキャッシュ
        /// </summary>
        private IEnumerable<SettingMasterModel> SettingMaster
        {
            get
            {
                if (Session[SETTING_MASTER_KEY] == null)
                {
                    var l0Context = new L0ServiceContext(FUNC_ID, Context);
                    Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserInfo.CdSyain, FUNC_ID + "-GetSettingMaster"));
                    var settingMaster = l0Context.SettingMaster.GetSettingMaster(_ck.KaisyaCd, _ck.TenpoCd, L3Constant.DB.CD_GMBLOCK.L03).ToList();
                    // SCスタッフ区分はL0にあるため別に取得し登録
                    settingMaster.Add(
                         l0Context.SettingMaster.GetSettingMaster(_ck.KaisyaCd, _ck.TenpoCd, L3Constant.DB.CD_GMBLOCK.L00, "0007"));
                    Session.Add(SETTING_MASTER_KEY, settingMaster);
                }
                return (IEnumerable<SettingMasterModel>)Session[SETTING_MASTER_KEY];
            }
        }

        /// <summary>
        /// レイアウトIDを取得
        /// </summary>
        /// <returns></returns>
        private string GetLayoutId()
        {
            Log.Trace(CommonKey.StopWatchStart("GetLayoutId"));
            var layoutId = Context.SC9L30302.GetLayoutId(CommonKey, UserInfo.CdSyain); // レイアウトIDをDBから取得
            Log.Trace(CommonKey.StopWatchEnd());
            return layoutId;
        }

        //
        // GET: /SC9L30302/
        public ActionResult Index()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

            // 定数引き渡し
            ViewBag.KbTennaiArea = L3Constant.DB.KB_TAREA.TENPO_AREA;
            ViewBag.KbTennaiRecept = L3Constant.DB.KB_TAREA.RAITEN;
            ViewBag.KbTennaiOutside = L3Constant.DB.KB_TAREA.TENPO_OUT;

            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                Request.ApplicationPath.TrimEnd('/');

            // クエリパラメータ
            if (Request.Params.HasKeys() && Request.Params.AllKeys.Contains("Detail"))
            {
                // 詳細表示
                ViewBag.Detail = true;
                ViewBag.RttId = Request.Params["RttId"];
                ViewBag.ChipNo = Request.Params["ChipNo"];
            }
            else
            {
                ViewBag.Detail = false;
                ViewBag.RttId = string.Empty;
                ViewBag.ChipNo = string.Empty;
            }

            // エラーメッセージ
            ViewBag.ErrMsg0 = Message[Msg.MSG30302001]; // 退店登録API失敗時のエラーメッセージ
            ViewBag.ErrMsg1 = Message[Msg.MSG30302002]; // エリア移動失敗時のエラーメッセージ
            ViewBag.ErrMsg2 = Message[Msg.MSG30302003]; // SC社員紐づけAPI失敗時のエラーメッセージ
            ViewBag.ErrMsg3 = Message[Msg.MSG30302004]; // SC社員紐づけ解除API失敗時のエラーメッセージ
            ViewBag.ErrMsg4 = Message[Msg.MSG30302005]; // 満席状態登録API失敗時のエラーメッセージ
            ViewBag.ErrMsg5 = Message[Msg.MSG30302006] ?? "自動リロードに失敗しました。ページを再読み込みします。"; // 自動再読み込み失敗時のエラーメッセージ

            Model = new SC9L30302Model();
            Model.StaffActions = Context.L3Visitor.GetStaffActions(FUNC_ID, CommonKey);

            ViewBag.CdKaisya = CommonKey.KaisyaCd;
            ViewBag.CdTenpo = CommonKey.TenpoCd;

            ViewBag.DelayAlertTime = SettingMaster.Single(row => row.SettingCode == L3Constant.CD_SETTING.DELAY_ALERT_TIME).SettingValue;
            ViewBag.AutoRefreshInterval = SettingMaster.Single(row => row.SettingCode == L3Constant.CD_SETTING.AUTO_REFRESH_INTERVAL).SettingValue;
            try
            {
                ViewBag.FaceCameraImagePathBase =
                    ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE];
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ViewBag.FaceCameraImagePathBase = "~/";
            }
            ViewBag.IsTakaoka = UserInfo.CdKaisya == L3Constant.TENPO_CONST.TAKAOKA_CD_KAISYA &&
                                UserInfo.CdSyozoTen == L3Constant.TENPO_CONST.TAKAOKA_CD_TENPO;

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
            return View(Model);
        }

        [HttpGet]
        public ActionResult GetInitialData()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
            try
            {
                var ret = GetAreaLayoutRaw();

                Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
                return Json(ret, JsonRequestBehavior.AllowGet);
            }
            catch (ArgumentException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ReturnCode.ERR_ARG);
            }
            catch (ApplicationException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ReturnCode.ERR_SEQUENCE);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ReturnCode.ERR_SEQUENCE);
            }
        }

        /// <summary>
        /// 基本データ取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> GetAllData()
        {
            return await Task.Run(() =>
            {
                Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
                try
                {
                    var ret = GetAreaLayoutRaw();

                    Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
                    return Json(ret, JsonRequestBehavior.AllowGet);
                }
                catch (ArgumentException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_ARG);
                }
                catch (ApplicationException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
                catch (Exception ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> GetAllAreaData()
        {
            return await Task.Run(() =>
            {
                Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

                try
                {
                    var ret = Context.SC9L30302.GetAllAreaData(CommonKey, GetLayoutId());
                    var l0context = new L0ServiceContext(FUNC_ID, Context);
                    var available = l0context.TenpoAreaService.GetAreaCapacity(CommonKey.KaisyaCd, CommonKey.TenpoCd,
                        ret.Where(a => a.seatAvailableCategory != L3Constant.DB.KB_DISPCAPA.NONE).Select(a => a.areaCd).ToArray());
                    foreach (var area in ret)
                    {
                        if (available.Result == ReturnCode.SUCCESS)
                        {
                            var seat = Array.Find(available.FreeAreaData, s => s.Cd == area.areaCd.Trim());
                            if (seat != null)
                            {
                                area.count = seat.EmptyTable;
                                area.max = seat.UsingTable + seat.EmptyTable;
                            }
                        }
                    }
                    Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
                    return Json(ret, JsonRequestBehavior.AllowGet);
                }
                catch (ArgumentException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_ARG);
                }
                catch (ApplicationException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
                catch (Exception ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
            });
        }

        /// <summary>
        /// エリア単位データ取得
        /// </summary>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetAreaData(string areaCd)
        {
            return await Task.Run(() =>
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd, areaCd));

                try
                {
                    var layoutId = GetLayoutId();
                    var ret = Context.SC9L30302.GetAreaData(CommonKey, layoutId, areaCd);
                    var l0context = new L0ServiceContext(FUNC_ID, Context);
                    var available = l0context.TenpoAreaService.GetAreaCapacity(CommonKey.KaisyaCd, CommonKey.TenpoCd, new[] { areaCd });
                    if (available.Result == ReturnCode.SUCCESS)
                    {
                        var seat = Array.Find(available.FreeAreaData, s => s.Cd == ret.areaCd.Trim());
                        if (seat != null)
                        {
                            ret.count = seat.UsingTable;
                            ret.max = seat.EmptyTable + seat.UsingTable;
                        }
                    }
                    Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd, areaCd, "elapsed:" + watch.Elapsed.ToString("s'.'ffff")));
                    
                    return Json(ret);
                }
                catch (ArgumentException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_ARG);
                }
                catch (ApplicationException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
                catch (Exception ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
            });
        }

        /// <summary>
        /// 来店情報取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetVisitorInfo(string rttCd, string chipNo)
        {
            return await Task.Run(() =>
            {
                Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
                try
                {
                    decimal cd;
                    var no = Decimal.Parse(chipNo);
                    Decimal.TryParse(rttCd, out cd);
                    var ret = Context.SC9L30302.GetVisitorInfo(CommonKey, cd, no);

                    Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
                    return Json(ret);
                }
                catch (ArgumentException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_ARG);
                }
                catch (ApplicationException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
                catch (Exception ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
            });
        }

        /// <summary>
        /// お客様エリア移動
        /// </summary>
        /// <param name="id"></param>
        /// <param name="chipNo"></param>
        /// <param name="prev"></param>
        /// <param name="next"></param>
        /// <param name="tsiji"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult MoveVisitor(string id, string chipNo, string prev, string next, string tableNo, string tsiji, decimal? idVehicle)
        {
            var func = new Func<ActionResult>(() =>
            {
                // 店内お客様位置登録API呼び出し
                var va = new VisitorAreaInfo();
                va.RttCd = Int32.Parse(id);
                va.ChipNo = Int32.Parse(chipNo);
                va.TAreaCd = next;
                va.VehicleId = idVehicle ?? 0;
                va.TSijiFlag = Boolean.Parse(tsiji);
                var ret = Context.SC9L30302.MoveVisitor(CommonKey, va, prev, idVehicle);

                if (ret == ReturnCode.SUCCESS)
                {
                    // 人エリア移動通知
                    Context.L3PushNotify.SendNotifyVisitorPos(FUNC_ID, CommonKey, va.RttCd, va.VehicleId, va.ChipNo, prev, va.TAreaCd);
                    Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, Context.UserId, "Visitor Move prevTArea[" + prev + "] -> nextTArea[" + va.TAreaCd + "]"));
                    Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, Context.UserId));

                    // 顧客情報更新通知
                    var l0context = new L0ServiceContext(FUNC_ID, Context);
                    var cstmrId = l0context.SendNotifyUpdateCustomerInfoService.GetUpdateCustomerInfo(CommonKey.KaisyaCd, CommonKey.TenpoCd, decimal.Parse(id), decimal.Parse(chipNo)).CustomerId;
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(CommonKey.KaisyaCd, CommonKey.TenpoCd, decimal.Parse(id), cstmrId, prev, tableNo);
                }

                return Json(ret);
            });

            return Wrapper(func);
        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="id"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <param name="idVehicle"></param>
        /// <param name="delivery"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistOutside(string id, string chipNo, string kbRChip, string cstmrId, string idVehicle, bool nousya)
        {
            string param = string.Format("rtt:{0}, chipNo:{1}, cstmrId:{2}, idVehicle:{3}, delivery:{4}", id, chipNo, cstmrId, idVehicle, nousya);

            var func = new Func<ActionResult>(() =>
            {
                var outsideInfo = new RegistOutside();
                outsideInfo.RttCd = Decimal.Parse(id);
                outsideInfo.ChipNo = Decimal.Parse(chipNo);
                outsideInfo.CstmrCd = Decimal.Parse(cstmrId);
                outsideInfo.ExistKbn = "1";

                // 納車
                RegistDeliveredCar veDelivery = new RegistDeliveredCar();
                decimal idvehicle = 0;
                decimal.TryParse(idVehicle, out idvehicle);
                veDelivery.VclCd = idvehicle;
                veDelivery.ZaitenKbn = L3Constant.DB.KB_VCZAITEN.DELIVERY;

                // 車両のステータスを取得する
                if (kbRChip == "1")
                {
                    var veStatus = Context.SC9L30302.GetVehicleNousyaStatus(CommonKey, outsideInfo.RttCd, idvehicle);
                    switch (veStatus)
                    {
                        case 1:   // ポップアップ表示 - 変更しない
                            break;
                        case 2:   // 自動納車する
                            nousya = true;
                            break;
                        case 3:   // 自動納車しない
                            nousya = false;
                            break;
                    }
                }
                else 
                {
                    // メインチップ以外を納車処理をしない
                    nousya = false;
                }

                var l0context = new L0ServiceContext(FUNC_ID, Context);
                var from = l0context.SendNotifyUpdateCustomerInfoService.GetUpdateCustomerInfo(CommonKey.KaisyaCd, CommonKey.TenpoCd, decimal.Parse(id), decimal.Parse(chipNo));

                var ret = Context.SC9L30302.RegistOutside(CommonKey, outsideInfo, veDelivery, nousya);

                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(CommonKey.KaisyaCd, CommonKey.TenpoCd, decimal.Parse(id), decimal.Parse(cstmrId),
                    from.TAreaCd, from.TableNo);

                return Json(ret);
            });
            return Wrapper(func, param);
        }

        /// <summary>
        /// 無料洗車予約が存在するか確認
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult HasFreeWash(string rttId)
        {
            Log.Trace(CommonKey.StopWatchStart("HasFreeWash"));

            var ret = Context.SC9L30302.GetFreeWash(CommonKey, decimal.Parse(rttId));

            Log.Trace(CommonKey.StopWatchEnd());

            return ret == null ? Json(-1) : Json(ret);
        }

        /// <summary>
        /// 洗車予約キャンセル
        /// </summary>
        /// <param name="noWash"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CancelWash(string cdVcl, string washPlan, string noWash)
        {
            Log.Trace(CommonKey.StopWatchStart("CancelWash"));
            var func = new Func<ActionResult>(() =>
            {
                var ret = Context.SC9L30302.CancelWash(CommonKey, decimal.Parse(cdVcl), washPlan, Int32.Parse(noWash));
                return Json(ret);
            });
            var ar = Wrapper(func);
            Log.Trace(CommonKey.StopWatchEnd());
            return ar;
        }

        /// <summary>
        /// 作業完了予定クリア
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ClearWorkEnd(string rttId)
        {
            Log.Trace(CommonKey.StopWatchStart("CancelWash"));
            var func = new Func<ActionResult>(() =>
            {
                var ret = Context.SC9L30302.ClearWorkEnd(decimal.Parse(rttId));
                return Json(ret);
            });
            var ar = Wrapper(func);
            Log.Trace(CommonKey.StopWatchEnd());
            return ar;
        }

        /// <summary>
        /// スタッフ紐づけ
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult BindStaff(string rttId, string scId)
        {
            Log.Trace(CommonKey.StopWatchStart("BindStaff"));
            var func = new Func<ActionResult>(() =>
            {
                var rttCd = Decimal.Parse(rttId);
                var ret = Context.SC9L30302.SetStaffBindInfo(CommonKey, rttCd, scId, "0");

                return Json(ret);
            });
            var ar = Wrapper(func);
            Log.Trace(CommonKey.StopWatchEnd());
            return ar;
        }

        /// <summary>
        /// スタッフ紐づけ解除
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="scId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UnbindStaff(string rttId, string scId)
        {
            Log.Trace(CommonKey.StopWatchStart("UnBindStaff"));
            var func = new Func<ActionResult>(() =>
            {
                var rttCd = Decimal.Parse(rttId);
                var ret = Context.SC9L30302.SetStaffBindInfo(CommonKey, rttCd, scId, "1");

                return Json(ret);
            });
            var ar = Wrapper(func);
            Log.Trace(CommonKey.StopWatchEnd());
            return ar;
        }

        /// <summary>
        /// 簡易スケジュール取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> GetSchedule()
        {
            return await Task.Run(() =>
            {
                Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

                try
                {
                    //TBV0214M@ai21j
                    var ret = Context.SC9L30302.GetStaffData(CommonKey);

                    Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
                    return Json(ret, JsonRequestBehavior.AllowGet);
                }
                catch (ArgumentException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_ARG);
                }
                catch (ApplicationException ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
                catch (Exception ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    return Json(ReturnCode.ERR_SEQUENCE);
                }
            });
        }

        /// <summary>
        /// 満席フラグ設定
        /// </summary>
        /// <param name="areaCd"></param>
        /// <param name="flag"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetMansekiFlag(string areaCd, string flag)
        {
            var func = new Func<ActionResult>(() =>
            {
                var ret = Context.SC9L30302.SetMansekiFlag(CommonKey, areaCd, flag);
                return Json(ret);
            });

            return Wrapper(func);
        }

        /// <summary>
        /// TODOステータスの設定を行なう
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="category"></param>
        /// <returns></returns>
        public ActionResult SetTodoStatus(string rttId, string category)
        {
            var func = new Func<ActionResult>(() =>
            {
                int id;
                if (Int32.TryParse(rttId, out id))
                {
                    var ret = Context.SC9L30302.SetTodoStatus(CommonKey, id, category);

                    return Json(ret);
                }
                else
                {
                    return new EmptyResult();
                }
            });

            return Wrapper(func);
        }

        /// <summary>
        /// PUSH通知情報取得
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> GetPushNotificationInfo()
        {
            return await Task.Run(() =>
            {
                Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

                var idDict = new Dictionary<string, int>();
                var propDict = new Dictionary<string, string>();

                var addId = new Action<PushNotify.ID>(aId =>
                {
                    idDict[aId.ToString()] = (int)aId;
                });
                // 人エリア移動
                addId(PushNotify.ID.VISITOR_TENPO_POSITION);
                // 来店通知
                addId(PushNotify.ID.VISITOR_INCOMING);
                // 来店受付通知
                addId(PushNotify.ID.VISITOR_RECEPTION);
                // 非通知設定
                addId(PushNotify.ID.VISITOR_NOT_NOTIFY);
                // 担当者通知
                addId(PushNotify.ID.VISITOR_SET_SC_VISITOR);
                // 呈茶
                addId(PushNotify.ID.TEICYA_VISITOR);
                // 作業状況更新通知
                addId(PushNotify.ID.WORK_STATUS_UPDATE);
                // 洗車待ち時間更新
                addId(PushNotify.ID.WASH_WAIT_TIME_UPDATE);
                // 洗車ステータス更新
                addId(PushNotify.ID.WASH_STATUS_UPDATE);
                // 引渡時間変更通知
                addId(PushNotify.ID.DELIVERY_TIME_CHANGE);
                // 納車
                //addId(PushNotify.ID.NOSYA_REGISTER_CUSTOMER);
                //addId(PushNotify.ID.NOSYA_CANCEL_CUSTOMER);
                // 退店
                addId(PushNotify.ID.VISITOR_TENPO_OUT_VISITOR);
                // SCスケジュール変更
                addId(PushNotify.ID.SC_SCHEDULE_SET_VISITOR);
                // SMB
                //procID(PushNotify.ID.SMB_START_CUSTOMER_WIN);
                //procID(PushNotify.ID.SMB_COMP_CUSTOMER_WIN);
                //procID(PushNotify.ID.SMB_CHANGE_CUSTOMER_WIN);
                //procID(PushNotify.ID.SMB_DEL_CUSTOMER_WIN);
                // TODO管理
                addId(PushNotify.ID.VISITOR_TODO);
                //procID(PushNotify.ID.TODO_CHECK_REGISTER);
                //procID(PushNotify.ID.SAGYO_COMP_DETECT);
                //addId(PushNotify.ID.FULL_SEAT);
                // テーブルNo変更通知
                addId(PushNotify.ID.VISITOR_TENPO_TABLE);
                // 満席
                addId(PushNotify.ID.TENPO_AREA_FULL_VISITOR);
                // チップコピー通知
                addId(PushNotify.ID.VISITOR_CHIP_COPY_VISITOR);
                // 使用者変更通知
                addId(PushNotify.ID.VISITOR_MODIFY_USER);
                // 本人変更通知
                addId(PushNotify.ID.VISITOR_MODIFY_PERSON);
                // 顔写真紐づけ通知
                addId(PushNotify.ID.FACE_PHOTO_BIND);
                // 顧客詳細変更通知
                addId(PushNotify.ID.VISTOR_INFO_CHANGE_VISITOR_DETAL);
                /// 通知ID:3350  洗車待ち
                addId(PushNotify.ID.VISTOR_CARWASH_WAIT);
                /// 通知ID:3340  洗車中
                addId(PushNotify.ID.VISTOR_CARWASH_START);
                /// 通知ID:3360  洗車完了
                addId(PushNotify.ID.VISTOR_CARWASH_COMPLETE);
                /// 通知ID:3450  吹上待ち
                addId(PushNotify.ID.VISTOR_WIPEUP_WAIT);
                /// 通知ID:3440  吹上中
                addId(PushNotify.ID.VISTOR_WIPEUP_START);
                /// 通知ID:3460  吹上完了
                addId(PushNotify.ID.VISTOR_WIPEUP_COMPLETE);
                // 作業状況通知
                addId(PushNotify.ID.VEHICLE_WORK_STATUS);

                var addProp = new Action<string>(name =>
                {
                    propDict[name] = name;
                });
                addProp(PushNotify.KAISYA_CD);
                addProp(PushNotify.TENPO_CD);
                addProp(PushNotify.RTT_CD);
                addProp(PushNotify.CHIP_NO);
                addProp(PushNotify.SYAIN_CD);
                addProp(PushNotify.SC_OPERATION_KBN);
                addProp(PushNotify.TAREA_CD);
                addProp(PushNotify.INSTRUCT_KBN);
                addProp(PushNotify.MOVE_PREV_TENPO_AREA);
                addProp(PushNotify.MOVE_NEXT_TENPO_AREA);
                addProp(PushNotify.WORK_STATUS);
                addProp(PushNotify.WORK_DELAY_STATUS);
                addProp(PushNotify.VISITOR_ZAITEN_KB);
                addProp(PushNotify.TENPO_OUT_AREA);
                addProp(PushNotify.COUNT);

                Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
                return Json(new { ids = idDict, props = propDict }, JsonRequestBehavior.AllowGet);
            });
        }

        /// <summary>
        /// チップ削除
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult MergeChip(string rttId, string chipNo, string areaCd)
        {
            var func = new Func<ActionResult>(() =>
            {
                int id;
                int no;
                if (Int32.TryParse(rttId, out id) && Int32.TryParse(chipNo, out no))
                {
                    var ret = Context.SC9L30302.MergeChip(CommonKey, id, new Decimal(no), areaCd);

                    var l0context = new L0ServiceContext(FUNC_ID, Context);
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(CommonKey.KaisyaCd, CommonKey.TenpoCd, decimal.Parse(rttId), false);

                    return Json(ret);
                }
                else
                {
                    return new EmptyResult();
                }
            });
            return Wrapper(func);
        }

        [HttpPost]
        public ActionResult SendChipCopyNotify(string rttId, string tareaCd)
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

            decimal rtt;
            Decimal.TryParse(rttId, out rtt);
            var ret = Context.L3PushNotify.SendNotifyVisitorChipCopy(FUNC_ID, CommonKey, rtt, tareaCd);

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
            return Json(ret);
        }

        /// <summary>
        /// 所属店内エリアコード取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetAreaCode(string rttId, bool includeOut)
        {
            return await Task.Run(() =>
            {
                var func = new Func<ActionResult>(() =>
                {
                    int id;
                    if (Int32.TryParse(rttId, out id))
                    {
                        var ret = Context.SC9L30302.GetAreaCode(CommonKey, id, includeOut).Distinct();
                        return Json(ret);
                    }
                    else
                        return new EmptyResult();
                });
                return Wrapper(func);
            });
        }

        /// <summary>
        /// 同伴者画像リスト取得
        /// </summary>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cstmrId">メイン顧客ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetCompanionImage(string rttId, string cstmrId)
        {
            return await Task.Run(() =>
            {
                decimal id;
                decimal cstmr;
                if (Decimal.TryParse(rttId, out id) && Decimal.TryParse(cstmrId, out cstmr))
                {
                    var ret = Context.SC9L30302.GetCompanionImage(CommonKey, id, cstmr).ToList();
                    return Json(ret);
                }
                else
                    return Json(new string[] {});
            });
        }

        /// <summary>
        /// 車両の納車ステータスを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="rttId"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetVehicleNousyaStatus(decimal rtt, decimal? vcl)
        {
            var func = new Func<ActionResult>(() =>
            {
                var ret = Context.SC9L30302.GetVehicleNousyaStatus(CommonKey,rtt,vcl);
                if (ret == 1)             // ポップアップ表示
                {
                    return Json(true);
                }
                else 
                {
                    return Json(false);
                }
            });
            return await Task.Run(() =>
            {
                return Wrapper(func);
            });
        }

        /// <summary>
        /// 車両のステータスを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="rttId"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetVehicleStatus(List<SC9L30302_VehicleInfo> VehicleInfo)
        {

            List<SC9L30302_VehicleStatus> ret = new List<SC9L30302_VehicleStatus>();

            try
            {
                Log.Trace(CommonKey.StopWatchStart(string.Format("user:{0}", this.Context.UserId) + VehicleInfo.Select(o => string.Format(" rtt:{0} vcl:{1}", o.rttid, o.idVehicle))));

                // 車両のステータスを取得
                ret = Context.SC9L30302.GetVehicleStatus(CommonKey, VehicleInfo);

                Log.Trace(CommonKey.StopWatchEnd());
                return Json(ret);
            }
            catch (ArgumentException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ReturnCode.ERR_ARG);
            }
            catch (ApplicationException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ReturnCode.ERR_SEQUENCE);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                return Json(ReturnCode.ERR_SEQUENCE);
            }
        }

        #region private method

        /// <summary>
        /// レイアウト情報取得
        /// </summary>
        /// <returns></returns>
        private IEnumerable<Area> GetAreaLayoutRaw()
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));

            IEnumerable<Area> ret = null;
            try
            {
                var layoutId = GetLayoutId();
                ret = Context.SC9L30302.GetAreaLayout(CommonKey, layoutId);
                var l0context = new L0ServiceContext(FUNC_ID, Context);
                var available = l0context.TenpoAreaService.GetAreaCapacity(CommonKey.KaisyaCd, CommonKey.TenpoCd,
                    ret.Where(a => a.seatAvailableCategory != L3Constant.DB.KB_DISPCAPA.NONE).Select(a => a.areaCd).ToArray());
                if (available.Result == 0)
                {
                    foreach (var r in ret)
                    {
                        var seat = Array.Find(available.FreeAreaData, s => s.Cd == r.areaCd.Trim());
                        if (seat != null)
                        {
                            r.count = seat.UsingTable;
                            r.max = seat.UsingTable + seat.EmptyTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd));
            return ret;
        }

        /// <summary>
        /// トランザクション処理ラッパー
        /// </summary>
        /// <param name="action"></param>
        /// <param name="notify"></param>
        /// <returns></returns>
        private ActionResult Wrapper(Func<ActionResult> action, string param = "")
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, CommonKey.KaisyaCd, CommonKey.TenpoCd, action.Method.Name));

            try
            {
                CommonKey ck = new CommonKey();
                Log.Trace(ck.StopWatchStart(string.Format("user:{0}, {1}", this.Context.UserId, param)));

                Context.Start();

                var ret = action();

                Context.Success();

                Log.Trace(ck.StopWatchEnd());

                return ret;
            }
            catch (ArgumentException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Context.Abort();
                return Json(ReturnCode.ERR_ARG);
            }
            catch (ApplicationException ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Context.Abort();
                return Json(ReturnCode.ERR_SEQUENCE);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Context.Abort();
                return Json(ReturnCode.ERR_SEQUENCE);
            }
        }

        #endregion private method
    }
}
