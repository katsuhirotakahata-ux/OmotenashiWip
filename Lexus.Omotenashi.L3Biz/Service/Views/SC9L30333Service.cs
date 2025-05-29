using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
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


        #region 取得系

        /// <summary>
        /// お客様タブマスタ取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public SC9L30336Model GetTabMaster(CommonParameter cp)
        {
            Log.Trace(cp.TraceProgress("GetTabMaster"));
            var model = ServiceContext.L3Visitor.GetTabMaster(FUNC_ID, cp);
#if DEBUG
            model.Tabs = model.Tabs.Select(t =>
            {
                t.Address = t.Address.Replace("/L3", string.Empty);
                return t;
            }).ToList();
#endif
            return model;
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
            Log.Trace(cp.TraceProgress("GetLayout"));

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
            Log.Trace(cp.TraceProgress("GetButtons"));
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
            Log.Trace(cp.TraceProgress("GetLayoutId"));

            var layoutId = DbContext.Visitor.GetLayoutId(cp.cdKaisya, cp.cdTenpo, syainCd);
            if (layoutId == null)
                return "0";
            else
                return layoutId;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public SC9L30337Model GetChipArea(CommonParameter cp, decimal rttId, int chipNo)
        {
            Log.Trace(cp.TraceProgress("GetChipArea"));
            var dto = DbContext.SC9L30333.GetAreaCode(cp.cdKaisya, cp.cdTenpo, rttId, chipNo);
            return new SC9L30337Model()
            {
                AreaCode = dto.CdTenpoArea,
                TableNo = dto.NoTable
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public IEnumerable<Lexus.Omotenashi.L3Biz.Models.SC9L30333.Area> GetAreaData(CommonParameter cp, string floor)
        {
            Log.Trace(cp.TraceProgress("GetAreaData"));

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
            Log.Trace(cp.TraceProgress("GetFloorData"));

            var ret = DbContext.SC9L30333.GetFloorMaster(cp.cdKaisya, cp.cdTenpo, cdFloor);
            var result = new Floor();
            result.FloorCd = cdFloor;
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
            Log.Trace(cp.TraceProgress("GetVisitor"));

            SC9L30337Model row = ServiceContext.SC9L30337.GetChipCstmrInfo(cp, rttId, chipNo, "1");
            return row;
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
            Log.Trace(cp.TraceProgress("GetVisitorInFloor"));

            foreach (SC9L30337Model row in ServiceContext.SC9L30337.GetTFloorCstmrInfo(cp, floor, "1").Distinct())
            {
                yield return row;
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
            Log.Trace(cp.TraceProgress("GetVisitorInArea"));

            foreach (SC9L30337Model row in ServiceContext.SC9L30337.GetTAreaCstmrInfo(cp, area, "1").Distinct())
            {
                yield return row;
            }
        }

        /// <summary>
        /// 来店者情報取得(グループ単位)
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30337Model> GetVisitorGroup(CommonParameter cp, decimal rttId)
        {
            Log.Trace(cp.TraceProgress("GetVisitorGroup"));

            foreach (SC9L30337Model row in ServiceContext.SC9L30337.GetRttCstmrInfo(cp, rttId, "1").Distinct())
            {
                yield return row;
            }
        }

        /// <summary>
        /// テーブル単位取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="area"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30337Model> GetVisitorInTable(CommonParameter cp, string area, string table)
        {
            Log.Trace(cp.TraceProgress("GetVisitorInTable"));

            foreach (SC9L30337Model row in ServiceContext.SC9L30337.GetTAreaTableCstmrInfo(cp, area, table, "1").Distinct())
            {
                yield return row;
            }
        }

        public IEnumerable<SC9L30337Companion> GetCompanions(CommonParameter cp, decimal rttId, int chipNo)
        {
            Log.Trace(cp.TraceProgress("GetCompanions"));

            return DbContext.SC9L30333.GetCompanionList(cp.cdKaisya, cp.cdTenpo, rttId).Select(r => r.ToModel());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns>-1: 予約無し, 0以上: 洗車No</returns>
        public decimal GetFreeWash(CommonParameter cp, decimal rttId)
        {
            var dto = DbContext.Visitor.GetFreeWash(cp.cdKaisya, cp.cdTenpo, rttId);
            if (dto == null)
            {
                return -1;
            }
            else
            {
                return dto.NoWash;
            }
        }

        /// <summary>
        /// SCスタッフ表示区分取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns>0: 表示無し, 1: 表示あり</returns>
        public string GetKbShowSc(CommonParameter cp)
        {
            cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, ServiceContext));
            return cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.SC_STAFF_SHOW);
        }

        #endregion 取得系

        #region API呼び出し

        /// <summary>
        /// 店内お客様位置登録API呼び出し
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="va"></param>
        /// <param name="prevTAreaCd">移動前エリアコード</param>
        /// <param name="prevTAreaKb">移動前エリア区分</param>
        /// <returns></returns>
        public int MoveArea(CommonParameter cp, VisitorAreaInfo va, string prevTAreaCd, string prevTAreaKb)
        {
            Log.Trace(cp.TraceStart("MoveArea"));
            var ret = ServiceContext.VisitorAreaSetPosi.Set(cp, va);


            return ret;
        }

        /// <summary>
        /// 店内お客様位置登録API呼び出し
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsijiKb"></param>
        /// <param name="warningtype"></param>
        /// <param name="fteicyaflg"></param>
        /// <param name="floor"></param>
        /// <param name="fromArea"></param>
        /// <param name="fromAreaKb"></param>
        /// <param name="fromTable"></param>
        /// <param name="fromTeicyaAlertKb"></param>
        /// <param name="fromTeicyaAreaKb"></param>
        /// <param name="toArea"></param>
        /// <param name="toAreaKb"></param>
        /// <param name="toTable"></param>
        /// <param name="toTeicyaAlertKb"></param>
        /// <param name="toTeicyaAreaKb"></param>
        /// <returns></returns>
        public int MoveTable(CommonParameter cp, decimal rttId, int chipNo, string tsijiKb, string warningtype, string fteicyaflg, string floor,
                             string fromArea, string fromAreaKb, string fromTable, string fromTeicyaAlertKb, string fromTeicyaAreaKb,
                             string toArea, string toAreaKb, string toTable, string toTeicyaAlertKb, string toTeicyaAreaKb)
        {
            Log.Trace(cp.TraceProgress("MoveTable"));
            var va = new VisitorAreaInfo();
            va.RttCd = rttId;
            va.ChipNo = chipNo;
            va.KbTsiji = tsijiKb;
            va.WarningType = warningtype;
            va.FTeicyaFlg = fteicyaflg;
            va.TAreaCd = toArea;
            va.TAreaKb = toAreaKb;
            va.PrevTAreaCd = fromArea;
            va.PrevTAreaKb = fromAreaKb;
            va.TeicyaAlertKb = toTeicyaAlertKb;
            va.TeicyaAreaKb = toTeicyaAreaKb;
            va.PrevTeicyaAlertKb = fromTeicyaAlertKb;
            va.PrevTeicyaAreaKb = fromTeicyaAreaKb;

            va.TSijiFlag = false;
            var ret = ServiceContext.VisitorAreaSetPosi.Set(cp, va);

            var l0Context = new L0ServiceContext(FUNC_ID, ServiceContext);
            l0Context.TenpoAreaService.SetTenpoAreaInfo(cp.cdKaisya, cp.cdTenpo, rttId, chipNo, toArea, toTable);

            return ret;
        }

        /// <summary>
        /// チップコピー
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public int CopyChip(CommonParameter cp, decimal rttId, int chipNo, decimal cstmrId, string floorCd, string areaCd, string tableNo)
        {
            Log.Trace(cp.TraceProgress("CopyChip"));

            var copy = "0";

            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            var result = l0context.VisitorChipService.SetCopyChip(cp.cdKaisya, cp.cdTenpo, rttId, cstmrId, chipNo, copy, areaCd);
            l0context.TenpoAreaService.SetTenpoAreaInfo(cp.cdKaisya, cp.cdTenpo, rttId, result.CopyChipNo, areaCd, tableNo);

            return decimal.ToInt32(result.CopyChipNo);
        }

        /// <summary>
        /// チップ統合
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public int MergeChip(CommonParameter cp, decimal rttId, int chipNo, string floorCd, string areaCd)
        {
            Log.Trace(cp.TraceProgress("MergeChip"));

            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            var result = l0context.VisitorChipService.DelVisitorCopyChip(cp, rttId, chipNo);

            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 作業完了報告設定
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="delayCheck"></param>
        /// <param name="compCheck"></param>
        /// <returns></returns>
        public int SetWorkCompleteStatus(CommonParameter cp, decimal rttId, int chipNo, string delayCheck, string compCheck)
        {
            Log.Trace(cp.TraceProgress("SetWorkCompleteStatus"));
            var ret = ServiceContext.L3Visitor.SetWorkCompleteStatus(FUNC_ID, cp, rttId, delayCheck, compCheck);

            return ret;
        }

        /// <summary>
        /// 呈茶指示
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <returns></returns>
        public int SetTsiji(CommonParameter cp, decimal rttId, int chipNo, string tsiji)
        {
            Log.Trace(cp.TraceProgress("SetTsiji"));

            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            var sii = new ServingInstructInfo();
            sii.rttCd = rttId;
            sii.chipNo = chipNo;
            sii.instructKbn = tsiji;
            var ret = l0context.TeicyaService.SetSiji(cp.cdKaisya, cp.cdTenpo, new[] { sii });

            return ret;
        }

        /// <summary>
        /// 戻り時間設定
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="rtDate"></param>
        /// <returns></returns>
        public int SetReturnTime(CommonParameter cp, decimal rttId, string date, string time)
        {
            Log.Trace(cp.TraceProgress("SetReturnTime"));

            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            return int.Parse(l0context.NotifyVisitInfomationService.UpdateMatiGaisyutu(rttId, "2", date, time));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        public int CancelWash(CommonParameter cp, decimal rttId)
        {
            var dto = DbContext.Visitor.GetFreeWash(cp.cdKaisya, cp.cdTenpo, rttId);
            // おもてなし-1068対応
            if (dto == null)
            {
                // 退店確認ダイアログ表示中に、別の処理で対象レコードが変更され対象レコードが取得出来なくても、更新成功とみなし OK を返却する
                return (int)VehicleWashService.ReservErr.OK;
            }

            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            return l0context.VehicleWash.SetReservWashCancel(cp.cdKaisya, cp.cdTenpo, dto.CdVcl, dto.DdWashPlan, decimal.ToInt32(dto.NoWash));
        }

        /// <summary>
        /// 移動回数を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbTfloor">フロア区分</param>
        /// <param name="cdTfoor">フロアコード</param>
        /// <param name="cdTarea">エリアコード</param>
        /// <returns>回数</returns>
        public List<CountList> GetSeatCount(string cdKaisya, string cdTenpo, string kbTfloor, string cdTfoor, List<string> cdTarea)
        {
            try
            {
                List<CountList> countList = new List<CountList>();
                var dto = this.DbContext.SC9L30333.GetSeatCount(cdKaisya, cdTenpo, kbTfloor, cdTfoor, cdTarea);

                foreach (var item in dto)
                {
                    CountList data = new CountList
                    {
                        AreaCd = item.CdTarea,
                        TableId = item.CdTableNo,
                        Count = item.Count,
                    };

                    countList.Add(data);
                }
                return countList;
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                List<CountList> countList = new List<CountList>();
                return countList;
            }
        }

        /// <summary>
        /// 移動履歴を登録
        /// </summary>
        /// <param name="cp">共通パラメータ</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <param name="cdTfloor">フロアコード</param>
        /// <param name="chipNo">チップNO</param>
        /// <param name="kbTfloor">フロア区分</param>
        public void CreateMoveHistory(CommonParameter cp, decimal cdRtt, string cdTarea, string cdTableNo, string cdTfloor, string chipNo, string kbTfloor)
        {
            this.DbContext.SC9L30333.CreateMoveHistory(cp.cdKaisya, cp.cdTenpo, cdRtt, cdTarea, cdTableNo, cdTfloor, chipNo, kbTfloor);
        }

        /// <summary>
        /// 座席またはエリア使用情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbTfloor">フロア区分</param>
        /// <param name="cdTfloor">フロアコード</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <returns>座席使用情報</returns>
        public List<SeatList> GetSeatList(string cdKaisya, string cdTenpo, string kbTfloor, string cdTfloor, string cdTarea, string cdTableNo)
        {
            List<SeatList> seatList = new List<SeatList>();

            var dto = this.DbContext.SC9L30333.GetSeatList(cdKaisya, cdTenpo, kbTfloor, cdTfloor, cdTarea, cdTableNo);

            foreach (SC9L30333SeatList_DTO row in dto)
            {
                // 受付ステータスの値変換処理
                if (row.CdUkest == L2Constant.TVWL225TConst.CD_UKEST.Leaving)
                {
                    row.CdUkest = "退店";
                }
                else
                {
                    row.CdUkest = String.Empty;
                }
                // お客さま名漢字が取得できた場合
                if (!String.IsNullOrEmpty(row.KjOkyakum))
                {
                    // お客さま名漢字の値変換
                    if (row.KbRchip == L3Constant.DB.KB_RCHIP.CHILD)
                    {
                        row.KjOkyakum = row.KjOkyakum + "(同伴者)";
                    }
                }
                // お客さま名漢字がnullまたは空文字の場合
                else
                {
                    row.KjOkyakum = String.Empty;
                }

                SeatList data = new SeatList
                {
                    DtMove = row.DtMove.ToString("HH:mm"),
                    KjOkyakum = row.KjOkyakum,
                    KjTanscmei = row.KjTanscmei ?? String.Empty,
                    MjSyasyu = row.MjSyasyu ?? String.Empty,
                    MjNoToroku = row.KjRikusim + row.KbNosyasyu + " " + row.CdNogyotai + " " + row.NoNoseiri,
                    MjRtmokuteki = row.MjRtmokuteki,
                    CdUkest = row.CdUkest,
                };
                seatList.Add(data);
            }

            return seatList;
        }

        #region 個室予約
        /// <summary>
        /// 個室予約取得(全件取得)
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public List<PrivateRoomReservInfo> GetPrivateRoomReservAll(CommonParameter cp)
        {
            Log.Trace(cp.TraceStart());

            var list = new List<PrivateRoomReservInfo>();

            string FORMAT = "yyyy/MM/dd HH:mm";

            var l0Context = new L0ServiceContext(FUNC_ID, this.ServiceContext.HanbaitenCd);
            var fReserv = l0Context.FacilityReservationService.GetReservationInfo(cp.cdKaisya, cp.cdTenpo, DateTime.Now, null);

            var list3 = new List<PrivateRoomReservInfo>();
            foreach (var fr in fReserv)
            {
                var pr = new PrivateRoomReservInfo
                {
                    YoyakuCd = fr.CdYoyaku,
                    Name = fr.KjOkyakum,
                    TAreaCd = fr.CdTarea,
                    TableNo = fr.MjTableno,
                    StartDate = ((DateTime)Util.ConvDbDate(fr.DdKaisi, fr.DtKaisi)).ToString(FORMAT),
                    EndDate = ((DateTime)Util.ConvDbDate(fr.DdSyuryo, fr.DtSyuryo)).ToString(FORMAT)
                };
                list3.Add(pr);
            }
            // 施設コード、開始時間で並び替え
            list3 = list3.OrderBy(x => x.SisetuCd).ThenBy(x => x.StartDate).ToList();

            Log.Trace(cp.TraceEnd());
            return list3;
        }

        /// <summary>
        /// 個室予約情報取得(予約単位)
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="RttId"></param>
        /// <param name="YoyakuCds"></param>
        /// <returns></returns>
        public List<PrivateRoomReservInfo> GetPrivateRoomReserv(CommonParameter cp, string YoyakuCds)
        {
            Log.Trace(cp.TraceStart());

            string FORMAT = "yyyy/MM/dd HH:mm";

            // 戻り値リスト
            var list3 = new List<PrivateRoomReservInfo>();

            var yoyakuArr = YoyakuCds.Split(',');
            var yoyakuDeci = new Decimal[yoyakuArr.Length];
            for (int i = 0; i < yoyakuArr.Length; i++)
            {
                yoyakuDeci[i] = Decimal.Parse(yoyakuArr[i]);
            }

            var l0Context = new L0ServiceContext(FUNC_ID, this.ServiceContext.HanbaitenCd);
            var fReserv = l0Context.FacilityReservationService.GetReservationInfo(cp.cdKaisya, cp.cdTenpo, DateTime.Now, yoyakuDeci);

            foreach (var fr in fReserv)
            {
                var pi = new PrivateRoomReservInfo
                {
                    YoyakuCd = fr.CdYoyaku,
                    Name = fr.KjOkyakum,    // TODO: 姓、名、漢字は確認
                    TAreaCd = fr.CdTarea,
                    TableNo = fr.MjTableno,
                    StartDate = ((DateTime)Util.ConvDbDate(fr.DdKaisi, fr.DtKaisi)).ToString(FORMAT),
                    EndDate = ((DateTime)Util.ConvDbDate(fr.DdSyuryo, fr.DtSyuryo)).ToString(FORMAT)
                };
                list3.Add(pi);
            }

            // 予約が一件も取得できなかった場合
            if (list3.Count == 0)
            {
                foreach (var item in yoyakuDeci)
                {
                    list3.Add(new PrivateRoomReservInfo { YoyakuCd = item });
                }
            }

            // 施設コード、開始時間で並び替え
            list3 = list3.OrderBy(x => x.SisetuCd).ThenBy(x => x.StartDate).ToList();

            Log.Trace(cp.TraceEnd());
            return list3;
        }
        #endregion

        #region お客様検索
        /// <summary>
        /// お客様検索
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="target">検索種別</param>
        /// <param name="word">検索入力</param>
        /// <returns>検索結果情報</returns>
        public SC9L30342Model GetSearchCstmrInfo(CommonParameter cp, string target, string word)
        {
            Log.Trace(cp.TraceStart());
            SC9L30342Model ret = null;
            switch (target)
            {
                case "0":
                    ret = ServiceContext.SC9L30342.GetSearchCstmrInfo(cp, SC9L30342Service.SearchMode.CstmrName, word);
                    break;
                case "1":
                    ret = ServiceContext.SC9L30342.GetSearchCstmrInfo(cp, SC9L30342Service.SearchMode.NoSeiri, word);
                    break;
                default:
                    break;
            }
            Log.Trace(cp.TraceProgress(string.Format("Count of CstmrInfo: {0}", ret.searchCustomers.Count)));
            Log.Trace(cp.TraceEnd());
            return ret;
        }
        #endregion

        #endregion API呼び出し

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
                var rows = result.Height;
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
                rect.DispAreaNo = nums.Min();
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

    public static class SC9L30333Ex
    {
        public static SC9L30337Companion ToModel(this SC9L30333Companion_DTO dto)
        {
            var oneCmpn = new SC9L30337Companion();
            oneCmpn.CustomerNo = dto.cdCstmr;
            oneCmpn.ImagePath = (string.IsNullOrEmpty(dto.MjSkaoImg) ?
                PgConst.NO_IMAGE : ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE] + dto.MjSkaoImg);
            return oneCmpn;
        }
    }
}
