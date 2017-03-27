using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30333Service _SC9L30333 = null;

        public ISC9L30333Service SC9L30333
        {
            get { return _SC9L30333 ?? (_SC9L30333 = new SC9L30333Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public class SC9L30333Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30333Service
    {
        private readonly string FUNC_ID = "SC9L30333";

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30333Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// お客様タブマスタ取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public SC9L30336Model GetTabMaster(CommonParameter cp)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            return ServiceContext.L3Visitor.GetTabMaster(FUNC_ID, cp);
        }

        /// <summary>
        /// レイアウト設定取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="floor"></param>
        /// <param name="layoutId"></param>
        /// <returns></returns>
        public Layout GetLayout(CommonParameter cp, string floor, string layoutId)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var src = ServiceContext.L3Visitor.GetLayout(FUNC_ID, cp, floor, layoutId);
            return FormatDisplayLayout(src);
        }

        /// <summary>
        /// 表示ボタン取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        public IEnumerable<Button> GetButtons(CommonParameter cp, string floor)
        {
            return ServiceContext.L3Visitor.GetButtons(FUNC_ID, cp, floor);
        }

        /// <summary>
        /// レイアウト設定IDを取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public string GetLayoutId(CommonParameter cp, string syainCd)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var layoutId = DbContext.SC9L30302.GetLayoutId(cp.cdKaisya, cp.cdTenpo, syainCd);
            if (layoutId == null)
                return "0";
            else
                return layoutId;
        }

        /// <summary>
        /// 店内お客様位置登録API呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public int MoveVisitor(CommonParameter cp, VisitorAreaInfo va, string prevTAreaCd)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            var ret = ServiceContext.VisitorAreaSetPosi.Set(cp.ToCommonKey(), va);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="ro"></param>
        /// <returns></returns>
        public int RegistOutside(CommonParameter cp, RegistOutside ro)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var ret = ServiceContext.visitorTenpoOut.Set(cp.ToCommonKey(), ro);

            if (ret == ReturnCode.SUCCESS)
            {
                ServiceContext.L3PushNotify.SendNotifyVisitorTenpoOut(FUNC_ID, cp.ToCommonKey(), ro.RttCd, ro.ChipNo, ro.CstmrCd, ro.ExistKbn);
                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, UserId, "TenpoOut parms[rtt:" + ro.RttCd + " chipNo:" + ro.ChipNo + " cstmr:" + ro.CstmrCd + "]"));
                Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
                return ReturnCode.SUCCESS;
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// チップ統合
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public int MergeChip(CommonParameter cp, int rttId, decimal chipNo, string areaCd)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var integration = "1";

            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            var result = l0context.VisitorChipService.SetCopyChip(cp.cdKaisya, cp.cdTenpo, rttId, -1, chipNo, integration, areaCd);

            if (result.Result == ReturnCode.SUCCESS)
            {
                l0context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(cp.cdKaisya, cp.cdTenpo, rttId);
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public IEnumerable<Lexus.Omotenashi.L3Biz.Models.SC9L30333.Area> GetAreaData(CommonParameter cp, string floor)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetAreaData"));
            var result = ServiceContext.L3Visitor.GetAreas(FUNC_ID, cp, floor);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return result;
        }

        /// <summary>
        /// フロア情報取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public Floor GetFloorData(CommonParameter cp, string cdFloor)
        {
            var ret = DbContext.SC9L30333.GetFloorMaster(cp.cdKaisya, cp.cdTenpo, cdFloor);
            var result = new Floor();
            result.ShowOutButton = ret.FlTaiten == "1";
            return result;
        }

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public SC9L30337Model GetVisitor(CommonParameter cp, decimal rttId, int chipNo)
        {
            SC9L30333_DTO row = DbContext.SC9L30333.GetVisitor(FUNC_ID, cp.cdKaisya, cp.cdTenpo, rttId, chipNo);
            return new SC9L30337Model()
            {
                Id = row.CdRtt,
                ChipNo = row.NoRaitenChip,
                ChipType = row.KbRaitenChip,
                AreaCode = row.CdTenpoArea,
                TableNo = row.NoTable,
                ImagePath = string.IsNullOrEmpty(row.MjSkaoimg) ? "/image/common/facenoimage.jpg" : row.MjSkaoimg,
                InTime = row.DtUketsike,
                OutTime = Util.ConvDbDate(row.DdUmodori, row.TmUmodori),
                Name = row.KjSiyom,
                Number = row.NoNoseiri,
                Vehicle = row.MjSyasyu,
                Purpose = row.MjUmokuteki,
                Note = row.MjMem,
                IsNameColorChanged = false,
                IsOuted = false,
                NextTeaTime = null,
                CustomerNo = row.CdCstmr
            };
        }

        /// <summary>
        /// 来店者情報取得(フロア単位)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30337Model> GetVisitorInFloor(CommonParameter cp, string floor)
        {
            foreach (SC9L30333_DTO row in DbContext.SC9L30333.GetVisitorInFloor(FUNC_ID, cp.cdKaisya, cp.cdTenpo, floor))
            {
                yield return new SC9L30337Model()
                {
                    Id = row.CdRtt,
                    ChipNo = row.NoRaitenChip,
                    ChipType = row.KbRaitenChip,
                    AreaCode = row.CdTenpoArea,
                    TableNo = row.NoTable,
                    ImagePath = string.IsNullOrEmpty(row.MjSkaoimg) ? "/image/common/facenoimage.jpg" : row.MjSkaoimg,
                    InTime = row.DtUketsike,
                    OutTime = Util.ConvDbDate(row.DdUmodori, row.TmUmodori),
                    Name = row.KjSiyom,
                    Number = row.NoNoseiri,
                    Vehicle = row.MjSyasyu,
                    Purpose = row.MjUmokuteki,
                    Note = row.MjMem,
                    IsNameColorChanged = false,
                    IsOuted = false,
                    NextTeaTime = null,
                    CustomerNo = row.CdCstmr
                };
            }
        }

        /// <summary>
        /// 来店者情報取得(エリア単位)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30337Model> GetVisitorInArea(CommonParameter cp, string area)
        {
            foreach (SC9L30333_DTO row in DbContext.SC9L30333.GetVisitorInArea(FUNC_ID, cp.cdKaisya, cp.cdTenpo, area))
            {
                yield return new SC9L30337Model()
                {
                    Id = row.CdRtt,
                    ChipNo = row.NoRaitenChip,
                    ChipType = row.KbRaitenChip,
                    AreaCode = row.CdTenpoArea,
                    TableNo = row.NoTable,
                    ImagePath = string.IsNullOrEmpty(row.MjSkaoimg) ? "/image/common/facenoimage.jpg" : row.MjSkaoimg,
                    InTime = row.DtUketsike,
                    OutTime = Util.ConvDbDate(row.DdUmodori, row.TmUmodori),
                    Name = row.KjSiyom,
                    Number = row.NoNoseiri,
                    Vehicle = row.MjSyasyu,
                    Purpose = row.MjUmokuteki,
                    Note = row.MjMem,
                    IsNameColorChanged = false,
                    IsOuted = false,
                    NextTeaTime = null,
                    CustomerNo = row.CdCstmr
                };
            }
        }

        #region private method

        /// <summary>
        /// DB上の設定値から表示区画設定を整形
        /// </summary>
        /// <param name="dict"></param>
        /// <remarks>
        /// 以下のレイアウトを前提とする
        /// [ 0,       1,      2,      ... n]
        /// [ n + 1,   n + 2,  n + 3,  ... 2n]
        /// [ 2n + 1,  2n + 2, 2n + 3, ... 3n]
        /// </remarks>
        private Layout FormatDisplayLayout(IEnumerable<LayoutRaw> src)
        {
            var result = new Layout();
            result.Width = 5;   // 全体の列数
            result.Height = 6;  // 全体の行数

            foreach (var group in src.GroupBy(row => row.CdTArea))
            {
                var rect = new DispArea();
                group.OrderBy(i => i.NoDispArea);

                var cols = result.Width;
                var rows = result.Height ;
                List<List<bool>> map = new List<List<bool>>();
                foreach (var i in Enumerable.Range(0, rows))
                {
                    var row = new List<bool>();
                    foreach (var j in Enumerable.Range(0, cols))
                    {
                        row.Add(false);
                    }
                    map.Add(row);
                }

                // エリアの使用区画リストを取得
                var nums = group.Select(row => row.NoDispArea);
                rect.DispAreaNo = nums.First();
                // 使用セルをマーク
                foreach (var i in nums)
                {
                    map[i / cols][i % cols] = true;
                }

                // 行内の使用セル数をカウント
                var countUse = new Func<List<List<bool>>, int>(a =>
                {
                    var max = 1;
                    foreach (var row in a)
                    {
                        var count = row.Count(b => b);
                        if (count > max)
                        {
                            max = count;
                        }
                    }
                    return max;
                });

                // 縦横切替
                var pivot = new Func<List<List<bool>>, List<List<bool>>>(a =>
                {
                    var list = new List<List<bool>>();
                    foreach (var i in Enumerable.Range(0, cols))
                    {
                        var newRow = new List<bool>();
                        foreach (var j in Enumerable.Range(0, rows))
                        {
                            newRow.Add(a[j][i]);
                        }
                        list.Add(newRow);
                    }
                    return list;
                });

                var columnSpan = countUse(map);
                var rowSpan = countUse(pivot(map));

                rect.Height = rowSpan;
                rect.Width = columnSpan;
                rect.AreaCd = group.Key;
                result.DispAreas.Add(rect);
            }
            return result;
        }

        #endregion private method
    }
}
