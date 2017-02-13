using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VehicleWashService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashService
    {
        #region 変数
        #endregion

        #region 定数
        private const string FUNC_ID = "AC9L30914";
        private const string CANCEL_PLAN = "1";          // 計画から削除
        private const string CANCEL_RAITEN = "2";        // 来店から削除
        private const string CANCEL_RECEPT = "3";        // 受付から削除

        /// <summary>
        /// 洗車計画Type
        /// </summary>
        public enum WashListType 
        { 
            WashAppleWatch = 0 ,            // AppleWatchのリスト取得
            WashReserv,                     // 予約の洗車枠を取得情報
            WashWaitTime,                   // 洗車待ち時間取得
            WashWaitTimeAndGetFreeFrame     // 洗車待ち時間取得 ＋ 無料の洗車枠取得
        }

        /// <summary>
        /// 予約エラー
        /// </summary>
        public enum ReservErr
        {
            OK = 0,
            FreeReservErr = 1
        }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleWashService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        #region  待ち時間取得
        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <returns>洗車待ち時間(分)</returns>
        public int GetWashWaitTime(string cdKaisya, string cdTenpo)
        {
#if DEBUG
            // stub
            return 90;
#else
            return 0;
#endif
        }
        #endregion

        #region 予約登録
        /// <summary>
        /// 無料洗車予約 + 待ち時間取得
        /// </summary>
        public WashWaitInfo SetFreeReservWash(string cdKaisya, string cdTenpo)
        {
#if DEBUG
            // stub
            var dto = new TVWL315T_DTO();
            dto.CdKaisya = cdKaisya;
            dto.CdTenpo = cdTenpo;
            dto.KbReserv = L3Constant.DB.KB_RESERV.FREE;
            var cnt = DbContext.VehicleWash.SetReserv(dto);
            return new WashWaitInfo()
            {
                Result = 0,
                WaitTime = 90,
                WashDate = DateTime.Now.ToString("yyyyMMdd"),
                WashNo = dto.NoWash,
                WashStartTime = DateTime.Now,
                WashEndTime = DateTime.Now.AddMinutes(10)
            };
#else
            return new WashWaitInfo();
#endif
        }

        /// <summary>
        /// サービス洗車予約(SMB予約用)
        /// </summary>
        /// <returns>0:成功 -1:失敗</returns>
        public int SetReservWashSMB(string cdKaisya, string cdTenpo, decimal cdYoyaku, decimal cdVcl, DateTime WashCompTime) 
        {
#if DEBUG
            // stub
            var dto = new TVWL315T_DTO();
            dto.CdKaisya = cdKaisya;
            dto.CdTenpo = cdTenpo;
            dto.CdVcl = cdVcl;
            dto.CdYoyaku = cdYoyaku;
            dto.DdWashPlan = WashCompTime.ToString("yyyyMMdd");
            var cnt = DbContext.VehicleWash.SetReserv(dto);
            return 0;
#else
            return 0;
#endif
        }

        /// <summary>
        /// サービス洗車予約(おもてなし用)
        /// </summary>
        public WashWaitInfo SetReservWash(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId, DateTime WashCompTime) 
        {
#if DEBUG
            // stub
            return new WashWaitInfo()
            {
                Result = 0,
                WashNo = 1,
                WaitTime = 90,
                WashDate = WashCompTime.ToString("yyyyMMdd"),
                WashStartTime = WashCompTime.AddMinutes(-10),
                WashEndTime = WashCompTime
            };
#else
            return new WashWaitInfo();
#endif
        }

        /// <summary>
        /// 無料の予約を登録する
        /// </summary>
        private WashWaitInfo SetFreeReservWash(VehicleWashReservationInfo Data, WashWaitInfo washData)
        {
            // 洗車予約を登録する
            TVWL315T_DTO dto = new TVWL315T_DTO();
            dto.CdKaisya = Data.cdKaisya;
            dto.CdTenpo = Data.cdTenpo;
            dto.DdWashPlan = washData.WashEndTime.ToString("yyyyMMdd");
            dto.NoWash = GetNextWashNo(dto.CdKaisya, dto.CdTenpo, dto.DdWashPlan);
            dto.CdVcl = Data.cdVcl;
            dto.CdYoyaku = Data.yoyakuId;
            dto.CdRtt = Data.rttId;
            dto.KbReserv = L3Constant.DB.KB_RESERV.FREE;
            dto.KbLink = L3Constant.DB.KB_LINK.OMOTENASHI;
            dto.KbScSupport = L3Constant.DB.KB_SCSUPPORT.NONE;
            dto.DtWorkComp = washData.WashEndTime;
            dto.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;

            // 作業実績番号を取得する
            int? workActNo = this.DbContext.VehicleWash.GetNowWorkActNo(dto.CdKaisya, dto.CdVcl);
            if (workActNo == null)
            {
                throw new ApplicationException(string.Format("DB UpDate Error (GetNowWorkActNo:Get work No Error) param:cdkaisya:{0}, cdVcl:{1}", dto.CdKaisya, dto.CdVcl));
            }

            // 洗車予約を登録する
            this.DbContext.VehicleWash.SetReserv(dto);

            // 車両ステータスに洗車予約情報を登録する
            this.DbContext.VehicleWash.UpdateReservCancelVehicleStatus(dto.CdKaisya, dto.CdTenpo, "1", dto.CdVcl,null, dto.DdWashPlan, dto.NoWash);

            // 車両作業実績にに洗車予約情報を登録する
            this.DbContext.VehicleWash.UpdateReservCancelWorkActual(dto.CdKaisya, dto.CdTenpo, "1", dto.CdVcl, (int)workActNo, dto.DdWashPlan, dto.NoWash);

            washData.WashNo = dto.NoWash;
            return washData;
        }

        /// <summary>
        /// 固定の予約を登録する
        /// </summary>
        private WashWaitInfo SetFixedReservWash(VehicleWashReservationInfo Data, WashWaitInfo washData, WashInfoDTO wData)
        {
            // 洗車予約を登録する
            TVWL315T_DTO dto = new TVWL315T_DTO();
            dto.CdKaisya = Data.cdKaisya;
            dto.CdTenpo = Data.cdTenpo;
            dto.DdWashPlan = washData.WashEndTime.ToString("yyyyMMdd");
            dto.NoWash =  GetNextWashNo(dto.CdKaisya, dto.CdTenpo, dto.DdWashPlan);
            dto.CdVcl = Data.cdVcl;
            dto.CdYoyaku = Data.yoyakuId;
            dto.CdRtt = Data.rttId;
            dto.KbReserv = L3Constant.DB.KB_RESERV.RESERV;
            dto.KbLink = Data.kbLink;
            dto.KbScSupport = wData.KB_SCSUPPORT;
            dto.DtWorkComp = washData.WashEndTime;
            dto.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;

            // 洗車予約を登録する
            this.DbContext.VehicleWash.SetReserv(dto);

            // 車両ステータスに洗車予約情報を登録する
            int cnt = this.DbContext.VehicleWash.UpdateReservCancelVehicleStatus(dto.CdKaisya, dto.CdTenpo, "1", dto.CdVcl, Data.rttId, dto.DdWashPlan, dto.NoWash);

            // 車両ステータスを更新しにいって更新に失敗したら未来店ということで作業実績を更新しない
            if (cnt > 0)
            {
                // 作業実績番号を取得する
                int? workActNo = this.DbContext.VehicleWash.GetNowWorkActNo(dto.CdKaisya, dto.CdVcl);
                if (workActNo == null)
                    throw new ApplicationException(string.Format("DB UpDate Error (GetNowWorkActNo:Get work No Error) param:cdkaisya:{0}, cdVcl:{1}", dto.CdKaisya, dto.CdVcl));

                // 車両作業実績にに洗車予約情報を登録する
                this.DbContext.VehicleWash.UpdateReservCancelWorkActual(dto.CdKaisya, dto.CdTenpo, "1", dto.CdVcl, (int)workActNo, dto.DdWashPlan, dto.NoWash);
            }

            washData.WashNo = dto.NoWash;
            return washData;
        }

        #endregion

        #region 予約キャンセル
        /// <summary>
        /// 予約キャンセル(洗車予約データより)
        /// </summary>
        public int SetReservWashCancel(string cdKaisya, string cdTenpo, decimal cdVcl, string washPlan, int washNo)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argment Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argment Err (cdTenpo)");

            if (String.IsNullOrEmpty(washPlan))
                throw new ArgumentException("Argment Err (washPlan)");

            return SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_PLAN, cdVcl, washPlan, washNo, null, null);
        }

        /// <summary>
        /// 予約キャンセル(予約ID or 来店通知ID)
        /// </summary>
        public int SetReservWashCancel(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argment Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argment Err (cdTenpo)");

            if (String.IsNullOrEmpty(div))
                throw new ArgumentException("Argment Err (div)");

            int cnt = 0;
            switch (div)
            {
                case CANCEL_RECEPT:

                    // 必須チェック
                    if (cdYoyaku != null)
                        throw new ArgumentException("Argment Err (cdYoyaku)");

                    cnt = SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_RECEPT, cdVcl, null, null, cdYoyaku, null);
                    break;
                case CANCEL_RAITEN:

                    // 必須チェック
                    if (rttId != null)
                        throw new ArgumentException("Argment Err (rttId)");

                    cnt = SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, null, null, null, rttId);
                    break;
            }

            return cnt;
        }

        /// <summary>
        /// 予約キャンセルをする
        /// </summary>
        private int SetReservWashCancel(string cdKaisya, string cdTenpo, string div, decimal cdVcl, string washPlan, int? washNo, decimal? cdYoyaku, decimal? rttId)
        {
            int cnt = 0;

            VehicleWashRepository.ResevCancelDiv rCancelDiv = VehicleWashRepository.ResevCancelDiv.rttId;
            switch (div)
            {
                case CANCEL_PLAN:
                    rCancelDiv = VehicleWashRepository.ResevCancelDiv.WashNo;
                    break;
                case CANCEL_RECEPT:
                    rCancelDiv = VehicleWashRepository.ResevCancelDiv.cdYoyaku;
                    break;
                case CANCEL_RAITEN:
                    rCancelDiv = VehicleWashRepository.ResevCancelDiv.rttId;
                    break;
            }

            // 予約をキャンセルする
            cnt = this.DbContext.VehicleWash.UpdateReservCancel(cdKaisya, cdTenpo, rCancelDiv, washPlan, washNo, cdYoyaku, rttId);
            if (cnt == 0)
            {
                throw new ApplicationException("DB Update Err (AC9L30914 UpdateReservCancel " +
                                                               "パラメータ:" + "kaisyaCd:" + cdKaisya +
                                                               " tenpoCd:" + cdTenpo +
                                                               " rCancelDiv:" + rCancelDiv +
                                                               " washPlan:" + ( washPlan != null ? washPlan : "null") +
                                                               " washNo:" + ( washNo != null ? washNo.ToString() : "null") +
                                                               " cdYoyaku:" + ( cdYoyaku != null ? cdYoyaku.ToString() : "null") +
                                                               " rttId:" +  ( rttId != null ? rttId.ToString() : "null"));
            }
            return cnt;
        }
        #endregion

        #region データリスト取得
        /// <summary>
        /// 洗車待ちリスト取得
        /// </summary>
        public List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain) 
        {
#if DEBUG
            // stub
            var ret = DbContext.VehicleWash.GetVehicleWash(cdKaisya, cdTenpo, cdSyain);
            return ret.Select(row => new WashWaitVehicleInfo()
            {
                cdVcl = row.CdVcl,
                InteriorOnly = "0",
                addNumber = "0000",
                ryui = string.Empty,
                model = string.Empty,
                color = "青",
                rttId = row.CdRtt.HasValue ? row.CdRtt.Value : 1m,
                custmrMei = "名前",
                custmrSei = "姓"
            }).ToList();
#else
            return new List<WashWaitVehicleInfo>();
#endif
        }

　　　　/// <summary>
        /// 拭き上げ待ちリスト取得
        /// </summary>
        public List<WashWaitVehicleInfo> GetVehicleWipeList(string cdKaisya, string cdTenpo, string cdSyain) 
        {
#if DEBUG
            // stub
            var ret = DbContext.VehicleWash.GetVehicleWash(cdKaisya, cdTenpo, cdSyain);
            return ret.Select(row => new WashWaitVehicleInfo()
            {
                cdVcl = row.CdVcl,
                InteriorOnly = "0",
                addNumber = "0000",
                ryui = string.Empty,
                model = string.Empty,
                color = "青",
                rttId = row.CdRtt.HasValue ? row.CdRtt.Value : 1m,
                custmrMei = "名前",
                custmrSei = "姓"
            }).ToList();
#else
            return new List<WashWaitVehicleInfo>();
#endif
        }

        #endregion

                /// <summary>
        /// 洗車拭上実績登録
        /// </summary>
        /// <returns>0</returns>
        public int SetResultWash(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain)
        {
            int cnt = 0;
            string statusFlg = "";

            switch (cdStatus)
            {
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT:
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN:
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE:
                    statusFlg = "1";
                    break;
                case L3Constant.DB.CD_STTSWORK.WASH_WAIT:
                case L3Constant.DB.CD_STTSWORK.WASH_IN:
                case L3Constant.DB.CD_STTSWORK.WASH_COMPLETE:
                    statusFlg = "2";
                    break;
                case L3Constant.DB.CD_STTSWORK.WIPE_WAIT:
                case L3Constant.DB.CD_STTSWORK.WIPE_IN:
                case L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE:
                    statusFlg = "3";
                    break;
            }
            cnt = this.DbContext.VehicleWash.UpdateCarWashWipeUp(cdKaisya, cdTenpo, cdVcl, rttId, cdStatus, cdSyain, statusFlg);
            if (cnt == 0)
            {
                Log.Error("データ存在ない (IC9L30909 UpdateCarWashWipeUp " +
                                                               "パラメータ:" + "kaisyaCd:" + cdKaisya +
                                                               " tenpoCd:" + cdTenpo +
                                                               " cdVcl:" + cdVcl +
                                                               " rttId:" + rttId +
                                                               " cdStatus:" + cdStatus +
                                                               " cdSyain:" + cdSyain +
                                                               " statusFlg:" + statusFlg);
            }

            return cnt;
        }


        #endregion

        #region 洗車計画
        /// <summary>
        /// 洗車計画を立てる
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="targetDate"></param>
        /// <param name="mode"></param>
        /// <param name="targetList"></param>
        /// <param name="reserv"></param>
        /// <returns></returns>
        private WashWaitList CreateWashPlan(string cdKaisya, string cdTenpo, string targetDate,
                                            WashListType mode, List<WashInfoDTO> targetList, 
                                            VehicleWashReservationInfo reservData = null) 
        {
            // Returnパラメータ作成
            WashWaitList washList = new WashWaitList();

            // タイムスケジュールを作成
            List<TimeTable> timeSchedule = CreateTimeSchedule(cdKaisya, cdTenpo, DateTime.Now.ToString("yyyyMMdd"));

            // 洗車待ちがない
            if (!targetList.Any())
            {
                // 現在時間で無料枠を取得
                if (mode == WashListType.WashWaitTimeAndGetFreeFrame) 
                {
                    // 空から取得
                    washList.nextTime = GetFreeWashFrame(timeSchedule, mode, reservData);
                }
                return washList;
            }

            // 無料枠取得
            List<WashInfoDTO> free = targetList.Where(o => o.KB_RESERV == L3Constant.DB.KB_RESERV.FREE).OrderBy(o => o.DT_WORKCOMP).ToList();

            // 予約枠取得
            List<WashInfoDTO> reserv = targetList.Where(o => o.KB_RESERV == L3Constant.DB.KB_RESERV.RESERV).OrderBy(o => o.DT_WORKCOMP)
            // 開始時間を算出
            //for (int i = 0; i < reserv.Count; i++)
            //{
            //    reserv[i] = SetWarkStartTime(timeSchedule, reserv[i]);
            //}
            .Select(r => SetWorkStartTime(timeSchedule, r)).ToList();

            // 全スケジュールを組み直す
            foreach (TimeTable timeTable in timeSchedule)
            {

                // 詳細の時間
                //for (int j = 0; j < timeSchedule[i].schedule.Count; j++)
                foreach (TimeSchedule schedule in timeTable.schedule)
                {
                    // 予約枠から確認する
                    foreach (WashInfoDTO r in reserv.Where(r => r.delete == false))
                    {
                        // 予約登録済み
                        //if (reserv[k].delete == true) 
                        //    continue;

                        // 枠の終了時間 < 予約の開始時間となったらやめる
                        if (schedule.EndTime < r.DT_WORKSTART)
                            continue;
                        
                        // 作業開始時間が枠に入っているかチェックする
                        if (IsInTime(schedule.StartTime,
                                     schedule.EndTime,
                                     r.DT_WORKSTART) == true)
                        {
                            // 時間枠に登録
                            schedule.data.Add(r);
                            r.delete = true;
                            washList.data.Add(r);
                        }
                    }

                    // 予約枠の時間がない
                    if (!schedule.data.Any())
                    {
                        // 無料枠が残っている
                        if (free.Any() && schedule.StartTime < DateTime.Now)
                        {
                            // 時間枠に登録
                            free[0].DT_WORKSTART = schedule.StartTime;
                            schedule.data.Add(free[0]);
                            washList.data.Add(free[0]);
                            // 先頭要素を削除する
                            free.RemoveAt(0);
                        }
                    }
                }
            }

            // 目的毎にデータを取得する
            switch(mode)
            {
                    
                case WashListType.WashWaitTime:                 // 洗車待ち時間を取得
                    // 空から取得
                    washList.nextTime = GetFreeWashFrame(timeSchedule, mode, reservData);
                    break;
                case WashListType.WashWaitTimeAndGetFreeFrame:  // 洗車待ち時間＋無料洗車枠を取得
                    // 空から取得
                    washList.nextTime = GetFreeWashFrame(timeSchedule, mode, reservData);
                    break;
                case WashListType.WashReserv: 　　　　　　　　 // 有料の洗車枠を取得
                    // 空から取得
                    washList.nextTime = GetFixedWashFrame(timeSchedule, mode, reservData);
                    break;
            }

            // 作業開始時間順に並べ替える
            washList.data = washList.data.OrderBy(o => o.DT_WORKSTART).ToList();

            return washList;
        }

        /// <summary>
        /// 予約の空いてる時間を探す
        /// </summary>
        /// <returns></returns>
        private WashWaitInfo GetFreeWashFrame(List<TimeTable> timeSchedule, 
                                              WashListType mode,
                                              VehicleWashReservationInfo reservData = null) 
        {
            WashWaitInfo rData = new WashWaitInfo();
            DateTime now = DateTime.Now;
            rData.Result = (int)ReservErr.FreeReservErr;

            // 予約情報から探す
            for (int i = 0; i < timeSchedule.Count; i++) 
            {
                int hour  = now.Hour;    // 現在時間を取得
                int rTime = 0;
                DateTime? freeTime = null;
                if ( timeSchedule[i].param.TM_WASHHOUR == hour)
                {
                    // 時間枠の消費時間を取得
                    rTime = timeSchedule[i].GetRemainTime(now);
                    // 空があるかを取得
                    freeTime = timeSchedule[i].GetEmptyFrame();
                }
                else if( timeSchedule[i].param.TM_WASHHOUR > hour)
                {
                    // 時間枠の消費時間を取得
                    rTime = timeSchedule[i].GetRemainTime(new DateTime(DateTime.Now.Year,
                                                                       DateTime.Now.Month,
                                                                       DateTime.Now.Day,
                                                                       timeSchedule[i].param.TM_WASHHOUR,
                                                                       0,
                                                                       000));
                    // 空があるかを取得
                    freeTime = timeSchedule[i].GetEmptyFrame();
                }
                else 
                {
                    continue;
                }
                rData.WaitTime += rTime;

                // 空がある、但し最初の時は可変なので注意
                if (rTime != 60 && freeTime.HasValue)
                {
                    rData.Result = (int)ReservErr.OK;
                    rData.WashDate = DateTime.Now.ToString("yyyyMMdd");
                    rData.WashNo = 0;
                    rData.WaitTime += timeSchedule[i].param.GetSpecTime();
                    rData.WashEndTime = freeTime.Value;

                    if (mode == WashListType.WashWaitTimeAndGetFreeFrame)
                    {
                        // 予約情報を登録
                        rData = SetFreeReservWash(reservData, rData);
                    }
                }

            }

            return rData;
        }

        /// <summary>
        /// 予約の空いてる時間があるか確認してSC応援枠か確認する
        /// </summary>
        /// <returns></returns>
        private WashWaitInfo GetFixedWashFrame(List<TimeTable> timeSchedule,
                                               WashListType mode,
                                               VehicleWashReservationInfo reservData)
        {
            WashWaitInfo rData = new WashWaitInfo();
            DateTime now = DateTime.Now;
            rData.Result = (int)ReservErr.OK;

            // 作業開始時間を取得
            WashInfoDTO wData = new WashInfoDTO();
            wData.CD_RTT = reservData.rttId;
            wData.CD_VCL = reservData.cdVcl;
            wData.CD_YOYAKU = reservData.yoyakuId;
            wData.DD_WASHPLAN = reservData.WashCompleteTime.ToString("yyyyMMdd");
            wData.DT_WORKCOMP = rData.WashEndTime;
            wData.KB_RESERV = L3Constant.DB.KB_RESERV.RESERV;
            wData.NO_WASH =  GetNextWashNo(reservData.cdKaisya, reservData.cdTenpo, wData.DD_WASHPLAN);
            wData = SetWorkStartTime(timeSchedule, wData);
            wData.KB_SCSUPPORT = L3Constant.DB.KB_SCSUPPORT.NONE;

            // 作業開始時間の時刻を取得
            int hour = int.Parse(wData.DT_WORKSTART.ToString("HH"));

            // 予約情報から探す
            for (int i = 0; i < timeSchedule.Count; i++)
            {
                // 洗車計画日から同一時間帯を探す
                if (hour == timeSchedule[i].param.TM_WASHHOUR)
                {
                    // スケジュールがない時は強制に登録する
                    if (timeSchedule[i].schedule.Count == 0)
                    {
                        wData.KB_SCSUPPORT = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                        break;
                    }

                    // 時間帯で探す
                    for (int j = 0; j < timeSchedule[i].schedule.Count; j++) 
                    {
                        // 指定の時間帯にあるかつデータが含まれているか確認する
                        TimeSchedule nTime = timeSchedule[i].schedule[j];
                        if (IsInTime(nTime.StartTime, nTime.EndTime, wData.DT_WORKSTART) == true && nTime.data.Count > 0) 
                        {
                            wData.KB_SCSUPPORT = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                            break;
                        }
                    }
                }
            }

            // 有料枠のデータを登録する
            rData = SetFixedReservWash(reservData, rData, wData);

            return rData;
        }


        /// <summary>
        /// 予約の作業開始時間を算出
        /// </summary>
        /// <param name="timeSchedule"></param>
        /// <param name="reserv"></param>
        private WashInfoDTO SetWorkStartTime(List<TimeTable> timeSchedule, WashInfoDTO data) 
        {
            for (int j = 0; j < timeSchedule.Count; j++) 
            {
                // 作業終了時間
                int hour = int.Parse(data.DT_WORKCOMP.ToString("HH"));

                // 作業時間
                if (hour == timeSchedule[j].param.TM_WASHHOUR) 
                {
                    // 開始時間を算出
                    DateTime startTime = data.DT_WORKCOMP.AddMinutes(-timeSchedule[j].param.GetSpecTime());

                    // 開始の時間
                    int starthour = int.Parse(startTime.ToString("HH"));

                    // 開始時間が前時間の時
                    if (starthour != hour)
                    {
                        int idx = j - 1;
                        if (idx < 0)
                        {
                            // 作業終了時間の頭とする
                            data.DT_WORKSTART = new DateTime(data.DT_WORKCOMP.Year, data.DT_WORKCOMP.Month, data.DT_WORKCOMP.Day, hour, 0, 0);
                        }
                        else if (starthour < hour) 
                        {
                            // 作業完了時間の前の時間帯の処理時間を完了時間から引く
                            data.DT_WORKSTART = data.DT_WORKCOMP.AddMinutes(timeSchedule[idx].param.GetSpecTime());
                        }
                        else if (starthour > hour)
                        {
                            // 作業終了時間の頭とする
                            data.DT_WORKSTART = new DateTime(data.DT_WORKCOMP.Year, data.DT_WORKCOMP.Month, data.DT_WORKCOMP.Day, hour, 0, 0);
                        }
                    }
                    break;
                }
            }
            return data;
        }

        /// <summary>
        /// 指定した時間が枠の中に入っているか確認
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="targetTime"></param>
        /// <returns></returns>
        private bool IsInTime(DateTime startTime, DateTime endTime, DateTime targetTime) 
        {
            if (startTime <= targetTime && targetTime < endTime)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 次の洗車番号を取得する
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="targetTime"></param>
        /// <returns></returns>
        private int GetNextWashNo(string kaisyaCd, string tenpoCd, string ddWashPlan)
        {
            // 現在の番号を取得
            int nIdx = this.DbContext.VehicleWash.GetMaxWashNoAssign(kaisyaCd, tenpoCd, ddWashPlan);
            if (nIdx != 1) 
            {
                nIdx += 1;
            }
            return nIdx;
        }
           

        /// <summary>
        /// タイムスケジュールを作成する
        /// </summary>
        private List<TimeTable> CreateTimeSchedule(string cdKaisya, string cdTenpo, string targetDate)
        {
            // 1時間当たりの洗車時時間を取得する
            List<WashHourMasterDTO> master = this.DbContext.VehicleWash.GetOneHourParameter(cdKaisya, cdTenpo, targetDate);

            // タイムスケジュール
            List<TimeTable> data = new List<TimeTable>();

            // タイムスケジュール作成
            for (int i = 0; i < 24; i++) 
            {
                // タイム
                TimeTable work = new TimeTable();
                work.param = new WashHourMasterDTO();
                work.param.DD_WASHPLAN = DateTime.Now.ToString("yyyyMMdd");
                work.param.TM_WASHHOUR = i;
                work.param.NO_HOURSPEC = 0;
                work.MaxSetCnt = 0;           // スケジュールに登録可能な台数

                // マスタに時間データのチェック
                for (int j = 0; j < master.Count; j++) 
                {
                    // 着工時間がある
                    if (master[j].TM_WASHHOUR == work.param.TM_WASHHOUR) 
                    {
                        work.param = master[j];
                        work.MaxSetCnt = work.param.NO_HOURSPEC;
                        break;
                    }
                }

                /* 枠がないところ全時間とする */
                if (work.param.NO_HOURSPEC == 0)
                {
                    TimeSchedule sc = new TimeSchedule();
                    int hour = int.Parse(work.param.DD_WASHPLAN.Substring(0, 4));
                    int month = int.Parse(work.param.DD_WASHPLAN.Substring(4, 2));
                    int day = int.Parse(work.param.DD_WASHPLAN.Substring(6, 2));
                    sc.StartTime = new DateTime(hour, month, day, work.param.TM_WASHHOUR, 0, 0);
                    sc.EndTime = new DateTime(hour, month, day, work.param.TM_WASHHOUR, 59, 59, 999);
                    // スケジュールを登録する
                    work.schedule.Add(sc);
                }
                else 
                { 
                int OneHourTime = work.param.GetSpecTime();
                    // 時間当たりの枠を作成擦る
                    for (int j = 0; j < work.param.NO_HOURSPEC; j++) 
                    {
                        TimeSchedule sc = new TimeSchedule();

                        int hour = int.Parse(work.param.DD_WASHPLAN.Substring(0, 4));
                        int month = int.Parse(work.param.DD_WASHPLAN.Substring(4, 2));
                        int day = int.Parse(work.param.DD_WASHPLAN.Substring(6, 2));

                        sc.StartTime = new DateTime(hour, month, day, work.param.TM_WASHHOUR, OneHourTime * j, 0);
                        if (j == OneHourTime)
                        {
                            sc.EndTime = new DateTime(hour, month, day, work.param.TM_WASHHOUR, 59, 59, 999);
                        }
                        else 
                        {
                            sc.EndTime = new DateTime(hour, month, day, work.param.TM_WASHHOUR, (OneHourTime * j + 1), 59);
                        }

                        // スケジュールを登録する
                        work.schedule.Add(sc);
                    }
                }
                data.Add(work);
            }

            return data;
        }
        #endregion

    }
}
