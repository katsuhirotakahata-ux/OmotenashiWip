using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;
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

            CSTMR_DTO row = DbContext.SC9L30337.GetCustmrInfoRttChip(cp.cdKaisya, cp.cdTenpo, rttId, chipNo).FirstOrDefault();
            return row.ToChipModel(cp);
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

            foreach (CSTMR_DTO row in DbContext.SC9L30337.GetCustmrInfoTFloor(cp.cdKaisya, cp.cdTenpo, floor).Distinct())
            {
                yield return row.ToChipModel(cp);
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

            foreach (CSTMR_DTO row in DbContext.SC9L30337.GetCustmrInfoTArea(cp.cdKaisya, cp.cdTenpo, area).Distinct())
            {
                yield return row.ToChipModel(cp);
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

            foreach (CSTMR_DTO row in DbContext.SC9L30337.GetCustmrInfoRtt(cp.cdKaisya, cp.cdTenpo, rttId).Distinct())
            {
                yield return row.ToChipModel(cp);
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

            foreach (CSTMR_DTO row in DbContext.SC9L30337.GetCustmrInfoTAreaTable(cp.cdKaisya, cp.cdTenpo, area, table).Distinct())
            {
                yield return row.ToChipModel(cp);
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

        #endregion 取得系

        #region API呼び出し

        /// <summary>
        /// 店内お客様位置登録API呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public int MoveArea(CommonParameter cp, VisitorAreaInfo va, string prevTAreaCd)
        {
            Log.Trace(cp.TraceStart("MoveArea"));
            var ret = ServiceContext.VisitorAreaSetPosi.Set(cp.ToCommonKey(), va);


            return ret;
        }

        /// <summary>
        /// 店内お客様位置登録API呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public int MoveTable(CommonParameter cp, decimal rttId, int chipNo, string floor, string fromArea, string fromTable, string toArea, string toTable)
        {
            Log.Trace(cp.TraceProgress("MoveTable"));
            var va = new VisitorAreaInfo();
            va.RttCd = rttId;
            va.ChipNo = chipNo;
            va.TAreaCd = toArea;
            va.TSijiFlag = false;
            var ret = ServiceContext.VisitorAreaSetPosi.Set(cp.ToCommonKey(), va);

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
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            return l0context.VehicleWash.SetReservWashCancel(cp.cdKaisya, cp.cdTenpo, dto.CdVcl, dto.DdWashPlan, decimal.ToInt32(dto.NoWash));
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

            var l0Context = new L0ServiceContext(FUNC_ID);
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

            var l0Context = new L0ServiceContext(FUNC_ID);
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

    public static class SC9L30333Ex
    {
        public static SC9L30337Model ToChipModel(this CSTMR_DTO dto, CommonParameter cp)
        {
            var ret = new SC9L30337Model();
            ret.Id = dto.rttId;                                 // 来店通知ID
            ret.ChipType = dto.kbChip;                    // チップ区分
            ret.ChipNo = dto.noChip;                      // チップNo
            ret.MCustomerNo = dto.cdMCstmr;                     // 名義人顧客ID
            ret.VehicleId = dto.cdVcl;                          // 車両ID

            ret.CustomerNo = dto.cdCCstmr;                        // チップの顧客ID

            ret.FloorCode = dto.cdTFloor;                         // フロアコード
            ret.AreaCode = dto.cdTArea;                       // エリアコード
            ret.TableNo = dto.cdTableNo;                            // テーブルNo
            if (dto.mjKaoImage == null)
            {
                ret.ImagePath = PgConst.NO_IMAGE;                 // 顔イメージ
            }
            else
            {
                try
                {
                    ret.ImagePath =
                        ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE] + dto.mjKaoImage;
                }
                catch (Exception)
                {
                    ret.ImagePath = "~/" + dto.mjKaoImage;
                }
            }

            ret.Name = dto.mjOkyaku;                                 // お客様名称
            ret.Vehicle = dto.mjSyasyu;                             // 車種
            ret.Number = dto.noSeiri;                             // 登録番号
            ret.ScCode = dto.cdOutaiSc;                             // SC応対コード
            ret.ScName = dto.mjOutaiSc;                            // SC応対社員名称
            ret.Note = dto.mjNote;                                    // 特記事項
            ret.MjPurpose =
            (dto.cdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING) ? "" : dto.mjUMokuteki;              // 来店目的名称
            ret.InTime = dto.dtUketuke;                            // 受付時間
            ret.KentiTime = dto.dtKenti;                            // 検知時間
            ret.IsNew = dto.flNew == "1";                           // 新規お客様フラグ
            ret.IsOuted = (dto.flReturn == "1" ? true : false);     // 外出フラグ
            ret.IsWork = (dto.flWork == "1" ? true : false);        // サービス/洗車フラグ
            ret.IsCompleted = dto.kbWorkComp != "0";                  // 作業完了フラグ
            ret.IsNameColorChanged = dto.cstmrColor == "1";         // お客様文字色
            ret.IsCheckCompleted = dto.kbWorkDealy != "0";             // 作業完了チェックフラグ
            ret.IsCheckDelayed = dto.kbWorkComp == "1";                // 作業遅延チェックフラグ

            ret.WorkComp = ConvUtil.IsWorkComplete(dto.cdUMokuteki, // 各ステータスを判断して完了か確認
                                                   dto.cdMainteStatus, dto.cdWashStatus, dto.cdWipeStatus,
                                                   (dto.dtWashCancel == null ? true : false));

            // 入店時間
            ret.VisitingTime = dto.dtGmodori == null ? dto.dtKenti : dto.dtGmodori;

            // 受付時待ち外出区分
            ret.kbMatiGaisyutu = dto.kbMatiGaisyutu;
            // 戻り時間
            ret.RetTime = Util.ConvDbDate(dto.ddUModori, dto.tmUModori);
            ret.DdRetTime = dto.ddUModori;
            ret.tmRetTime = dto.tmUModori;

            // 作業完了時間
            ret.SagyoEd = Util.ConvDbDate(dto.DdSagyoEd, dto.TmSagyoEd);
            ret.DdSagyoEd = dto.DdSagyoEd;
            ret.TmSagyoEd = dto.TmSagyoEd;

            // 引き渡し予定時間
            ret.OutTime = Util.ConvDbDate(dto.ddHkyotei, dto.tmHkyotei);
            // 作業完了予定時間
            ret.dtWorkComp = dto.dtWorkComp;
            ret.WashCancel = dto.dtWashCancel != null ? true : false;

            // 呈茶チェックフラグ
            ret.IsCheckTeaTime = dto.kbTSiji == L3Constant.DB.KB_TSIJI.CHECKED;
            // 次回呈茶時間
            ret.NextTeaTime = dto.fuyoTeicya == "0" ? null : dto.dtNextTeicya;

            ret.IsCheckTeaTimeInfo = (dto.flTSiji == "1" ? true : false);   // 再呈茶遅延通知フラグ
            ret.IsCheckDelayedInfo = (dto.flWDelayPh == "1" ? true : false);  // 作業遅延報告通知フラグ
            ret.IsCheckCompletedInfo = (dto.flWCompPh == "1" ? true : false); // 作業完了報告通知フラグ
            //ret.ScCodeTea = dto.cdTSijiSc;                                  // 呈茶応対社員コード
            //ret.ScCodeDelayed = dto.cdWDelaySc;                             // 作業遅延報告社員コード
            //ret.ScCodeCompleted = dto.cdWCompSc;                            // 作業完了報告社員コード
            ret.MaintEndTime = dto.dtMaintEd;                               // 整備終了実績日時
            ret.WipeEndTime = dto.dtWipeEd;                                 // 拭き上げ終了実績日時
            ret.PurposeCode = dto.cdUMokuteki;

            // パラメータ取得
            double dtea = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.TEA_WARNING));
            double ddelay = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.DELAY_WARNING));
            double dcomp = Convert.ToDouble(cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.COMPLETE_WARNING));

            ret.ElapseTimeTea = (ret.NextTeaTime.HasValue ? ret.NextTeaTime.Value.AddMinutes(dtea) : ret.ElapseTimeTea);
            ret.ElapseTimeDelay = (ret.OutTime.HasValue ? ret.OutTime.Value.AddMinutes(ddelay) : ret.OutTime);
            if (ret.PurposeCode == Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
            {
                ret.ElapseTimeComplete = (ret.MaintEndTime.HasValue ? ret.MaintEndTime.Value.AddMinutes(dcomp) : ret.MaintEndTime);
            }
            else if (ret.PurposeCode == Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI.WASH || ret.PurposeCode == Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI.CLEANING)
            {
                ret.ElapseTimeComplete = (ret.WipeEndTime.HasValue ? ret.WipeEndTime.Value.AddMinutes(dcomp) : ret.WipeEndTime);
            }

            // 通知禁止
            ret.IsNotice = dto.IsNotice;

            // 申し送り
            ret.HasMemo = dto.CdTodoId == 1;  // 申し送り有無
            //ret.Memo = dto.MjMousi;             // 申し送り事項
            if (!string.IsNullOrEmpty(dto.MjMousi))
            {
                ret.Memo = dto.MjMousi;
                if (ret.IsNotice == L3Constant.DB_L2.FG_TUTIKINSI.NG)
                {
                    if (!string.IsNullOrEmpty(ret.Memo))
                    {
                        ret.Memo = dto.MjMousi.Replace("通知禁止", "");
                        ret.Memo = System.Text.RegularExpressions.Regex.Replace(ret.Memo, @",+", ",");
                        if (ret.Memo.Length > 1)
                        {
                            ret.Memo = ret.Memo.Substring(0, ret.Memo.Length - 1) + ret.Memo.Substring(ret.Memo.Length - 1).Replace(",", "");
                        }
                        else
                            ret.Memo = ret.Memo.Replace(",", "");
                    }
                }
            }


            // 来店目的無フラグ
            ret.IsWarningPurpose = (dto.cdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING ||
                                    dto.cdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH_UNFIX)
                                 ? true
                                 : false;

            // 呈茶お好み
            if (!string.IsNullOrEmpty(dto.MjRtMemo))
            {
                ret.Hasfavorite = true;
            }
            else
            {
                ret.Hasfavorite = false;
            }

            // 同伴者リストを作成
            var list = new List<SC9L30337Companion>();
            foreach (var i in Enumerable.Range(0, decimal.ToInt32(Math.Min(2, dto.companion))))
            {
                list.Add(new SC9L30337Companion());
            }
            ret.Companions = list;

            return ret;
        }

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
