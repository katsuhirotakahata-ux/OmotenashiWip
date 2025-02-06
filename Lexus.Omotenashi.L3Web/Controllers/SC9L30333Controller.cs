using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Models.ScStaff;
using Lexus.Omotenashi.L3Biz.Service;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30333Controller : BaseController<SC9L30333Model>
    {
        #region プロパティ
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30333";

        private CommonParameter _cp = null;
        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter CommonParam
        {
            get
            {
                if (_cp == null)
                {
                    StackFrame stackFrame = new StackFrame(1);
                    _cp = new CommonParameter(stackFrame.GetMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
                }
                return _cp;
            }
        }

        /// <summary>
        /// フロアコード
        /// </summary>
        private string FloorCd
        {
            get
            {
                // フロア
                var floor = Request.Params[PgConst.QueryParams.Floor];
                if (floor != null)
                {
                    Session[PgConst.QueryParams.Floor] = floor;
                    return floor;
                }
                else if (Session[PgConst.QueryParams.Floor] != null)
                {
                    return (string)Session[PgConst.QueryParams.Floor];
                }
                else
                {
                    return "01";
                }
            }
        }
        #endregion プロパティ

        #region 定数
        /// <summary>
        /// エラーコード(戻り値)
        /// </summary>
        private const int RET_ERROR = -1;

        /// <summary>
        /// エラーコード(一意制約エラー)
        /// </summary>
        private const int DB_DUPLICATE = -2;
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Controller()
            : base(new SC9L30333Model())
        {
        }
        #endregion

        //
        // GET: /SC9L30333/

        public ActionResult Index()
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                // 設定値を取得する
                cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, Context));

                // フロア
                var floorCd = FloorCd;
                Floor floor = Context.SC9L30333.GetFloorData(cp, floorCd);

                var model = new SC9L30333Model();
                model.CdKaisya = cp.cdKaisya;
                model.CdTenpo = cp.cdTenpo;
                model.FloorCd = FloorCd;
                model.ShowOutButton = floor.ShowOutButton;

                // エリア取得
                model.Areas = Context.SC9L30333.GetAreaData(cp, floorCd).ToList();

                // テーブル取得
                var tables = Context.L3Visitor.GetAreaTableMaster(FUNC_ID, cp);
                foreach (var group in tables.GroupBy(t => t.Area))
                {
                    var a = model.Areas.SingleOrDefault(row => row.Id == group.Key);
                    if (null != a)
                    {
                        var list = group.ToList();

                        a.Tables = list;
                    }
                }

                // レイアウト取得
                var layoutId = Request.Params[PgConst.QueryParams.Layout] ?? "0";
                model.Layout = Context.SC9L30333.GetLayout(cp, floorCd, layoutId);
                foreach (var l in model.Layout.DispAreas)
                {
                    var m = model.Areas.SingleOrDefault(a => a.Id == l.AreaCd);
                    if (null != m)
                    {
                        m.DispArea = l;
                    }
                }

                // 移動ボタン取得
                model.Buttons = Context.SC9L30333.GetButtons(cp, floorCd);

                cp.GetSettingMaster(PgConst.L03, new L0ServiceContext(FUNC_ID, Context));
                model.AutoRefreshInterval = cp.GetDbSettingInt(PgConst.L03, L3Constant.CD_SETTING.AUTO_REFRESH_INTERVAL) ?? 10;

                //洗車管理機能有無の情報取得
                cp.GetSettingMaster(L3Constant.L00, new L0ServiceContext(FUNC_ID, Context));
                model.WashManage = cp.GetDbSettingVal(L3Constant.L00, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);
                
                //SCスタッフ表示区分取得
                model.KbShowSC = Context.SC9L30333.GetKbShowSc(cp);

                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(cp.TraceProgress(ex.ToString()));
                return View(new SC9L30333Model());
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// エリア単位データ取得
        /// </summary>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public ActionResult GetAreaData(string areaCd)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart(areaCd));

            try
            {
                // 設定値を取得する
                L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
                cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
                cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);


                // フロア
                var floorCd = FloorCd;

                // エリア取得
                var areas = Context.SC9L30333.GetAreaData(cp, floorCd).ToList();

                // テーブル取得
                var tables = Context.L3Visitor.GetAreaTableMaster(FUNC_ID, cp);
                foreach (var group in tables.GroupBy(t => t.Area))
                {
                    var a = areas.SingleOrDefault(row => row.Id == group.Key);
                    if (null != a)
                    {
                        var list = group.ToList();

                        a.Tables = list;
                    }
                }

                // 来店者情報取得
                var visitors = Context.SC9L30333.GetVisitorInArea(cp, areaCd);
                foreach (var areaGroup in visitors.GroupBy(v => v.AreaCode))
                {
                    foreach (var tableGroup in areaGroup.GroupBy(v => v.TableNo))
                    {
                        var ga = areas.SingleOrDefault(a => a.Id == areaGroup.Key);
                        if (ga != null)
                        {
                            if (ga.DispCapaMode != L3Constant.DB.KB_DISPCAPA.NONE)
                            {
                                var gt = ga.Tables.SingleOrDefault(t => t.Id == tableGroup.Key);
                                if (gt != null)
                                {
                                    gt.Chips = tableGroup.ToList();
                                }
                            }
                            else
                            {
                                if (ga.Tables.Count() == 0)
                                {
                                    var table = new Lexus.Omotenashi.L3Biz.Models.SC9L30333.Table();
                                    table.Area = areaGroup.Key;
                                    ga.Tables.Add(table);
                                }
                                ga.Tables[0].Chips = ga.Tables[0].Chips.Concat(tableGroup).ToList();
                            }
                        }
                    }
                }
                return PartialView("Area", areas.First());
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return new EmptyResult();
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// テーブル単位データ取得
        /// </summary>
        /// <param name="areaCd"></param>
        /// <param name="tableId"></param>
        /// <returns></returns>
        public ActionResult GetTableData(string areaCd, string tableId)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart(areaCd));

            try
            {
                // 設定値を取得する
                L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
                cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
                cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);

                var tables = Context.L3Visitor.GetAreaTableMaster(FUNC_ID, cp);
                var table = new Lexus.Omotenashi.L3Biz.Models.SC9L30333.Table();
                table.Area = areaCd;
                table.Id = tableId;
                table.Chips = Context.SC9L30333.GetVisitorInTable(cp, areaCd, tableId).ToList();
                return PartialView("Table", table);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return new EmptyResult();
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// チップ単位データ取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetChipData(decimal rttId, int chipNo)
        {
            if (Request.IsAjaxRequest())
            {
                var cp = CommonParam;
                Log.Trace(cp.TraceStart());

                SC9L30337Model model = null;
                try
                {
                    // 設定値を取得する
                    var l0context = new L0ServiceContext(FUNC_ID, Context);
                    cp.GetSettingMaster(L3Constant.L00, l0context);
                    cp.GetSettingMaster(L3Constant.L03, l0context);

                    // 削除済みか確認する
                    var dbService = new TVWL310TService(l0context);
                    var dto = dbService.GetTable(cp.cdKaisya, cp.cdTenpo, rttId, chipNo);
                    if (dto.kbDelete != "0" || dto.ddTaiten.HasValue)
                        return new EmptyResult();

                    model = Context.SC9L30333.GetVisitor(cp, rttId, chipNo);
                    if (model.Id == 0)
                    {
                        // 再検索
                        var dto2 = dbService.GetTable(cp.cdKaisya, cp.cdTenpo, rttId, chipNo);
                        if (dto2.kbDelete == "0" && !dto2.ddTaiten.HasValue)
                        {
                            var forLogCdTableNo = dto.cdTableNo == null ? "<null>" : dto.cdTableNo;
                            var forLogCdTableNo2 = dto2.cdTableNo == null ? "<null>" : dto2.cdTableNo;

                            // 1度消えて復活した場合※ほぼ発生しないと思われるが退店→復元のタイミングが合えば発生する？
                            throw new ArgumentException(string.Format(
                                "来店者情報取得失敗: 来店通知ID={0}, チップ番号={1}, 店内エリアコード=[{2} -> {3}], テーブルNo=[{4} -> {5}]"
                                , rttId, chipNo
                                , dto.cdTArea, dto2.cdTArea
                                , forLogCdTableNo, forLogCdTableNo2));
                        }
                        else
                        {
                            return new EmptyResult();
                        }
                    }

                    return PartialView("_SC9L30337", model);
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
            else
            {
                return new EmptyResult();
            }
        }

        /// <summary>
        /// 全来店者情報取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetAllVisitor(string floorCd)
        {
            if (Request.IsAjaxRequest() && !string.IsNullOrEmpty(floorCd))
            {
                var cp = CommonParam;
                Log.Trace(cp.TraceStart());

                try
                {
                    // 設定値を取得する
                    L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
                    cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
                    cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);

                    // 来店者情報取得
                    var visitors = Context.SC9L30333.GetVisitorInFloor(cp, floorCd);

                    var model = new Chips();

                    model.List = visitors.ToList();

                    return PartialView("Chips", model);
                }
                catch (Exception ex)
                {
                    Log.Error(cp.TraceProgress(ex.ToString()));
                    return new EmptyResult();
                }
                finally
                {
                    Log.Trace(cp.TraceEnd());
                }
            }
            else
            {
                return new EmptyResult();
            }
        }

        /// <summary>
        /// 来店単位データ取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetVisitorGroup(decimal rttId)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                // 設定値を取得する
                L0ServiceContext l0SerivceContext = new L0ServiceContext(FUNC_ID, Context);
                cp.GetSettingMaster(L3Constant.L00, l0SerivceContext);
                cp.GetSettingMaster(L3Constant.L03, l0SerivceContext);

                // 来店者情報取得
                var visitors = Context.SC9L30333.GetVisitorGroup(cp, rttId);

                var model = new Chips();

                model.List = visitors.ToList();

                return PartialView("Chips", model);
            }
            catch (Exception ex)
            {
                Log.Error(cp.TraceProgress(ex.ToString()));
                return new EmptyResult();
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// 同伴者リスト取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetCompanionData(decimal rttId, int chipNo)
        {
            if (Request.IsAjaxRequest())
            {
                var cp = CommonParam;
                Log.Trace(cp.TraceStart());

                try
                {
                    // 設定値を取得する
                    cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, Context));

                    var model = new SC9L30337Model();
                    model.Id = rttId;
                    model.ChipNo = chipNo;
                    model.Companions = Context.SC9L30333.GetCompanions(cp, rttId, chipNo);

                    return PartialView("_SC9L30337_PopUp", model);
                }
                catch (Exception ex)
                {
                    Log.Error(cp.TraceProgress(ex.ToString()));
                    return new EmptyResult();
                }
                finally
                {
                    Log.Trace(cp.TraceEnd());
                }
            }
            else
            {
                return new EmptyResult();
            }
        }

        /// <summary>
        /// チップの所属エリアを取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetChipArea(decimal rttId, int chipNo)
        {
            if (Request.IsAjaxRequest())
            {
                var cp = CommonParam;
                Log.Trace(cp.TraceStart());

                try
                {
                    // 設定値を取得する
                    cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, Context));

                    SC9L30337Model model = Context.SC9L30333.GetChipArea(cp, rttId, chipNo);

                    return Json(model);
                }
                catch (Exception ex)
                {
                    Log.Error(cp.TraceProgress(ex.ToString()));
                    return new EmptyResult();
                }
                finally
                {
                    Log.Trace(cp.TraceEnd());
                }
            }
            else
            {
                return new EmptyResult();
            }
        }

        /// <summary>
        /// お客様チップ移動
        /// </summary>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップNo</param>
        /// <param name="tsijiKb">呈茶指示区分</param>
        /// <param name="warningtype">アラート状態</param>
        /// <param name="fteicyaflg">初回呈茶フラグ</param>
        /// <param name="toArea">エリアコード</param>
        /// <param name="toAreaKb">エリア区分</param>
        /// <param name="toTeicyaAlertKb">呈茶アラート区分</param>
        /// <param name="toTeicyaAreaKb">呈茶同一エリア区分</param>
        /// <param name="fromArea">移動前エリアコード</param>
        /// <param name="fromAreaKb">移動前エリア区分</param>
        /// <param name="fromTable"></param>
        /// <param name="fromTeicyaAlertKb">移動前呈茶アラート区分</param>
        /// <param name="fromTeicyaAreaKb">移動前呈茶同一エリア区分</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult MoveArea(decimal rttId, int chipNo, string tsijiKb, string warningtype, string fteicyaflg,
            string toArea, string toAreaKb, string toTeicyaAlertKb, string toTeicyaAreaKb,
            string fromArea, string fromAreaKb, string fromTable, string fromTeicyaAlertKb, string fromTeicyaAreaKb)
        {
            var cp = CommonParam;
            // 設定値を取得する
            cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, Context));

            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();

                var va = new VisitorAreaInfo();
                va.RttCd = rttId;
                va.ChipNo = chipNo;
                va.KbTsiji = tsijiKb;
                va.WarningType = warningtype;
                va.FTeicyaFlg = fteicyaflg;
                va.TAreaCd = toArea;
                va.TSijiFlag = false;
                va.TAreaKb = toAreaKb;
                va.TeicyaAlertKb = toTeicyaAlertKb;
                va.TeicyaAreaKb = toTeicyaAreaKb;
                va.PrevTAreaCd = fromArea;
                va.PrevTAreaKb = fromAreaKb;
                va.PrevTeicyaAlertKb = fromTeicyaAlertKb;
                va.PrevTeicyaAreaKb = fromTeicyaAreaKb;

                var ret = Context.SC9L30333.MoveArea(cp, va, fromArea, fromAreaKb);

                // エリア区分が店内エリアの場合
                if (toAreaKb == L3Constant.DB.KB_TAREA.TENPO_AREA)
                {
                    try
                    {
                        Context.SC9L30333.CreateMoveHistory(cp, rttId, toArea, string.Empty, FloorCd, chipNo.ToString(), L3Constant.DB.KB_FLOOR.NORMAL);
                    }
                    catch (Exception ex)
                    {
                        Context.Abort();

                        Log.Error(cp.TraceProgress(ex.ToString()));
                        return Json(-2);
                    }
                }

                Context.Success();

                if (ret == ReturnCode.SUCCESS)
                {
                    // 人エリア移動通知
                    var l3context = new L3ServiceContext(FUNC_ID);
                    l3context.L3PushNotify.SendNotifyVisitorPos(FUNC_ID, cp.ToCommonKey(), va.RttCd, va.ChipNo, FloorCd, fromArea, FloorCd, va.TAreaCd, null);
                    // 顧客情報更新通知
                    var l0context = new L0ServiceContext(FUNC_ID, l3context);
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(cp.cdKaisya, cp.cdTenpo, va.RttCd, va.ChipNo, fromArea, fromTable);
                }

                return Json(ret);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Context.Abort();
                return Json(RET_ERROR);
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// テーブル移動
        /// </summary>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップNo</param>
        /// <param name="tsijiKb">呈茶指示区分</param>
        /// <param name="warningtype">アラート状態</param>
        /// <param name="fteicyaflg">初回呈茶フラグ</param>
        /// <param name="toArea">エリアコード</param>
        /// <param name="toAreaKb">エリア区分</param>
        /// <param name="toTable">テーブルNo</param>
        /// <param name="toTeicyaAlertKb">呈茶アラート区分</param>
        /// <param name="toTeicyaAreaKb">呈茶同一エリア区分</param>
        /// <param name="fromArea">移動前エリアコード</param>
        /// <param name="fromAreaKb">移動前エリア区分</param>
        /// <param name="fromTable">移動前テーブルNo</param>
        /// <param name="fromTeicyaAlertKb">移動前呈茶アラート区分</param>
        /// <param name="fromTeicyaAreaKb">移動前呈茶同一エリア区分</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult MoveTable(decimal rttId, int chipNo, string tsijiKb, string warningtype, string fteicyaflg,
            string toArea, string toAreaKb, string toTable, string toTeicyaAlertKb, string toTeicyaAreaKb,
            string fromArea, string fromAreaKb, string fromTable, string fromTeicyaAlertKb, string fromTeicyaAreaKb)
        {
            var cp = CommonParam;

            // 設定値を取得する
            cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, Context));

            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();

                var ret = Context.SC9L30333.MoveTable(cp, rttId, chipNo, tsijiKb, warningtype, fteicyaflg,  FloorCd, 
                                                      fromArea, fromAreaKb, fromTable, fromTeicyaAlertKb, fromTeicyaAreaKb,
                                                      toArea, toAreaKb, toTable, toTeicyaAlertKb, toTeicyaAreaKb);

                try
                {
                    Context.SC9L30333.CreateMoveHistory(cp, rttId, toArea, toTable, FloorCd, chipNo.ToString(), L3Constant.DB.KB_FLOOR.NORMAL);
                }
                catch (Exception ex)
                {
                    Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                    Context.Abort();
                    return Json(-2);
                }
                Context.Success();

                if (ret == ReturnCode.SUCCESS)
                {
                    // 人エリア移動通知
                    var l3context = new L3ServiceContext(FUNC_ID);
                    l3context.L3PushNotify.SendNotifyVisitorPos(FUNC_ID, cp.ToCommonKey(), rttId, chipNo, FloorCd, fromArea, FloorCd, toArea, toTable);
                    // 顧客情報更新通知
                    var l0context = new L0ServiceContext(FUNC_ID, l3context);
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(cp.cdKaisya, cp.cdTenpo, rttId, chipNo, fromArea, fromTable);
                }

                return Json(ret);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Context.Abort();
                return Json(RET_ERROR);
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// フロア移動
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsijiKb"></param>
        /// <param name="warningtype"></param>
        /// <param name="fteicyaflg"></param>
        /// <param name="toFloor"></param>
        /// <param name="toArea"></param>
        /// <param name="toAreaKb"></param>
        /// <param name="fromArea"></param>
        /// <param name="fromAreaKb"></param>
        /// <param name="fromTable"></param>
        /// <param name="chipType"></param>
        /// <param name="btnKb"></param>
        /// <param name="outDate"></param>
        /// <param name="outTime"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult MoveFloor(decimal rttId, int chipNo, string tsijiKb, string warningtype, string fteicyaflg,
            string toFloor, string toArea, string toAreaKb, 
            string fromArea, string fromAreaKb, string fromTable, 
            string chipType, string btnKb, string outDate, string outTime)
        {
            var cp = CommonParam;
            // 設定値を取得する
            cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, Context));

            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();

                var l0context_wash = new L0ServiceContext(FUNC_ID, Context);

                var va = new VisitorAreaInfo();
                va.RttCd = rttId;
                va.ChipNo = chipNo;
                va.TAreaCd = toArea;
                va.TSijiFlag = false;
                va.KbTsiji = tsijiKb;
                va.WarningType = warningtype;
                va.FTeicyaFlg = fteicyaflg;
                WashWaitInfo washInfo = new WashWaitInfo();
                washInfo.Result = (int)VehicleWashService.RetakeErr.Err;

                // SC紐づけフラグ
                bool ScClear = (btnKb == L3Constant.DB.KB_MVBTN.OUT && chipType == L3Constant.DB.KB_RCHIP.PARENT);

                // フロア移動
                var ret = Context.SC9L30333.MoveArea(cp, va, fromArea, fromAreaKb);

                if (btnKb == L3Constant.DB.KB_MVBTN.OUT)
                {
                    var retDate = new DateTime();
                    var isValidDate = DateTime.TryParse(String.Format("{0} {1}", outDate, outTime), out retDate);

                    // おもてなし-1278 add start 戻り時間変更判定
                    var result = l0context_wash.VisitorChipService.JudgeChangeReturnDate(cp.cdKaisya, cp.cdTenpo, rttId, outDate.Replace("/", ""), System.Text.RegularExpressions.Regex.Replace(outTime, ":|-", ""));
                    // おもてなし-1278 add end

                    // 戻り時間登録
                    ret = Context.SC9L30333.SetReturnTime(cp, rttId, outDate.Replace("/", ""), System.Text.RegularExpressions.Regex.Replace(outTime, ":|-", ""));

                    if (ScClear)
                    {
                        // SC紐づけ解除
                        ret = l0context_wash.ScStaffControlService.SetScOutaiCancel(cp, rttId);

                        // 外出時洗車枠取り直し
                        if (isValidDate)
                        {
                            // おもてなし-1278 add start 戻り時間変更判定
                            if (result)
                            {
                            // おもてなし-1278 add end 戻り時間変更判定
                                washInfo = l0context_wash.VehicleWash.SetReservWashRetake(cp, rttId, retDate);
                                ret = washInfo.Result;
                            // おもてなし-1278 add start 戻り時間変更判定
                            }
                            // おもてなし-1278 add end 戻り時間変更判定
                        }
                    }
                    try
                    {
                        Context.SC9L30333.CreateMoveHistory(cp, rttId, toArea, string.Empty, toFloor, chipNo.ToString(), L3Constant.DB.KB_FLOOR.OUTSIDE);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                        Context.Abort();
                        return Json(-2);
                    }

                }
                else
                {
                    try
                    {
                        Context.SC9L30333.CreateMoveHistory(cp, rttId, toArea, string.Empty, toFloor, chipNo.ToString(), L3Constant.DB.KB_FLOOR.RECEPTION);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                        Context.Abort();
                        return Json(-2);
                    }
                }

                Context.Success();

                if (ret == ReturnCode.SUCCESS)
                {
                    // 人エリア移動通知
                    var l3context = new L3ServiceContext(FUNC_ID);
                    l3context.L3PushNotify.SendNotifyVisitorPos(FUNC_ID, cp.ToCommonKey(), va.RttCd, va.ChipNo, FloorCd, fromArea, toFloor, va.TAreaCd, null);
                    // 顧客情報更新通知
                    var l0context = new L0ServiceContext(FUNC_ID, l3context);
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(cp.cdKaisya, cp.cdTenpo, va.RttCd, va.ChipNo, fromArea, null);

                    // SC紐づけ変更
                    if (ScClear)
                    {
                        // SC在店設定変更通知
                        Context.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, cp);

                        // 洗車ボード：3300
                        //// パラメータ作成
                        if (washInfo.Result == (int)VehicleWashService.RetakeErr.OK)
                        {
                            Dictionary<string, string> param = new Dictionary<string, string>();
                            param.Add("TUTI", rttId.ToString());
                            l0context.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "3300", param);
                        }
                    }
                }

                return Json(ret);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                Context.Abort();
                return Json(RET_ERROR);
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistOutside(decimal rttId, int chipNo, decimal cstmrId, string chipType)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();
                var ro = new RegistOutside();
                ro.RttCd = rttId;
                ro.ChipNo = chipNo;
                ro.CstmrCd = cstmrId;
                ro.ExistKbn = "1";
                ro.kbRChip = chipType;

                // 退店処理
                var ret = Context.L3Visitor.SetTaiten(cp, ro);

                Context.Success();

                if (ret == L3VisitorService.TAITEN_CODE.OK)
                {
                    // コンテキスト再生成
                    var l3context = new L3ServiceContext(FUNC_ID);
                    l3context.L3PushNotify.SendNotifyTaiten(FUNC_ID, cp, ro.RttCd, ro.ChipNo, ro.CstmrCd, ro.ExistKbn, ro.kbRChip);

                    // ReservationBoard_Push
                    var l0context = new L0ServiceContext(FUNC_ID);
                    l0context.SendNotifyUpdateReservationInfo.Leave(cp.cdKaisya, cp.cdTenpo);
                }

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

        /// <summary>
        /// チップコピー
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <param name="areaCd"></param>
        /// <param name="areaKb">エリア区分</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CopyChip(decimal rttId, int chipNo, decimal cstmrId, string areaCd, string tableNo, string areaKb)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();
                var ret = Context.SC9L30333.CopyChip(cp, rttId, chipNo, cstmrId, FloorCd, areaCd, tableNo);
                // エリア区分が店内エリアの場合
                if (areaKb == L3Constant.DB.KB_TAREA.TENPO_AREA)
                {
                    try
                    {
                        Context.SC9L30333.CreateMoveHistory(cp, rttId, areaCd, tableNo, FloorCd, L3Constant.DB.KB_RCHIP.CHILD, L3Constant.DB.KB_FLOOR.NORMAL);
                    }
                    catch (Exception ex)
                    {
                        Context.Abort();

                        Log.Error(cp.TraceProgress(ex.ToString()));
                        return Json(-2);
                    }
                }
                Context.Success();

                if (ret > 0)
                {
                    // コンテキスト再生成
                    // お客様行先管理へのPush通知
                    var l3context = new L3ServiceContext(FUNC_ID);
                    l3context.L3PushNotify.SendNotifyVisitorChipCopy(FUNC_ID, cp, rttId, ret, FloorCd, areaCd, tableNo, "0");

                    var l0context = new L0ServiceContext(FUNC_ID, l3context);
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(cp.cdKaisya, cp.cdTenpo, rttId, ret, L3Constant.DB.KB_RCHIP.CHILD);
                }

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

        /// <summary>
        /// チップ統合
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <param name="tableNo"></param>
        /// <param name="fromArea">移動前エリアコード</param>
        /// <param name="fromTable">移動前テーブルコード</param> 
        /// <param name="areaKb">エリア区分</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult MergeChip(decimal rttId, int chipNo, string areaCd, string tableNo, string fromArea, string fromTable, string areaKb)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                var floor = FloorCd;
                var createMove = false;

                Context.Start();
                var ret = Context.SC9L30333.MergeChip(cp, rttId, chipNo, floor, areaCd);

                // エリア区分が店内エリアの場合
                if (areaKb == L3Constant.DB.KB_TAREA.TENPO_AREA)
                {
                    // 移動前のエリアまたはテーブルが移動後と同様の場合座席履歴を登録しない
                    if (fromArea != areaCd || fromTable != tableNo)
                    {
                        try
                        {
                            Context.SC9L30333.CreateMoveHistory(cp, rttId, areaCd, tableNo, FloorCd, L3Constant.DB.KB_RCHIP.CHILD, L3Constant.DB.KB_FLOOR.NORMAL);
                            createMove = true;
                        }
                        catch (Exception ex)
                        {
                            Context.Abort();
                            Log.Error(cp.TraceProgress(ex.ToString()));
                            return Json(new {returnCode = -2, isCreateMove = false});
                        }
                    }
                }
                Context.Success();

                if (ret == ReturnCode.SUCCESS)
                {
                    // お客様行先管理へのPush通知
                    var l3context = new L3ServiceContext(FUNC_ID);
                    l3context.L3PushNotify.SendNotifyVisitorChipCopy(FUNC_ID, cp, rttId, chipNo, floor, areaCd, null, "1");

                    var l0context = new L0ServiceContext(FUNC_ID, l3context);
                    l0context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(cp.cdKaisya, cp.cdTenpo, rttId);
                }

                return Json(new { returnCode = ret, isCreateMove = createMove });
            }
            catch (Exception ex)
            {
                Context.Abort();

                Log.Error(cp.TraceProgress(ex.ToString()));
                return Json(new { returnCode = -1, isCreateMove = false});
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// 作業報告完了
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="delayCheck"></param>
        /// <param name="compCheck"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetWorkCompleteStatus(decimal rttId, int chipNo, string delayCheck, string compCheck)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            var ret = RET_ERROR;

            try
            {
                Context.Start();
                
                // 作業完了報告登録
                ret = Context.SC9L30333.SetWorkCompleteStatus(cp, rttId, chipNo, delayCheck, compCheck);
                
                Context.Success();

                string kbn = null;
                if (delayCheck == "0" && compCheck == "1")
                {
                    kbn = "0";
                }
                else if (delayCheck == "1" && compCheck == "0")
                {
                    kbn = "1";
                }

                var l3context = new L3ServiceContext(FUNC_ID);
                if (ReturnCode.SUCCESS == ret)
                {
                    l3context.L3PushNotify.SendNotifyWorkCompletedReport(FUNC_ID, cp, rttId, chipNo, kbn);
                }

                string watchKbn = compCheck == "1" && delayCheck == "0" ? "1"
                                : compCheck == "0" && delayCheck == "1" ? "2"
                                                                        : "0";
                if (watchKbn != "-1")
                {
                    // AppleWatchへ作業完了通知を送信する
                    l3context.L3PushNotify.SendNotifyWorkCompletedReportWatch(FUNC_ID, cp, rttId, chipNo, watchKbn);
                }

                return Json(ret);
            }
            catch (Exception ex)
            {
                // 一意制約違反でcatchされた場合はデータ重複エラーのエラーコードをセットする
                if (ex.Message.Contains(PgConst.OracleErrCode.UniqueConstraint))
                {
                    ret = DB_DUPLICATE;
                }

                switch (ret)
                {
                    case DB_DUPLICATE:    // ORA-00001:一意制約違反
                        Log.Info(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                        break;
                    default:
                        Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                        break;
                }

                this.Context.Abort();

                return Json(ret);
            }
            finally
            {
                Log.Trace(cp.TraceEnd());
            }
        }

        /// <summary>
        /// 再呈茶指示
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CheckTsiji(decimal rttId, int chipNo)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();
                var ret = Context.SC9L30333.SetTsiji(cp, rttId, chipNo, L3Constant.DB.KB_TSIJI.CHECKED);
                Context.Success();

                if (ReturnCode.SUCCESS == ret)
                {
                    var l3context = new L3ServiceContext(FUNC_ID);
                    l3context.L3PushNotify.SendNotifyWorkCompletedReport(FUNC_ID, cp, rttId, chipNo, "2");

                    // AppleWatchへ再呈茶完了通知を送信する
                    l3context.L3PushNotify.SendNotifyWorkCompletedReportWatch(FUNC_ID, cp, rttId, chipNo, "3");
                }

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

        /// <summary>
        /// 洗車枠存在確認
        /// </summary>
        /// <param name="rttId">来店通知ID</param>
        /// <returns>1以上:確保済みの洗車No,0:洗車枠無し,-1:エラー,-2:受付未完了</returns>
        [HttpPost]
        public ActionResult GetFreeWash(decimal rttId)
        {
            Log.Trace(CommonParam.TraceStart());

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
                    ret = Context.SC9L30332.GetFreeWash(CommonParam, rttId);
                }

                return Json(ret);
            }
            catch (Exception ex)
            {
                Log.Error(CommonParam.TraceProgress(ex.ToString()));
                return Json(-1);
            }
            finally
            {
                Log.Trace(CommonParam.TraceEnd());
            }
        }

        [HttpPost]
        public ActionResult CancelWash(decimal rttId)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();
                var ret = Context.SC9L30333.CancelWash(cp, rttId);
                Context.Success();

                // 洗車ボードへ通知送信
                Dictionary<string, string> param = new Dictionary<string, string>();
                param.Add("TUTI", rttId.ToString());
                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID);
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

        /// <summary>
        /// 座席使用情報取得
        /// </summary>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetSeatList(string cdTfloor, string cdTarea, string cdTableNo)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();
                    var ret = Context.SC9L30333.GetSeatList(cp.cdKaisya, cp.cdTenpo, L3Constant.DB.KB_FLOOR.NORMAL, FloorCd, cdTarea, cdTableNo);
                Context.Success();

                return Json(ret);
            }
            catch (Exception ex)
            {
                Context.Abort();
                Log.Error(cp.TraceProgress(ex.ToString()));
                return Json(RET_ERROR);
            }
            finally
            {
                Log.Trace(CommonParam.TraceEnd());
            }
        }

        #region 個室予約
        /// <summary>
        /// 個室予約全件取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetPrivateRoomReservAll()
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                var reservList = Context.SC9L30333.GetPrivateRoomReservAll(cp);
                return Json(reservList);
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
        /// 個室予約1件取得
        /// </summary>
        /// <param name="RttId"></param>
        /// <param name="YoyakuCds"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetPrivateRoomReserv(string YoyakuCds)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                var reserv = Context.SC9L30333.GetPrivateRoomReserv(cp, YoyakuCds);
                return Json(reserv);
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
        #endregion

        #region お客様検索
        /// <summary>
        /// お客様検索
        /// </summary>
        /// <param name="target"></param>
        /// <param name="word"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetSearchCstmrInfo(string target, string word)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                var ret = Context.SC9L30333.GetSearchCstmrInfo(cp, target, word);

                //return Json(ret);
                return PartialView("_SC9L30342", ret);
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
        #endregion

        #region スタッフ情報
        /// <summary>
        /// SC情報取得
        /// </summary>
        [HttpPost]
        public ActionResult GetScInfo()
        {
            // 共通パラメータ
            var cp = CommonParam;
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
            var cp = CommonParam;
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
                        L3ServiceContext l3context = new L3ServiceContext(FUNC_ID);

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
            var cp = CommonParam;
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
                        L3ServiceContext l3context = new L3ServiceContext(FUNC_ID);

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
            var cp = CommonParam;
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
                    L3ServiceContext l3context = new L3ServiceContext(FUNC_ID);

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
            var cp = CommonParam;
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

                return PartialView("_SC9L30918",ret);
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
            L0ServiceContext context = new L0ServiceContext(FUNC_ID);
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
            L0ServiceContext context = new L0ServiceContext(FUNC_ID);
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

        /// <summary>
        /// エラーメッセージ取得
        /// </summary>
        /// <param name="division">メッセージ区分</param>
        /// <param name="param">機能名</param>
        /// <param name="info">補足情報</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetErrorMessage(int division, string param, string info)
        {
            var msg = WebUtil.GetErrorMessage(division, param, info);
            return Json(msg);
        }

        /// <summary>
        /// 移動回数を取得
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetMoveCount()
        {
            var cp = CommonParam;
            // エリア取得
            var areas = Context.SC9L30333.GetAreaData(cp, FloorCd).ToList();
            // テーブル取得
            var tables = Context.L3Visitor.GetAreaTableMaster(FUNC_ID, cp);
            foreach (var group in tables.GroupBy(t => t.Area))
            {
                var model = areas.SingleOrDefault(row => row.Id == group.Key);
                if (null != model)
                {
                    // 各テーブルに移動した回数を設定
                    foreach (var i in group)
                    {
                        i.SitCount = this.Context.SC9L30333.GetSeatCount(cp.cdKaisya, cp.cdTenpo, L3Constant.DB.KB_FLOOR.NORMAL, FloorCd, i.Area, i.Id).ToString();
                    }

                    model.Tables = group.ToList();
                }
            }

            // エリアの移動回数取得
            foreach (var area in areas)
            {
                if (area.Category == L3Constant.DB.KB_TAREA.TENPO_AREA && area.Tables.Count == 0)
                {
                    area.MoveCount = this.Context.SC9L30333.GetSeatCount(cp.cdKaisya, cp.cdTenpo, L3Constant.DB.KB_FLOOR.NORMAL, FloorCd, area.Id, null).ToString();
                }
                else
                {
                    area.MoveCount = "0";
                }
            }
            return Json(areas);
        }
    }
}
