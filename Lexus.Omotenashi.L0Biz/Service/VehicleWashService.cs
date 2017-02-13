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
            WashAppleWatch = 0,             // AppleWatchのリスト取得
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
            // 洗車日
            var washDate = DateTime.Now.ToString("yyyyMMdd");

            // 洗車待ちリスト取得
            var washInfoList = DbContext.VehicleWash.GetWashInfoList(cdKaisya, cdTenpo, washDate, string.Empty);

            // 洗車計画
            var washPlan = CreateWashPlan(cdKaisya, cdTenpo, washDate, WashListType.WashWaitTime, washInfoList);

            // 待ち時間
            int min = 0;

            // 現在時刻
            var now = DateTime.Now;

            // 洗車計画内のタイムテーブル
            foreach (var data in washPlan.TimeTable)
            {
                // 時間割
                foreach (var t in data.schedule)
                {
                    var endTime = t.EndTime; // 終了時刻
                    if (endTime >= now)
                    {
                        var scheduleCount = t.data.Count; // スケジュール件数

                        // タイムテーブル内に洗車スケジュールが存在しない場合
                        if (scheduleCount == 0)
                        {
                            min = (t.StartTime - now).Minutes;
                            return min;
                        }
                    }
                }
            }

            return min;
        }
        #endregion

        #region 予約登録
        /// <summary>
        /// 無料洗車予約 + 待ち時間取得
        /// </summary>
        public WashWaitInfo SetFreeReservWash(string cdKaisya, string cdTenpo, decimal cdVcl, decimal rttId)
        {
            // 洗車リストを取得する
            List<WashInfoDTO> list = new List<WashInfoDTO>();

            // 洗車計画を作成する
            WashWaitList data = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now.ToString("yyyyMMdd"), WashListType.WashWaitTimeAndGetFreeFrame, list);

            VehicleWashReservInfo reserv = new VehicleWashReservInfo();
            reserv.cdKaisya = cdKaisya;
            reserv.cdTenpo = cdTenpo;
            reserv.cdVcl = cdVcl;
            reserv.rttId = rttId;

            // 洗車計画を作成する
            WashWaitInfo ret = GetFreeWashFrame(WashListType.WashWaitTimeAndGetFreeFrame, data.TimeTable, reserv);

            return ret;
//#if DEBUG
//            // stub
//            var dto = new TVWL315T_DTO();
//            dto.CdKaisya = cdKaisya;
//            dto.CdTenpo = cdTenpo;
//            dto.KbReserv = L3Constant.DB.KB_RESERV.FREE;
//            var cnt = DbContext.VehicleWash.SetReserv(dto);
//            return new WashWaitInfo()
//            {
//                Result = 0,
//                WaitTime = 90,
//                WashDate = DateTime.Now.ToString("yyyyMMdd"),
//                WashNo = dto.NoWash,
//                WashStartTime = DateTime.Now,
//                WashEndTime = DateTime.Now.AddMinutes(10)
//            };
//#else
//            return new WashWaitInfo();
//#endif
        }


        /// <summary>
        /// 無料洗車予約 + 待ち時間取得 （後々削除）
        /// </summary>
        public WashWaitInfo SetFreeReservWash(string cdKaisya, string cdTenpo)
        {
            return new WashWaitInfo();
        }

        /// <summary>
        /// サービス洗車予約(SMB予約用)
        /// </summary>
        /// <returns></returns>
        public int SetReservWashSMB(string cdKaisya, string cdTenpo, decimal cdYoyaku, decimal cdVcl, DateTime WashCompTime)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argment Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argment Err (cdTenpo)");

            // 洗車完了予定日時を文字列変換する
            string washCompTimeStr = WashCompTime.ToString("yyyyMMdd");

            // 洗車リストを取得する
            List<WashInfoDTO> carWashList = this.DbContext.VehicleWash.SelectCarWashList(cdKaisya, cdTenpo, washCompTimeStr);
            WashWaitList washWaitList = this.CreateWashPlan(cdKaisya, cdTenpo, washCompTimeStr, WashListType.WashReserv, carWashList);

            // 予約登録情報を設定する
            VehicleWashReservInfo vehicleWashReservInfoData = new VehicleWashReservInfo() 
            {
                cdKaisya = cdKaisya,
                cdTenpo = cdTenpo,
                cdVcl = cdVcl,
                yoyakuId = cdYoyaku,
                kbLink = L3Constant.DB.KB_LINK.SMB,
                rttId = null,
                WashCompleteTime = WashCompTime
            };

            // 予約登録
            WashWaitInfo washWaitInfodata = this.GetFixedWashFrame(washWaitList.TimeTable, WashListType.WashReserv, L3Constant.DB.CD_YOYAKU_MAKE.SMB, vehicleWashReservInfoData);

            return washWaitInfodata.Result;
        }

        /// <summary>
        /// サービス洗車予約(おもてなし用)
        /// </summary>
        public WashWaitInfo SetReservWash(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId, DateTime WashCompTime)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argment Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argment Err (cdTenpo)");

            if (String.IsNullOrEmpty(div))
                throw new ArgumentException("Argment Err (div)");

            // 洗車完了予定日時を文字列変換する
            string washCompTimeStr = WashCompTime.ToString("yyyyMMdd");

            // 洗車リストを取得する
            List<WashInfoDTO> carWashList = this.DbContext.VehicleWash.SelectCarWashList(cdKaisya, cdTenpo, washCompTimeStr);
            WashWaitList washWaitList = this.CreateWashPlan(cdKaisya, cdTenpo, washCompTimeStr, WashListType.WashReserv, carWashList);

            // 予約登録情報を設定する
            VehicleWashReservInfo vehicleWashReservInfoData = new VehicleWashReservInfo()
            {
                cdKaisya = cdKaisya,
                cdTenpo = cdTenpo,
                cdVcl = cdVcl,
                yoyakuId = cdYoyaku,
                kbLink = L3Constant.DB.KB_LINK.OMOTENASHI,
                rttId = rttId,
                WashCompleteTime = WashCompTime
            };

            // 予約登録
            WashWaitInfo washWaitInfodata = this.GetFixedWashFrame(washWaitList.TimeTable, WashListType.WashReserv, div, vehicleWashReservInfoData);

            return washWaitInfodata;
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
                    if (cdYoyaku == null)
                        throw new ArgumentException("Argment Err (cdYoyaku)");

                    cnt = SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_RECEPT, cdVcl, null, null, cdYoyaku, null);
                    break;
                case CANCEL_RAITEN:

                    // 必須チェック
                    if (rttId == null)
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


            // 作業実績Noの取得
            int? workActNo = this.DbContext.VehicleWash.GetNowWorkActNo(cdKaisya, cdVcl);
            if (workActNo == null)
            {
                throw new ApplicationException(string.Format("DB UpDate Error (GetNowWorkActNo:Get work No Error) param:cdkaisya:{0}, cdVcl:{1}", cdKaisya, cdVcl));
            }

            // 車両作業実績テーブルの洗車No、計画日をNULL更新する
            cnt = this.DbContext.VehicleWash.UpdateReservCancelWorkActual(cdKaisya, cdTenpo, "2", cdVcl, (int)workActNo, washPlan, (int)washNo);

            if (cnt == 0)
            {
                throw new ApplicationException("DB Update Err (AC9L30914 UpdateReservCancelWorkActual " +
                                                               "パラメータ:" + "kaisyaCd:" + cdKaisya +
                                                               " tenpoCd:" + cdTenpo +
                                                               " div:" + div +
                                                               " cdVcl:" + cdVcl +
                                                               " workActNo:" + workActNo +
                                                               " washPlan:" + (washPlan != null ? washPlan : "null") +
                                                               " washNo:" + (washNo != null ? washNo.ToString() : "null"));
            }


            // 車両ステータステーブルの洗車No、計画日をNULL更新する
            cnt = this.DbContext.VehicleWash.UpdateReservCancelVehicleStatus(cdKaisya, cdTenpo, "2", cdVcl, rttId, washPlan, (int)washNo);
            if (cnt == 0)
            {
                throw new ApplicationException("DB Update Err (AC9L30914 UpdateReservCancelVehicleStatus " +
                                                               "パラメータ:" + "kaisyaCd:" + cdKaisya +
                                                               " tenpoCd:" + cdTenpo +
                                                               " div:" + div +
                                                               " rttId:" + (rttId != null ? rttId.ToString() : "null") +
                                                               " washPlan:" + (washPlan != null ? washPlan : "null") +
                                                               " washNo:" + (washNo != null ? washNo.ToString() : "null"));
            }


            // 予約をキャンセルする
            cnt = this.DbContext.VehicleWash.UpdateReservCancel(cdKaisya, cdTenpo, rCancelDiv, washPlan, washNo, cdYoyaku, rttId);
            if (cnt == 0)
            {
                throw new ApplicationException("DB Update Err (AC9L30914 UpdateReservCancel " +
                                                               "パラメータ:" + "kaisyaCd:" + cdKaisya +
                                                               " tenpoCd:" + cdTenpo +
                                                               " rCancelDiv:" + rCancelDiv +
                                                               " washPlan:" + (washPlan != null ? washPlan : "null") +
                                                               " washNo:" + (washNo != null ? washNo.ToString() : "null") +
                                                               " cdYoyaku:" + (cdYoyaku != null ? cdYoyaku.ToString() : "null") +
                                                               " rttId:" + (rttId != null ? rttId.ToString() : "null"));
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
            var list = DbContext.VehicleWash.GetWashInfoList(cdKaisya, cdTenpo, DateTime.Now.ToString("yyyyMMdd"), cdSyain);
            return list.Select(row => new WashWaitVehicleInfo()
            {
                addNumber = row.washcustomerInfo.noNoseiri,
                cdVcl = row.CD_VCL,
                color = row.washcustomerInfo.mjColor,
                custmrMei = row.washcustomerInfo.knOkyakume,
                custmrSei = row.washcustomerInfo.knOkyakuse,
                InteriorOnly = row.washcustomerInfo.fgSeiso,
                MainteFlg = row.washcustomerInfo.fgService,
                model = row.washcustomerInfo.mjSyasyu,
                rttId = row.CD_RTT.HasValue ? row.CD_RTT.Value : 1m,
                ryui = row.washcustomerInfo.fgRyuui,
                userMei = row.washcustomerInfo.knSiyomei,
                userSei = row.washcustomerInfo.knSiyosei,
                workEndTime = row.DT_WORKCOMP,
                workStartTime = row.DT_WORKSTART
            }).ToList();
        }

        /// <summary>
        /// 拭き上げ待ちリスト取得
        /// </summary>
        public List<WashWaitVehicleInfo> GetVehicleWipeList(string cdKaisya, string cdTenpo, string cdSyain)
        {
            var ret = DbContext.VehicleWash.GetWipeInfoList(cdKaisya, cdTenpo, DateTime.Now.ToString("yyyyMMdd"), cdSyain);
            return ret.Select(row => new WashWaitVehicleInfo()
            {
                addNumber = row.washcustomerInfo.noNoseiri,
                cdVcl = row.CD_VCL,
                color = row.washcustomerInfo.mjColor,
                custmrMei = row.washcustomerInfo.knOkyakume,
                custmrSei = row.washcustomerInfo.knOkyakuse,
                InteriorOnly = row.washcustomerInfo.fgSeiso,
                MainteFlg = row.washcustomerInfo.fgService,
                model = row.washcustomerInfo.mjSyasyu,
                rttId = row.CD_RTT.HasValue ? row.CD_RTT.Value : 1m,
                ryui = row.washcustomerInfo.fgRyuui,
                userMei = row.washcustomerInfo.knSiyomei,
                userSei = row.washcustomerInfo.knSiyosei,
                workEndTime = row.DT_WORKCOMP,
                workStartTime = row.DT_WORKSTART
            }).ToList();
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
        /// <param name="targetList">挿入データ</param>
        /// <param name="reserv"></param>
        /// <returns></returns>
        private WashWaitList CreateWashPlan(string cdKaisya, string cdTenpo, string targetDate,
                                            WashListType mode, List<WashInfoDTO> targetList)
        {
            // Returnパラメータ作成
            WashWaitList washList = new WashWaitList();

            // タイムスケジュールを作成
            washList.TimeTable = CreateTimeSchedule(cdKaisya, cdTenpo, DateTime.Now.ToString("yyyyMMdd"));

            // 無料枠取得
            List<WashInfoDTO> free = targetList
                .Where(o => o.KB_RESERV == L3Constant.DB.KB_RESERV.FREE)
                .OrderBy(o => o.DT_WORKCOMP)
                .ToList();

            // 予約枠取得
            List<WashInfoDTO> reserv = targetList
                .Where(o => o.KB_RESERV == L3Constant.DB.KB_RESERV.RESERV)
                .OrderBy(o => o.DT_WORKCOMP)
                // 開始時間を算出
                .Select(r => SetWorkStartTime(washList.TimeTable, r)).ToList();

            // 予約枠から詰め込む
            foreach (var r in reserv)
            {
                // 対象時の枠を走査
                foreach (var s in washList.TimeTable[r.DT_WORKCOMP.Hour].schedule)
                {
                    // 作業開始時間が枠に入っているかチェックする
                    if (IsInTime(s.StartTime,
                                 s.EndTime,
                                 r.DT_WORKSTART) == true)
                    {
                        // 時間枠に登録
                        r.DT_WORKSTART = s.StartTime;
                        r.DT_WORKCOMP = s.EndTime;
                        if (s.data.Count > 1)
                            r.KB_SCSUPPORT = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                        else
                            r.KB_SCSUPPORT = L3Constant.DB.KB_SCSUPPORT.NONE;
                        r.delete = true;
                        s.data.Add(r);
                        s.data.Add(r);
                        r.delete = true;
                        washList.data.Add(r);
                    }
                }
            }
            // 無料枠を詰め込む
            var schedules = washList.TimeTable
                // 現在時間以降
                .Where(t => t.param.TM_WASHHOUR >= DateTime.Now.Hour)
                // 枠を抽出
                .Select(t => t.schedule)
                .Aggregate(new List<TimeSchedule>(), new Func<List<TimeSchedule>, List<TimeSchedule>, List<TimeSchedule>>((acm, elm) => acm.Concat(elm).ToList()))
                // 空きのみ
                .Where(s => s.data.Count == 0);
            foreach (var s in schedules)
            {
                if (free.Any())
                {
                    var elm = free.First();
                    elm.KB_SCSUPPORT = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                    elm.DT_WORKSTART = s.StartTime;
                    elm.DT_WORKCOMP = s.EndTime;
                    s.data.Add(elm);
                    washList.data.Add(elm);
                    free.RemoveAt(0);
                }
                else
                    break;
            }
            // 詰め込みきれなかった場合(登録時に除かれるはずなので本来ありえない)
            while (free.Any())
            {
                // 最終枠に詰め込む
                var elm = free.First();
                var s = washList.TimeTable.Last().schedule.Last();
                elm.DT_WORKSTART = s.StartTime;
                elm.DT_WORKCOMP = s.EndTime;
                s.data.Add(elm);
                free.RemoveAt(0);
            }

            // 作業開始時間順に並べ替える
            washList.data = washList.data.OrderBy(o => o.DT_WORKSTART).ToList();

            return washList;
        }

        /// <summary>
        /// 洗車空き時間＋空の洗車枠を取得
        /// </summary>
        /// <returns></returns>
        private WashWaitInfo GetFreeWashFrame(WashListType mode, List<TimeTable> timeSchedule, VehicleWashReservInfo reserv)
        {
            WashWaitInfo result = new WashWaitInfo();
            result.Result = (int)ReservErr.OK;
            DateTime now = DateTime.Now;

            // 予約情報から探す
            for (int i = 0; i < timeSchedule.Count; i++)
            {
                int hour = now.Hour;    // 現在時間を取得
                int rTime = 0;
                int? freeTime = null;
                if (timeSchedule[i].param.TM_WASHHOUR == hour)
                {
                    // 時間枠の消費時間を取得
                    rTime = timeSchedule[i].GetRemainTime(now);
                    // 空があるかを取得
                    freeTime = timeSchedule[i].GetEmptyFrame();
                }
                else if (timeSchedule[i].param.TM_WASHHOUR > hour)
                {
                    // 時間枠の消費時間を取得
                    DateTime target = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, timeSchedule[i].param.TM_WASHHOUR, 0, 0);
                    rTime = timeSchedule[i].GetRemainTime(target);
                    // 空があるかを取得
                    freeTime = timeSchedule[i].GetEmptyFrame();
                }
                else
                {
                    continue;
                }
                result.WaitTime += rTime;

                // 空がある、但し最初の時は可変なので注意
                if (rTime != 60 && freeTime.HasValue)
                {
                    result.Result = (int)ReservErr.OK;
                    result.WashDate = DateTime.Now.ToString("yyyyMMdd");
                    result.WashNo = 0;
                    result.WaitTime += timeSchedule[i].param.GetSpecTime();
                    result.WashStartTime = timeSchedule[i].schedule[(int)freeTime].StartTime;
                    result.WashEndTime = timeSchedule[i].schedule[(int)freeTime].StartTime;

                    if (mode == WashListType.WashWaitTimeAndGetFreeFrame)
                    {
                        // 予約情報を登録
                        SetReservWashInfo sData = new SetReservWashInfo();
                        sData.cdKaisya = reserv.cdKaisya;
                        sData.cdTenpo = reserv.cdTenpo;
                        sData.cdVcl = reserv.cdVcl;
                        sData.yoyakuId = reserv.yoyakuId;
                        sData.rttId = reserv.rttId;
                        sData.WashEndTime = result.WashEndTime;
                        sData.WashDate = result.WashDate;
                        sData.WashNo = GetNextWashNo(sData.cdKaisya, sData.cdTenpo, sData.WashDate);
                        
                        // 無料枠の取得
                        int res = SetFreeReservWash(sData);
                        if (res != 0)
                            result.Result = (int)ReservErr.FreeReservErr;
                    }
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// 無料の予約を登録する
        /// </summary>
        private int SetFreeReservWash(SetReservWashInfo setData)
        {
            int result = 0;
            int cnt = 0;

            // 洗車予約を登録する
            TVWL315T_DTO dto = new TVWL315T_DTO();
            dto.CdKaisya = setData.cdKaisya;    // 
            dto.CdTenpo = setData.cdTenpo;      //
            dto.DdWashPlan = setData.WashDate;  // 
            dto.NoWash = setData.WashNo;
            dto.CdVcl = setData.cdVcl;          //
            dto.CdYoyaku = setData.yoyakuId;    //
            dto.CdRtt = setData.rttId;          // 
            dto.KbReserv = L3Constant.DB.KB_RESERV.FREE;
            dto.KbLink = L3Constant.DB.KB_LINK.OMOTENASHI;
            dto.KbScSupport = L3Constant.DB.KB_SCSUPPORT.NONE;
            dto.DtWorkComp = setData.WashEndTime;
            dto.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;

            // 作業実績番号を取得する
            int? workActNo = this.DbContext.VehicleWash.GetNowWorkActNo(dto.CdKaisya, dto.CdVcl);
            if (workActNo == null)
                throw new ApplicationException(string.Format("DB UpDate Error (GetNowWorkActNo:Get work No Error) param:cdkaisya:{0}, cdVcl:{1}", dto.CdKaisya, dto.CdVcl));

            // 洗車予約を登録確認
            if (this.DbContext.VehicleWash.GetWashVehicleIsPlan(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdYoyaku, dto.CdRtt) == 1)
            {
                // 洗車予約をキャンセルする
                cnt = SetReservWashCancel(dto.CdKaisya, dto.CdTenpo, CANCEL_RAITEN, dto.CdVcl, dto.CdYoyaku, dto.CdRtt);
                if (cnt == 0) result = 1;
            }
            // 洗車予約を登録する
            cnt = this.DbContext.VehicleWash.SetReserv(dto);
            if (cnt == 0) result = 2;

            // 車両ステータスに洗車予約情報を登録する
            cnt = this.DbContext.VehicleWash.UpdateReservCancelVehicleStatus(dto.CdKaisya, dto.CdTenpo, "1", dto.CdVcl, null, dto.DdWashPlan, dto.NoWash);
            if (cnt == 0) result = 3;

            // 車両作業実績にに洗車予約情報を登録する
            cnt = this.DbContext.VehicleWash.UpdateReservCancelWorkActual(dto.CdKaisya, dto.CdTenpo, "1", dto.CdVcl, (int)workActNo, dto.DdWashPlan, dto.NoWash);
            if (cnt == 0) result = 4;

            return result;
        }

        /// <summary>
        /// 予約枠の登録
        /// </summary>
        /// <param name="timeSchedule"></param>
        /// <param name="mode"></param>
        /// <param name="div">0:SMB、1:予約、2:受付</param>
        /// <param name="reservData"></param>
        /// <returns></returns>
        private WashWaitInfo GetFixedWashFrame(List<TimeTable> timeSchedule,
                                               WashListType mode,
                　　　　　　　　　　　　　　　string div,
                                               VehicleWashReservInfo reservData
                                               )
        {
            WashWaitInfo rData = new WashWaitInfo();
            DateTime now = DateTime.Now;
            rData.Result = (int)ReservErr.OK;

            // 作業開始時間を取得
            WashInfoDTO wData = new WashInfoDTO();
            wData.DT_WORKCOMP = rData.WashEndTime;
            wData = SetWorkStartTime(timeSchedule, wData);

            SetReservWashInfo setData = new SetReservWashInfo();
            setData.cdKaisya = reservData.cdKaisya;
            setData.cdTenpo = reservData.cdTenpo;
            setData.cdVcl = reservData.cdVcl;
            setData.yoyakuId = reservData.yoyakuId;
            setData.rttId = reservData.rttId;
            setData.WashDate = reservData.WashCompleteTime.ToString("yyyyMMdd");
            setData.WashNo = GetNextWashNo(reservData.cdKaisya, reservData.cdTenpo, wData.DD_WASHPLAN);
            setData.WashStartTime = wData.DT_WORKSTART;
            setData.WashEndTime = wData.DT_WORKCOMP;
            setData.kbScSuport = L3Constant.DB.KB_SCSUPPORT.NONE;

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
                        setData.kbScSuport = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                        break;
                    }

                    // 時間帯で探す
                    for (int j = 0; j < timeSchedule[i].schedule.Count; j++)
                    {
                        // 指定の時間帯にあるかつデータが含まれているか確認する
                        TimeSchedule nTime = timeSchedule[i].schedule[j];
                        if (IsInTime(nTime.StartTime, nTime.EndTime, wData.DT_WORKSTART) == true && nTime.data.Count > 0)
                        {
                            setData.kbScSuport = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                            break;
                        }
                    }
                }
            }

            // 有料枠のデータを登録する
            //rData = SetFixedReservWash(reservData, rData, wData);
            int cnt = SetFixedReservWash(setData, div);

            return rData;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="setData"></param>
        /// <param name="div"></param>
        /// <returns></returns>
        private int SetFixedReservWash(SetReservWashInfo setData, string div)
        {

            int result = 0;
            string canceldiv = "";

            // 洗車予約を登録する
            TVWL315T_DTO dto = new TVWL315T_DTO();
            dto.CdKaisya = setData.cdKaisya;    // 
            dto.CdTenpo = setData.cdTenpo;      //
            dto.DdWashPlan = setData.WashDate;  // 
            dto.NoWash = setData.WashNo;
            dto.CdVcl = setData.cdVcl;          //
            dto.CdYoyaku = setData.yoyakuId;    //
            dto.CdRtt = setData.rttId;          // 
            dto.KbReserv = L3Constant.DB.KB_RESERV.RESERV;

            switch (div) 
            { 
                case "0":    // SMB
                    dto.KbLink = L3Constant.DB.KB_LINK.SMB;
                    canceldiv = CANCEL_RECEPT;
                    break;
                case "1":    // 予約
                    dto.KbLink = L3Constant.DB.KB_LINK.OMOTENASHI;
                    canceldiv = CANCEL_RECEPT;
                    break;
                case "2":    // 来店
                    dto.KbLink = L3Constant.DB.KB_LINK.OMOTENASHI;
                    canceldiv = CANCEL_RAITEN;
                    break;

            }
            dto.KbScSupport = setData.kbScSuport;
            dto.DtWorkComp = setData.WashEndTime;
            dto.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;

            // 洗車予約を確認する
            if (this.DbContext.VehicleWash.GetWashVehicleIsPlan(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdYoyaku, dto.CdRtt) == 0)
            {
                // 洗車予約をキャンセルする
                SetReservWashCancel(dto.CdKaisya, dto.CdTenpo, canceldiv, dto.CdVcl, dto.CdYoyaku, dto.CdRtt);
            }

            // 洗車予約を登録する
            this.DbContext.VehicleWash.SetReserv(dto);

            // 車両ステータスに洗車予約情報を登録する
            int cnt = this.DbContext.VehicleWash.UpdateReservCancelVehicleStatus(dto.CdKaisya, dto.CdTenpo, "1", dto.CdVcl, dto.CdRtt, dto.DdWashPlan, dto.NoWash);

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

            return result;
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

                    // 開始時と終了時が異なる時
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

            DateTime now = DateTime.Now;
            int year = now.Year;
            int month = now.Month;
            int day = now.Day;

            // タイムスケジュール
            List<TimeTable> data = new List<TimeTable>();

            // タイムスケジュール作成
            for (int i = 0; i < 24; i++)
            {
                // タイム
                TimeTable work = new TimeTable();
                work.param = new WashHourMasterDTO();
                work.param.DD_WASHPLAN = now.ToString("yyyyMMdd");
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
                    sc.StartTime = new DateTime(year, month, day, work.param.TM_WASHHOUR, 0, 0);
                    sc.EndTime = new DateTime(year, month, day, work.param.TM_WASHHOUR, 59, 59, 999);
                    // スケジュールを登録する
                    work.schedule.Add(sc);
                }
                else
                {
                    // 1回の洗車に必要な時間
                    int OneHourTime = work.param.GetSpecTime();
                    // 時間当たりの枠を作成擦る
                    for (int j = 0; j < work.param.NO_HOURSPEC; j++)
                    {
                        TimeSchedule sc = new TimeSchedule();

                        sc.StartTime = new DateTime(year, month, day, work.param.TM_WASHHOUR, OneHourTime * j, 0);
                        sc.EndTime = sc.StartTime.AddMinutes(OneHourTime);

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
