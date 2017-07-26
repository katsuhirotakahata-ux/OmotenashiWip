using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Interface;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public class L3VisitorService : BaseService<L3ServiceContext, L3DbAccessContext>, IL3VisitorService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public L3VisitorService(L3ServiceContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 退店時のエラーコード
        /// </summary>
        public class TAITEN_CODE 
        {
            /// <summary>
            /// 0:OK
            /// </summary>
            public const string OK = "0000";

            /// <summary>
            /// 1:ERR
            /// </summary>
            public const string ERR = "0001";

            /// <summary>
            /// 2:RECEP_COMP_ERR
            /// </summary>
            public const string RECEP_COMP_ERR = "0002";
        }

        /// <summary>
        /// スタッフ行動マスタ取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30321Model.WorkCategory> GetStaffActions(string funcId, CommonKey ck)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart("L3Visitor", UserId));

            foreach (StaffActionM_DTO row in DbContext.Visitor.GetStaffActions(funcId, ck.KaisyaCd, ck.TenpoCd))
            {
                var item = new SC9L30321Model.WorkCategory(row.MjAction, row.KbAction, row.KbColor, row.KbDetail1, row.KbDetail2, row.NoOrder);
                yield return item;
            }
        }

        /// <summary>
        /// タブマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <returns></returns>
        public SC9L30336Model GetTabMaster(string funcId, CommonParameter cp)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart("L3Visitor", UserId));

            var result = new SC9L30336Model();
            foreach (TabM_DTO row in DbContext.Visitor.GetTabMaster(funcId, cp.cdKaisya, cp.cdTenpo))
            {
                var tab = new TabItem(row.CdVtab, row.MjVtab, row.MjVtabUrl);
                switch (row.KbBadge)
                {
                    case L3Constant.DB.KB_BADGE.OUT:
                        var count = ServiceContext.L3Visitor.GetOutVisitors(funcId, cp, "03", true, false).ToArray().Count();
                        if (count > 0)
                        {
                            tab.Badge = count.ToString();
                        }
                        break;
                }
                result.Tabs.Add(tab);
            }
            return result;
        }

        /// <summary>
        /// レイアウトマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="floor"></param>
        /// <param name="layout"></param>
        /// <returns></returns>
        public IEnumerable<LayoutRaw> GetLayout(string funcId, CommonParameter cp, string floor, string layout)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart("L3Visitor", UserId));

            foreach (VisitorDispAreaM_DTO row in DbContext.Visitor.GetLayoutMaster(funcId, cp.cdKaisya, cp.cdTenpo, floor, layout))
            {
                yield return new LayoutRaw(row.CdFloor, row.CdClass, row.CdLayout, row.CdTarea);
            }
        }

        /// <summary>
        /// 店内フロア移動ボタンマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        public IEnumerable<Button> GetButtons(string funcId, CommonParameter cp, string floor)
        {
            Log.Trace(cp.TraceProgress("L3Visitor"));

            foreach (ButtonM_DTO row in DbContext.Visitor.GetButtonMaster(funcId, cp.cdKaisya, cp.cdTenpo, floor))
            {
                yield return new Button(row.CdMVBtn, row.MjMVBtn, row.CdMoveToFloor, row.CdMVTFArea, row.KbMVBtn, row.MjImgBtn);
            }
        }

        /// <summary>
        /// 店内エリアマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        public IEnumerable<Lexus.Omotenashi.L3Biz.Models.SC9L30333.Area> GetAreas(string funcId, CommonParameter cp, string floor)
        {
            foreach (TenpoAreaM_DTO row in DbContext.Visitor.GetAreaMaster(funcId, cp.cdKaisya, cp.cdTenpo, floor))
            {
                var area =  new Lexus.Omotenashi.L3Biz.Models.SC9L30333.Area();
                area.Id = row.CdTarea;
                area.Name = row.MjTaname;
                area.Category = row.KbTarea;
                area.DispCapaMode = row.KbDispCapacity;
                yield return area;
            }
        }

        /// <summary>
        /// テーブルマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public IEnumerable<Lexus.Omotenashi.L3Biz.Models.SC9L30333.Table> GetAreaTableMaster(string funcId, CommonParameter cp)
        {
            foreach (TenpoAreaTableM_DTO row in DbContext.Visitor.GetAreaTableMaster(funcId, cp.cdKaisya, cp.cdTenpo))
            {
                yield return new Lexus.Omotenashi.L3Biz.Models.SC9L30333.Table()
                {
                    Id = row.NoTable,
                    Name = row.TableDispName,
                    Area = row.CdTarea
                };
            }
        }

        /// <summary>
        /// 完了ステータス設定
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="delay"></param>
        /// <param name="report"></param>
        /// <returns></returns>
        public int SetWorkCompleteStatus(string funcId, CommonParameter cp, decimal rttId, string delay, string report)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(funcId, UserId));

            var dto = new TodoHistoryT_DTO(funcId, UserId);
            if (delay == "1") 
            {
                dto.KbYotei = delay;
            }
            if (report == "1") 
            {
                dto.KbKanryo = report;
            }
            dto.CdKaisya = cp.cdKaisya;
            dto.CdTenpo = cp.cdTenpo;
            dto.CdRtt = rttId;

            var now = DateTime.Now;
            dto.DtSakusei = now;
            dto.DtKosin = now;

            dto.CdSksisya = UserId;
            dto.CdKsnsya = UserId;
            dto.CdSksikino = funcId;
            dto.CdKsnkino = funcId;

            Log.Trace(LogUtil.SqlTraceTimeStart(funcId, UserId, dto.TableName + "-CountRow"));
            var count = DbContext.CountRow<TodoHistoryT_DTO>(dto, false, DbContext.TransactionHolder.Transaction);
            Log.Trace(LogUtil.SqlTraceTimeEnd(funcId, UserId, dto.TableName + "-CountRow"));

            if (count == 0)
            {
                dto.flWCompPh = "0";
                dto.flWDelayPh = "0";
                if (delay == "0")
                {
                    dto.KbYotei = "0";
                }
                if (report == "0")
                {
                    dto.KbKanryo = "0";
                }
                DbContext.Insert<TodoHistoryT_DTO>(dto, false, DbContext.TransactionHolder.Transaction);
            }
            else
            {
                DbContext.Update<TodoHistoryT_DTO>(dto, false, DbContext.TransactionHolder.Transaction);
            }
            //ServiceContext.L3PushNotify.SendNotifyTodo(funcId, cp.ToCommonKey(), rttId);

            Log.Trace(LogUtil.FuncTraceTimeEnd(funcId, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// フロア内顧客取得
        /// </summary>
        public IEnumerable<dynamic> GetFloorVisitors(string funcId, CommonParameter cp, string floorCd, bool onlyMain, bool onlyToday)
        {
            var dto = DbContext.Visitor.GetFloorVisitors(cp.cdKaisya, cp.cdTenpo, floorCd, onlyMain, onlyToday);
            return dto;
        }

        /// <summary>
        /// 外出顧客取得
        /// </summary>
        public IEnumerable<dynamic> GetOutVisitors(string funcId, CommonParameter cp, string floorCd, bool onlyMain, bool onlyToday)
        {
            var dto = DbContext.Visitor.GetOutVisitors(cp.cdKaisya, cp.cdTenpo, floorCd, onlyMain, onlyToday);
            return dto;
        }


        #region 退店/退店キャンセル
        /// <summary>
        /// 退店処理
        /// </summary>
        /// <returns></returns>
        public string SetTaiten(CommonParameter cp, RegistOutside taitenInfo) 
        { 
            L0ServiceContext l0context = new L0ServiceContext(ServiceContext.ProgramId, ServiceContext);

            // チップ情報を取得する
            TVWL310TModel L310TModel = l0context.TVWL310TService.GetTable(cp.cdKaisya, cp.cdTenpo, taitenInfo.RttCd, taitenInfo.ChipNo);
            taitenInfo.ExistKbn = L310TModel.kbRChip;

            // 退店処理
            Log.Trace(cp.TraceProgress("visitorTenpoOut.Set.Add"));
            string TaitenRet = this.ServiceContext.visitorTenpoOut.SetTaiten(cp, taitenInfo);
            if (TaitenRet != VisitorTenpoOutService.TAITEN_CODE_API.OK) 
                return TAITEN_CODE.RECEP_COMP_ERR;

            // メインチップ処理
            if (L310TModel.kbRChip == L3Constant.DB.KB_RCHIP.PARENT)
            {
                // SC応対クリア
                Log.Trace(cp.TraceProgress("SetScOutaiCancel"));
                ServiceContext.scStaff.SetScOutaiCancel(cp, taitenInfo.RttCd);

                // 退店処理(予約)
                Log.Trace(cp.TraceProgress("ReservationsCustomer.Leave"));
                l0context.ReservationsCustomer.Leave(taitenInfo.RttCd);

                // 退店処理(来店)
                Log.Trace(cp.TraceProgress("NotifyVisitInfomationService.Leave"));
                l0context.NotifyVisitInfomationService.Leave(taitenInfo.RttCd, DateTime.Now, PgConst.UketsukeTaitenCalcel.TAITEN);
            }

            return TAITEN_CODE.OK;

        }

        /// <summary>
        /// 退店通知
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="taitenInfo"></param>
        /// <returns></returns>
        public void NotifyTaiten(string funcid, CommonParameter cp, RegistOutside ro) 
        {
            // 退店通知
            ServiceContext.L3PushNotify.SendNotifyVisitorTenpoOut(funcid, cp, ro.RttCd, ro.ChipNo, ro.CstmrCd, ro.ExistKbn);

            // SC在店設定変更通知
            if (ro.kbRChip == L3Constant.DB.KB_RCHIP.PARENT)
            {
                ServiceContext.L3PushNotify.SendNotifyScScheduleSet(funcid, cp);
            }

            // 顧客情報更新通知
            var l0context = new L0ServiceContext(funcid, ServiceContext);
            l0context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(cp.cdKaisya, cp.cdTenpo, ro.RttCd);

        }

        /// <summary>
        /// 退店処理キャンセル
        /// </summary>
        /// <returns></returns>
        public string SetTaitenCancel(CommonParameter cp, RegistOutside taitenInfo)
        {
            L0ServiceContext l0context = new L0ServiceContext(ServiceContext.ProgramId, ServiceContext);

            // チップ情報を取得する
            Log.Trace(cp.TraceProgress("visitorTenpoOut.Set.Cancel"));
            TVWL310TModel L310TModel = l0context.TVWL310TService.GetTable(cp.cdKaisya, cp.cdTenpo, taitenInfo.RttCd, taitenInfo.ChipNo);

            // 退店処理
            int TaitenRet = this.ServiceContext.visitorTenpoOut.Set(cp, taitenInfo);
            if (TaitenRet != 0) return TAITEN_CODE.RECEP_COMP_ERR;

            // メインチップ以外はここで終了
            if (L310TModel.kbRChip != L3Constant.DB.KB_RCHIP.PARENT)
            {
                // 退店処理(予約)
                Log.Trace(cp.TraceProgress("ReservationsCustomer.LeaveCancel"));
                l0context.ReservationsCustomer.LeaveCancel(taitenInfo.RttCd);
            }

            return TAITEN_CODE.OK;

        }
        #endregion
        
        /// <summary>
        /// レイアウト設定IDを取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public string GetLayoutId(CommonKey ck, string syainCd)
        {
            var layoutId = DbContext.Visitor.GetLayoutId(ck.KaisyaCd, ck.TenpoCd, syainCd);
            if (layoutId == null)
                return "0";
            else
                return layoutId;
        }
    }
}
