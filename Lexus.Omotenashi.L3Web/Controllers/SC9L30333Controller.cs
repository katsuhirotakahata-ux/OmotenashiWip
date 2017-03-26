using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30333Controller : BaseController<SC9L30333Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30333";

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
                }
                return _ck;
            }
        }

        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter CommonParam
        {
            get
            {
                StackFrame stackFrame = new StackFrame(1);
                return new CommonParameter(stackFrame.GetMethod().Name, CommonKey.KaisyaCd, CommonKey.TenpoCd);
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
                var floor = Request.Params["Floor"];
                if (floor == null)
                {
                    floor = "01";
                }
                return floor;
            }
        }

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
            // フロア
            var floorCd = FloorCd;
            Floor floor = Context.SC9L30333.GetFloorData(CommonParam, floorCd);

            var model = new SC9L30333Model();
            model.CdKaisya = CommonKey.KaisyaCd;
            model.CdTenpo = CommonKey.TenpoCd;
            model.ShowOutButton = floor.ShowOutButton;

            // タブ
            model.Tab = Context.SC9L30333.GetTabMaster(CommonParam);

            ViewBag.SC9L30336Model = model.Tab;

            // エリア取得
            model.Areas = Context.SC9L30333.GetAllAreaData(CommonParam, floorCd).ToList();

            // テーブル取得
            var tables = Context.L3Visitor.GetAreaTableMaster(FUNC_ID, CommonParam);
            foreach (var group in tables.GroupBy(t => t.Area))
            {
                var a = model.Areas.SingleOrDefault(row => row.Id == group.Key);
                if (null != a)
                {
                    var list = group.ToList();

                    a.Tables = list;
                }
            }

            // 来店者情報取得
            //var visitors = Context.SC9L30333.GetVisitorInFloor(CommonParam, floorCd);
            var visitors = new List<SC9L30337Model>();
            visitors.Add(new SC9L30337Model()
            {
                ChipNo = 1,
                Id = 1,
                ChipType = "1",
                Name = "テスト 名",
                AreaCode = "03",
                TableNo = "01"
            });
            foreach (var areaGroup in visitors.GroupBy(v => v.AreaCode))
            {
                foreach (var tableGroup in areaGroup.GroupBy(v => v.TableNo))
                {
                    var ga = model.Areas.SingleOrDefault(a => a.Id == areaGroup.Key);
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
                                var table = new Table();
                                table.Area = areaGroup.Key;
                                ga.Tables.Add(table);
                            }
                            ga.Tables[0].Chips = ga.Tables[0].Chips.Concat(tableGroup).ToList();
                        }
                    }
                }
            }

            // レイアウト取得
            var layoutId = Context.SC9L30333.GetLayoutId(CommonParam, UserInfo.CdSyain);
            model.Layout = Context.SC9L30333.GetLayout(CommonParam, floorCd, layoutId);
            foreach (var l in model.Layout.DispAreas)
            {
                var m = model.Areas.SingleOrDefault(a => a.Id == l.AreaCd);
                if (null != m)
                {
                    m.DispArea = l;
                }
            }

            // 移動ボタン取得
            model.Buttons = Context.SC9L30333.GetButtons(CommonParam, floorCd);

            return View(model);
        }

        /// <summary>
        /// エリア単位データ取得
        /// </summary>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public ActionResult GetAreaData(string areaCd)
        {
            // フロア
            var floorCd = FloorCd;

            // エリア取得
            var areas = Context.SC9L30333.GetAllAreaData(CommonParam, floorCd).ToList();

            // テーブル取得
            var tables = Context.L3Visitor.GetAreaTableMaster(FUNC_ID, CommonParam);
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
            var visitors = Context.SC9L30333.GetVisitorInArea(CommonParam, areaCd);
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
                                var table = new Table();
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

        /// <summary>
        /// テーブル単位データ取得
        /// </summary>
        /// <param name="areaCd"></param>
        /// <param name="tableId"></param>
        /// <returns></returns>
        public ActionResult GetTableData(string areaCd, string tableId)
        {
            return PartialView("Table", new Table());
        }

        /// <summary>
        /// チップ単位データ取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public ActionResult GetChipData(decimal rttId, decimal chipNo)
        {
            return PartialView("_SC9L30337", new SC9L30337Model());
        }

        /// <summary>
        /// お客様チップ移動
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult MoveVisitor(decimal rttId, int chipNo, string toArea, string fromArea)
        {
            var va = new VisitorAreaInfo();
            va.RttCd = decimal.ToInt32(rttId);
            va.ChipNo = chipNo;
            va.TAreaCd = toArea;
            va.TSijiFlag = false;

            var ret = Context.SC9L30333.MoveVisitor(CommonKey, va, fromArea);
            return Json(ret);
        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistOutside(decimal rttId, int chipNo, decimal cstmrId)
        {
            var ro = new RegistOutside();
            ro.RttCd = rttId;
            ro.ChipNo = chipNo;
            ro.CstmrCd = cstmrId;
            ro.ExistKbn = "1";

            var ret = Context.SC9L30333.RegistOutside(CommonKey, ro);

            return Json(ret);
        }
    }
}
