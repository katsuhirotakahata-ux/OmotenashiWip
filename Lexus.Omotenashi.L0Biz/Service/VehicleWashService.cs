using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Diagnostics;

namespace Lexus.Omotenashi.L0Biz.Service {
    /// <summary>
    /// DateTime拡張クラス
    /// </summary>
    public static class DateTimeEx
    {
        /// <summary>
        /// 洗車計画日形式への変換
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string ToWashPlan(this DateTime dt)
        {
            return dt.ToString("yyyyMMdd");
        }
    }

    public class VehicleWashService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashService
    {

        #region 変数
        #endregion

        #region 定数
        private const string FUNC_ID = "AC9L30914";
        private const string RESERV_SMB = "0";           // SMBから予約
        private const string RESERV_RECEPT = "1";        // 予約から予約
        private const string RESERV_RAITEN = "2";        // 来店受付から予約
        private const string RESERV_DETAIL = "3";        // 詳細から予約

        private const string CANCEL_PLAN = "0";          // 計画から削除
        private const string CANCEL_RECEPT = "1";        // 予約から削除
        private const string CANCEL_RAITEN = "2";        // 来店受付から削除

        /// <summary>
        /// エラー時に返す予約情報
        /// </summary>
        private readonly WashWaitInfo ERROR = new WashWaitInfo()
        {
            Result = (int)ReservErr.FreeReservErr
        };

        /// <summary>
        /// 洗車計画Type
        /// </summary>
        public enum WashListType
        {
            WashAppleWatch = 0,             // AppleWatchの洗車リスト取得
            WipeAppleWatch,                 // AppleWatchの拭き上げリスト取得
            WashReserv,                     // 予約の洗車枠を取得情報
            WashWaitTime,                   // 洗車待ち時間取得
            WashWaitTimeAndGetFreeFrame,    // 洗車待ち時間取得 ＋ 無料の洗車枠取得
            WashReservDetail,               // 洗車予約(予約詳細画面用)
            WashReservKeep                  // 洗車予約(外出用)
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

            // 洗車リストを取得する
            List<WashInfoDTO> list = DbContext.VehicleWash.SelectCarWashList(cdKaisya, cdTenpo, washDate);

            // 洗車計画を作成する
            WashWaitList data = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now, WashListType.WashWaitTime, list);

            // 洗車計画を作成する
            var reserv = new VehicleWashReservInfo();
            reserv.cdKaisya = cdKaisya;
            reserv.cdTenpo = cdTenpo;
            reserv.WashCompleteTime = DateTime.Now;
            WashWaitInfo ret = GetFreeWashFrame(WashListType.WashWaitTime, data.TimeTable, reserv);

            return ret.WaitTime;
        }
        #endregion

        #region 予約登録
        /// <summary>
        /// 無料洗車予約 + 待ち時間取得
        /// </summary>
        public WashWaitInfo SetFreeReservWash(string cdKaisya, string cdTenpo, decimal rttId, decimal cdVcl)
        {
            // 現在の待ち時間を取得する
            int washWaitTime = this.GetWashWaitTime(cdKaisya, cdTenpo);

            // 洗車日
            var washDate = DateTime.Now.ToWashPlan();

            // 洗車リストを取得する
            List<WashInfoDTO> list = DbContext.VehicleWash.SelectCarWashList(cdKaisya, cdTenpo, washDate);

            // 洗車計画を作成する
            WashWaitList data = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now, WashListType.WashWaitTimeAndGetFreeFrame, list);

            var reserv = new VehicleWashReservInfo();
            reserv.cdKaisya = cdKaisya;
            reserv.cdTenpo = cdTenpo;
            reserv.cdVcl = cdVcl;
            reserv.rttId = rttId;
            reserv.WashCompleteTime = DateTime.Now;

            // 洗車計画を作成する
            WashWaitInfo ret = GetFreeWashFrame(WashListType.WashWaitTimeAndGetFreeFrame, data.TimeTable, reserv);

            // 洗車待ち時間を加算する
            TimeSpan ts = ret.WashEndTime - ret.WashStartTime;
            ret.WashStartTime = DateTime.Now.AddMinutes(washWaitTime);

            ret.WashEndTime = DateTime.Now.AddMinutes(washWaitTime);
            ret.WashEndTime = ret.WashEndTime.Add(ts);

            ret.WashEndTime = (ret.WashEndTime.Day == DateTime.Now.Day) ? ret.WashEndTime : DateTime.Today.AddDays(1).AddSeconds(-1);
            
            return ret;

        }

        /// <summary>
        /// サービス洗車予約(SMB予約用)
        /// </summary>
        /// <returns></returns>
        public int SetReservWashSMB(string cdKaisya, string cdTenpo, decimal cdYoyaku, decimal cdVcl, decimal? rttId, DateTime WashCompTime, string ddSeibiComp, string tmSeibiComp)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 洗車完了予定日時を文字列変換する
            string washCompTimeStr = WashCompTime.ToWashPlan();

            // 洗車リストを取得する
            List<WashInfoDTO> carWashList = this.DbContext.VehicleWash.SelectCarWashList(cdKaisya, cdTenpo, washCompTimeStr);
            WashWaitList washWaitList = this.CreateWashPlan(cdKaisya, cdTenpo, WashCompTime, WashListType.WashReserv, carWashList);

            // 予約登録情報を設定する
            var vehicleWashReservInfoData = new VehicleWashReservInfo() 
            {
                cdKaisya = cdKaisya,
                cdTenpo = cdTenpo,
                cdVcl = cdVcl,
                yoyakuId = cdYoyaku,
                kbLink = L3Constant.DB.KB_LINK.SMB,
                rttId = rttId,
                WashCompleteTime = WashCompTime
            };

            // 予約登録
            WashWaitInfo washWaitInfodata = this.GetFixedWashFrame(washWaitList.TimeTable, WashListType.WashReserv, RESERV_SMB, vehicleWashReservInfoData, ddSeibiComp, tmSeibiComp);

            return washWaitInfodata.Result;
        }

        /// <summary>
        /// サービス洗車予約枠確認(外出用)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="div"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku"></param>
        /// <param name="rttId"></param>
        /// <param name="washCompTime"></param>
        /// <returns></returns>
        public WashWaitInfo SetReservWashKeep(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId, DateTime washCompTime)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (String.IsNullOrEmpty(div))
                throw new ArgumentException("Argument Err (div)");

            // 洗車完了予定日時を文字列変換する
            string washCompTimeStr = washCompTime.ToWashPlan();

            // 洗車リストを取得する
            List<WashInfoDTO> carWashList = DbContext.VehicleWash.SelectCarWashList(cdKaisya, cdTenpo, washCompTimeStr);

            // 指定時間の1時間前に開始する予約を試る
            List<TimeTable> tt = CreateTimeSchedule(cdKaisya, cdTenpo, washCompTimeStr);
            washCompTime = washCompTime.AddHours(-1);
            washCompTime = washCompTime.AddMinutes(tt[washCompTime.Hour].param.GetSpecTime());

            WashWaitList washWaitList = CreateWashPlan(cdKaisya, cdTenpo, washCompTime, WashListType.WashReservKeep, carWashList);

            // 予約登録情報を設定する
            var vehicleWashReservInfoData = new VehicleWashReservInfo()
            {
                cdKaisya = cdKaisya,
                cdTenpo = cdTenpo,
                cdVcl = cdVcl,
                yoyakuId = cdYoyaku,
                kbLink = L3Constant.DB.KB_LINK.OMOTENASHI,
                rttId = rttId,
                WashCompleteTime = washCompTime,
            };

            // 対象時間の枠が空いているか確認する
            DateTime start = washCompTime.AddMinutes(-washWaitList.TimeTable[washCompTime.Hour].param.GetSpecTime());
            if (start.Hour < washCompTime.Hour && washCompTime.Hour == 0) 
            {
                start = start.AddMinutes(-start.Minute);    // 00分
            }
            else if (start.Hour < washCompTime.Hour)
            {
                start = washCompTime.AddMinutes(-washWaitList.TimeTable[washCompTime.Hour - 1].param.GetSpecTime());
            }
            TimeSchedule t = washWaitList.TimeTable[start.Hour].schedule.First(s => s.IsInTime(start));

            int? washNo = DbContext.VehicleWash.GetWashNo(cdKaisya, cdTenpo, cdVcl, cdYoyaku, rttId);

            // 結果を登録し返却 
            if (t.data.Count == 0) 
            {
                // 元の予約をキャンセルする
                if (washNo.HasValue)
                    SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, cdYoyaku, rttId);
                // 新たに枠を取得し返却
                return GetFixedWashFrame(washWaitList.TimeTable, WashListType.WashReservKeep, RESERV_RAITEN, vehicleWashReservInfoData);
            }
            else
            {
                // 枠が空いていなかった場合は元々確保していた枠の情報を返す
                if (washNo.HasValue)
                {
                    var info = washWaitList.data.Single(row => row.NO_WASH == washNo);
                    return new WashWaitInfo()
                    {
                        Result = (int)ReservErr.FreeReservErr,
                        WashDate = info.DD_WASHPLAN,
                        WashEndTime = info.DT_WORKCOMP,
                        WashNo = info.NO_WASH,
                        WashStartTime = info.DT_WORKSTART
                    };
                }
                else
                {
                    // 枠の確保が出来ていなかった場合
                    return ERROR;
                }
            }
        }

        /// <summary>
        /// サービス洗車予約(詳細画面用)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="targetDate">対象日時</param>
        /// <returns>WashWaitInfo.Result - 正常終了:0, 予約枠が取得できなかった場合:1</returns>
        public WashWaitInfo SetReservDetail(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdYoyaku, DateTime targetDate)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 洗車完了予定日時を文字列変換する
            string washDate = targetDate.ToWashPlan();

            // 洗車リストを取得する
            List<WashInfoDTO> list = DbContext.VehicleWash.SelectCarWashList(cdKaisya, cdTenpo, washDate);
            WashWaitList washWaitList = CreateWashPlan(cdKaisya, cdTenpo, targetDate, WashListType.WashReservDetail, list);

            // 予約登録情報を設定する
            var targetList = washWaitList.TimeTable.Where(t => (t.param.TM_WASHHOUR > targetDate.Hour && !t.IsFull(0)) ||
                                                               (t.param.TM_WASHHOUR == targetDate.Hour && !t.IsFull(targetDate.Minute)));
            if (targetList.Any()) 
            {
                // 空き枠取得
                var blankFrame = targetList.SelectMany(t => t.schedule)
                    .OrderBy(s => s.StartTime)
                    .Where(s => s.StartTime > targetDate && s.data.Count == 0);

                if (blankFrame.Any()) 
                {
                    var vehicleWashReservInfoData = new VehicleWashReservInfo()
                    {
                        cdKaisya = cdKaisya,
                        cdTenpo = cdTenpo,
                        cdVcl = cdVcl,
                        yoyakuId = cdYoyaku,
                        kbLink = L3Constant.DB.KB_LINK.OMOTENASHI,
                        rttId = null,
                        WashCompleteTime = blankFrame.First().EndTime
                    };

                    // 予約登録
                    WashWaitInfo washWaitInfodata = GetFixedWashFrame(washWaitList.TimeTable, WashListType.WashReservDetail, RESERV_RECEPT, vehicleWashReservInfoData);
                    return washWaitInfodata;
                }
                else 
                {
                    return ERROR;
                }
            }
            else 
            {
                // 空き枠が存在しない
                return ERROR;
            }
        }

        #endregion

        #region 予約キャンセル
        /// <summary>
        /// 予約キャンセル(洗車予約データより)
        /// </summary>
        public int SetReservWashCancel(string cdKaisya, string cdTenpo, decimal cdVcl, string washPlan, int washNo)
        {
            int cnt = 0;

            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (String.IsNullOrEmpty(washPlan))
                throw new ArgumentException("Argument Err (washPlan)");

            // 作業実績Noの取得
            int? workActNo = DbContext.VehicleWash.GetNowWashPlanWorkActNo(cdKaisya, cdVcl, washPlan, washNo);
            if (workActNo.HasValue)
            {
                // 車両作業実績テーブルの洗車No、計画日をNULL更新する
                cnt = DbContext.VehicleWash.UpdateReservCancelWorkActual(cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, workActNo.Value, null, null);
                if (cnt == 0)
                    Log.Info(string.Format("UpdateReservCancelWorkActual param={cdKaisya:{0} cdTenpo:{1} div:{2} div:{3} cdVcl:{4} workActNo:{5}}", cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, workActNo));

                // 車両ステータステーブルの洗車No、計画日をNULL更新する
                cnt = DbContext.VehicleWash.UpdateReservCancelVehicleStatus(cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, null, null, null);
                if (cnt == 0)
                    Log.Info(string.Format("UpdateReservCancelVehicleStatus param={cdKaisya:{0} cdTenpo:{1} div:{2} div:{3} cdVcl:{4}", cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl));
            }

            int ret =  SetReservWashCancelCommon(cdKaisya, cdTenpo, CANCEL_PLAN, cdVcl, washPlan, washNo, null, null);

            return ((ret > 0) ? (int)ReservErr.OK : (int)ReservErr.FreeReservErr);
        }

        /// <summary>
        /// 予約キャンセル(洗車予約データより)
        /// </summary>
        public int SetReservWashCancelRaiten(string cdKaisya, string cdTenpo, decimal cdVcl, string washPlan, int washNo)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (String.IsNullOrEmpty(washPlan))
                throw new ArgumentException("Argument Err (washPlan)");

            return SetReservWashCancelCommon(cdKaisya, cdTenpo, CANCEL_PLAN, cdVcl, washPlan, washNo, null, null);
        }

        /// <summary>
        /// 予約キャンセル(予約ID or 来店通知ID)
        /// </summary>
        public int SetReservWashCancel(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (String.IsNullOrEmpty(div))
                throw new ArgumentException("Argument Err (div)");

            int cnt = 0;
            switch (div)
            {
                case CANCEL_RECEPT:

                    // 必須チェック
                    if (cdYoyaku == null)
                        throw new ArgumentException("Argument Err (cdYoyaku)");

                    cnt = SetReservWashCancelCommon(cdKaisya, cdTenpo, CANCEL_RECEPT, cdVcl, null, null, cdYoyaku, null);
                    break;
                case CANCEL_RAITEN:

                    // 必須チェック
                    if (rttId == null)
                        throw new ArgumentException("Argument Err (rttId)");

                    cnt = SetReservWashCancelCommon(cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, null, null, null, rttId);
                    break;
            }

            return cnt;
        }

        /// <summary>
        /// 予約キャンセルをする
        /// </summary>
        private int SetReservWashCancelCommon(string cdKaisya, string cdTenpo, string div, decimal cdVcl, string washPlan, int? washNo, decimal? cdYoyaku, decimal? rttId)
        {
            int result = 0;
            int cnt = 0;

            // 予約をキャンセルする
            cnt = DbContext.VehicleWash.UpdateReservCancel(cdKaisya, cdTenpo, div, washPlan, washNo, cdYoyaku, rttId);
            if (cnt == 0) result = 3;

            // 登録エラー
            if (result != 0) 
            {
                throw new ApplicationException(
                    string.Format("DB Update Err (AC9L30914 SetReservWashCancel kaisyaCd:{0} tenpoCd:{1} div:{2} cdVcl:{3} washPlan:{4} washNo:{5} cdYoyaku:{6} rttId:{7}",
                                                                                cdKaisya, cdTenpo, div, cdVcl, GetLogString(washPlan), GetLogString(washNo), GetLogString(cdYoyaku), GetLogString(rttId)));
            }

            return cnt;
        }

        #endregion

        #region データリスト取得

        /// <summary>
        /// 洗車待ちアンドン表示
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public VehicleWashNumberModel GetVehicleWashNumber(string cdKaisya, string cdTenpo)
        {

            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            var ret = new VehicleWashNumberModel();

            WASH_ANDON_DTO andon = this.DbContext.VehicleWash.GetWashAndon(cdKaisya, cdTenpo, DateTime.Now.ToString("yyyyMMdd"));
            // 待ち枠
            ret.wait.TotalNumber = andon.WAIT_TOTAL;
            ret.wait.FreeNumber = andon.WAIT_OMOTENASHI;
            ret.wait.MaintNumber = andon.WAIT_SMB;
            ret.wait.OtherNumber = andon.WAIT_OTHER;

            // 完了枠
            ret.comp.TotalNumber = andon.COMP_TOTAL;
            ret.comp.FreeNumber = andon.COMP_OMOTENASHI;
            ret.comp.MaintNumber = andon.COMP_SMB;
            ret.comp.OtherNumber = andon.COMP_OTHER;

            return ret;
        }


        /// <summary>
        /// 洗車待ちリスト取得
        /// </summary>
        public List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh = "0")
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, kbTanmatsh:{3}", cdKaisya, cdTenpo, cdSyain, kbTanmatsh));

            string targetDate = DateTime.Now.ToWashPlan();
            List<WashInfoDTO> list = this.DbContext.VehicleWash.GetWashInfoListAW(cdKaisya, cdTenpo, targetDate, cdSyain, kbTanmatsh);

            // 洗車計画を作成する
            WashWaitList data = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now, WashListType.WashAppleWatch, new List<WashInfoDTO>());

            // 開始時間算出
            foreach (int i in Enumerable.Range(0, list.Count))
                list[i] = SetWorkStartTime(data.TimeTable, list[i]);

            // log出力
            OutputWashPlanEvidencdLog(this.DbContext.ProgramId, DateTime.Now, true, crtProgressLog(list, "洗車待ちリスト取得").ToString());

            return list.Select(row => new WashWaitVehicleInfo()
            {
                riksim = row.cstmrInfo.kjRikusim,       // 陸支コード
                gyotai = row.cstmrInfo.cdNogyotai,      // 業態コード
                kbsyasyu = row.cstmrInfo.kbNosyasyu,    // 車種区分
                addNumber = row.cstmrInfo.noNoseiri,
                cdVcl = row.CD_VCL,
                color = row.cstmrInfo.mjColor,
                mjSensya = row.cstmrInfo.mjSensya,    // 洗車名称
                mjMatigaisyutsu = (row.cstmrInfo.mjMatigaisyutsu == "1" ? "待ち" : "預り") , // 待ち外出名称
                Hikiwatasi = row.cstmrInfo.tmHikiYotei, // 引渡時間
                custmrMei = row.cstmrInfo.knOkyakume,
                custmrSei = row.cstmrInfo.knOkyakuse,
                InteriorOnly = row.cstmrInfo.fgSeiso,
                MainteFlg = row.cstmrInfo.fgService,
                model = row.cstmrInfo.mjSyasyu,
                rttId = row.CD_RTT.HasValue ? row.CD_RTT.Value : 1m,
                ryui = row.cstmrInfo.fgRyuui,
                userMei = row.cstmrInfo.knSiyomei,
                userSei = row.cstmrInfo.knSiyosei,
                user = row.cstmrInfo.knSiyosya,         // 使用者
                workEndTime = row.DT_WORKCOMP,
                workStartTime = row.DT_WORKSTART,
                workActStartTime = row.DT_WASH_START,   // 洗車開始時間
                FgService = row.cstmrInfo.fgService,
                Sntagyme = row.cstmrInfo.mjSntagyme,
                CdStatus = row.cstmrInfo.cdWashStat,
                FgExpress = row.cstmrInfo.fgExpress
            }).ToList();

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        }

        /// <summary>
        /// 拭き上げ待ちリスト取得
        /// </summary>
        public List<WashWaitVehicleInfo> GetVehicleWipeList(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh = "0")
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, kbTanmatsh:{3}", cdKaisya, cdTenpo, cdSyain, kbTanmatsh));

            string targetDate = DateTime.Now.ToWashPlan();
            List<WashInfoDTO> list = DbContext.VehicleWash.GetWipeInfoList(cdKaisya, cdTenpo, targetDate, cdSyain, kbTanmatsh);
            
            // 洗車計画作成 (タイムスケジュールだけほしいので。。。)
            WashWaitList ret = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now, WashListType.WipeAppleWatch, new List<WashInfoDTO>());

            // 開始時間算出
            for (int i = 0; i < list.Count; i++) 
                list[i] = SetWorkStartTime(ret.TimeTable, list[i]);

            // log出力
            OutputWashPlanEvidencdLog(this.DbContext.ProgramId, DateTime.Now, true, crtProgressLog(list, "拭上待ちリスト取得").ToString());

            // 出力
            return list.Select(row => new WashWaitVehicleInfo()
            {
                riksim = row.cstmrInfo.kjRikusim,       // 陸支コード
                gyotai = row.cstmrInfo.cdNogyotai,      // 業態コード
                kbsyasyu = row.cstmrInfo.kbNosyasyu,    // 車種区分
                addNumber = row.cstmrInfo.noNoseiri,
                cdVcl = row.CD_VCL,
                color = row.cstmrInfo.mjColor,
                mjSensya = row.cstmrInfo.mjSensya,    // 目的名称
                mjMatigaisyutsu = (row.cstmrInfo.mjMatigaisyutsu == "1" ? "待ち" : "預り"), // 入出庫区分名称
                Hikiwatasi = row.cstmrInfo.tmHikiYotei, // 引渡時間
                custmrMei = row.cstmrInfo.knOkyakume,
                custmrSei = row.cstmrInfo.knOkyakuse,
                InteriorOnly = row.cstmrInfo.fgSeiso,
                MainteFlg = row.cstmrInfo.fgService,
                model = row.cstmrInfo.mjSyasyu,
                rttId = row.CD_RTT.HasValue ? row.CD_RTT.Value : 1m,
                ryui = row.cstmrInfo.fgRyuui,
                userMei = row.cstmrInfo.knSiyomei,
                userSei = row.cstmrInfo.knSiyosei,
                user = row.cstmrInfo.knSiyosya,         // 使用者
                workEndTime = row.DT_WORKCOMP,
                workStartTime = row.DT_WORKSTART,
                workActStartTime = row.DT_WASH_START,   // 洗車開始時間
                FgService = row.cstmrInfo.fgService,
                Sntagyme = row.cstmrInfo.mjSntagyme,
                CdStatus = row.cstmrInfo.cdWashStat,
                FgExpress = row.cstmrInfo.fgExpress
            }).ToList();

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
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
            
            string cdStatusDB = "01";
            switch (cdStatus)
            {
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT:
                case L3Constant.DB.CD_STTSWORK.WASH_WAIT:
                case L3Constant.DB.CD_STTSWORK.WIPE_WAIT:
                    cdStatusDB = "01";
                    break;
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN:
                case L3Constant.DB.CD_STTSWORK.WASH_IN:
                case L3Constant.DB.CD_STTSWORK.WIPE_IN:
                    cdStatusDB = "10";
                    break;
                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE:
                case L3Constant.DB.CD_STTSWORK.WASH_COMPLETE:
                case L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE:
                    cdStatusDB = "30";
                    break;
            }

            cnt = DbContext.VehicleWash.UpdateCarWashWipeUp(cdKaisya, cdTenpo, cdVcl, rttId, cdStatusDB, cdSyain, statusFlg);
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

            DbContext.VehicleWash.UpdateCarStatusWork(cdKaisya, cdTenpo, cdVcl, rttId, cdStatus);

            return cnt;
        }


        #endregion

        #region 洗車計画
        /// <summary>
        /// 洗車計画を立てる
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="targetDate">計画作成基準日時</param>
        /// <param name="mode"></param>
        /// <param name="targetList">挿入データ</param>
        /// <param name="reserv"></param>
        /// <returns></returns>
        private WashWaitList CreateWashPlan(string cdKaisya, string cdTenpo, DateTime targetDate,
                                            WashListType mode, List<WashInfoDTO> targetList)
        {
            var dateStr = targetDate.ToWashPlan();
            StringBuilder start = crtStartLog(cdKaisya, cdTenpo, dateStr, mode, targetList);

            // Returnパラメータ作成
            var washList = new WashWaitList();

            // タイムスケジュールを作成
            washList.TimeTable = CreateTimeSchedule(cdKaisya, cdTenpo, dateStr);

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

            StringBuilder Progress1 = crtProgressLog(free, "Cal Start Time", "freeList");
            StringBuilder Progress2 = crtProgressLog(reserv, "Cal Start Time", "reserv");

            // 予約枠から詰め込む
            foreach (var r in reserv)
            {
                // 対象時の枠を走査
                if (washList.TimeTable.Exists(t => t.param.TM_WASHHOUR == r.DT_WORKSTART.Hour))
                {
                    foreach (var s in washList.TimeTable.Single(t => t.param.TM_WASHHOUR == r.DT_WORKSTART.Hour).schedule)
                    {
                        // 作業開始時間が枠に入っているかチェックする
                        if (s.IsInTime(r.DT_WORKSTART))
                        {
                            // 時間枠に登録
                            if (s.data.Count > 0)
                                r.KB_SCSUPPORT = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                            else
                                r.KB_SCSUPPORT = L3Constant.DB.KB_SCSUPPORT.NONE;
                            r.delete = true;
                            s.data.Add(r);
                            washList.data.Add(r);
                        }
                    }
                }
            }
            // 無料枠を詰め込む
            var schedules = washList.TimeTable
                // 現在時間以降
                .Where(t => t.param.TM_WASHHOUR >= targetDate.Hour)
                // 枠を抽出
                .Select(t =>
                {
                    return t.schedule
                        // 空きのみ
                        .Where(s => s.data.Count == 0 && s.StartTime > targetDate)
                        .Select(s => new { Schedule = s, ReqTime = t.param.GetSpecTime() });
                })
                .SelectMany(t => t);
            foreach (var s in schedules)
            {
                if (free.Any())
                {
                    var elm = free.First();
                    elm.KB_SCSUPPORT = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                    elm.DT_WORKSTART = elm.DT_WORKCOMP.AddMinutes(-s.ReqTime);
                    s.Schedule.data.Add(elm);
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
                elm.DT_WORKSTART = s.EndTime.AddMinutes(-washList.TimeTable.Last().param.GetSpecTime());
                s.data.Add(elm);
                washList.data.Add(elm);
                free.RemoveAt(0);
            }

            // 作業開始時間順に並べ替える
            washList.data = washList.data.OrderBy(o => o.DT_WORKSTART).ToList();

            StringBuilder end = crtEndLog(washList);
            OutputWashPlanEvidencdLog(DbContext.ProgramId,
                                      DateTime.Now,
                                      true,
                                      start.ToString() + Progress1.ToString() + Progress2.ToString() + end.ToString());

            return washList;
        }


        /// <summary>
        /// 洗車空き時間＋空の洗車枠を取得
        /// </summary>
        /// <returns></returns>
        private WashWaitInfo GetFreeWashFrame(WashListType mode, List<TimeTable> timeSchedule, VehicleWashReservInfo reserv)
        {
            var result = new WashWaitInfo();
            result.Result = (int)ReservErr.FreeReservErr;
            DateTime targetDate = reserv.WashCompleteTime;
            TimeSchedule frame = null;

            // 予約情報から探す
            foreach (TimeTable t in timeSchedule)
            {
                foreach (TimeSchedule s in t.schedule) 
                {
                    if (s.Used || s.IsInTime(targetDate))
                    {
                        // 現在時間枠もしくは
                        // 割当済み枠の時間を加算
                        result.WaitTime += (int)Math.Ceiling(t.param.GetSpecTime());
                    }
                    else if (s.StartTime > targetDate && !s.Used)
                    {
                        // 空き枠を取得しループを抜ける
                        frame = s;
                        break;
                    }
                }
                if (frame != null)
                    break;
            }

            if (frame != null)
            {
                result.Result = (int)ReservErr.OK;
                result.WashDate = targetDate.ToWashPlan();
                result.WashNo = GetNextWashNo(reserv.cdKaisya, reserv.cdTenpo, result.WashDate);
                result.WaitTime += (int)Math.Ceiling(frame.HourPerAmount);
                result.WashStartTime = frame.StartTime;
                result.WashEndTime = frame.EndTime;

                if (mode == WashListType.WashWaitTimeAndGetFreeFrame)
                {
                    // 予約情報を登録
                    var sData = new SetReservWashInfo();
                    sData.cdKaisya = reserv.cdKaisya;
                    sData.cdTenpo = reserv.cdTenpo;
                    sData.cdVcl = reserv.cdVcl;
                    sData.yoyakuId = reserv.yoyakuId;
                    sData.rttId = reserv.rttId;
                    sData.WashStartTime = result.WashStartTime;
                    sData.WashEndTime = result.WashEndTime;
                    sData.WashDate = result.WashDate;
                    sData.WashNo = result.WashNo;

                    // 無料枠の取得
                    int res = SetFreeReservWash(sData);
                    if (res != 0)
                        result.Result = (int)ReservErr.FreeReservErr;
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
            var dto = new TVWL315T_DTO();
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

            // 洗車予約を登録確認
            if (DbContext.VehicleWash.GetWashVehicleIsPlan(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdYoyaku, dto.CdRtt) == 1)
            {
                // 洗車予約をキャンセルする
                cnt = SetReservWashCancel(dto.CdKaisya, dto.CdTenpo, CANCEL_RAITEN, dto.CdVcl, dto.CdYoyaku, dto.CdRtt);
                if (cnt == 0) result = 1;
            }
            // 洗車予約を登録する
            cnt = DbContext.VehicleWash.SetReserv(dto);
            if (cnt == 0) result = 2;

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
                                               VehicleWashReservInfo reservData,
                                               string ddSeibiComp = null,
                                               string tmSeibiComp = null)
        {
            var rData = new WashWaitInfo();
            rData.Result = (int)ReservErr.OK;
            rData.WashEndTime = reservData.WashCompleteTime;

            // 作業開始時間を取得
            var wData = new WashInfoDTO();
            wData.DT_WORKCOMP = rData.WashEndTime;
            wData.DD_WASHPLAN = reservData.WashCompleteTime.ToWashPlan();
            wData = SetWorkStartTime(timeSchedule, wData);

            var setData = new SetReservWashInfo();
            setData.cdKaisya = reservData.cdKaisya;
            setData.cdTenpo = reservData.cdTenpo;
            setData.cdVcl = reservData.cdVcl;
            setData.yoyakuId = reservData.yoyakuId;
            setData.rttId = reservData.rttId;
            setData.WashDate = reservData.WashCompleteTime.ToWashPlan();
            setData.WashNo = GetNextWashNo(reservData.cdKaisya, reservData.cdTenpo, setData.WashDate);
            setData.WashStartTime = wData.DT_WORKSTART;
            setData.WashEndTime = wData.DT_WORKCOMP;
            setData.kbScSuport = L3Constant.DB.KB_SCSUPPORT.NONE;
            setData.ddSeibiComp = ddSeibiComp;
            setData.tmSeibiComp = tmSeibiComp;

            // 作業開始時間の時刻を取得
            int hour = int.Parse(wData.DT_WORKSTART.ToString("HH"));

            // 予約情報から探す
            foreach (TimeTable t in timeSchedule.Where(t => t.param.TM_WASHHOUR == hour))
            {
                // 洗車計画日から同一時間帯を探す
                if (hour == t.param.TM_WASHHOUR)
                {
                    // スケジュールがない時は強制に登録する
                    if (t.schedule.Count == 0)
                    {
                        setData.kbScSuport = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                        break;
                    }

                    // 時間帯で探す
                    foreach (TimeSchedule s in t.schedule)
                    {
                        // 指定の時間帯にあるかつデータが含まれているか確認する
                        if (s.IsInTime(wData.DT_WORKSTART) && s.data.Count > 0)
                        {
                            setData.kbScSuport = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                            break;
                        }
                    }
                }
            }

            // 有料枠のデータを登録する
            int cnt = SetFixedReservWash(setData, div);

            // 登録結果格納
            rData.WashNo = setData.WashNo;
            rData.WashStartTime = setData.WashStartTime;
            rData.WaitTime = setData.WaitTime;
            rData.WashDate = setData.WashDate;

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
            var dto = new TVWL315T_DTO();
            dto.CdKaisya = setData.cdKaisya;    // 
            dto.CdTenpo = setData.cdTenpo;      //
            dto.DdWashPlan = setData.WashDate;  // 
            dto.NoWash = setData.WashNo;
            dto.CdVcl = setData.cdVcl;          //
            dto.CdYoyaku = setData.yoyakuId;    //
            dto.CdRtt = setData.rttId;          // 
            dto.KbReserv = L3Constant.DB.KB_RESERV.RESERV;
            dto.ddSeibiComp = setData.ddSeibiComp;
            dto.tmSeibiComp = setData.tmSeibiComp;

            switch (div) 
            {
                case RESERV_SMB:    // SMB
                    dto.KbLink = L3Constant.DB.KB_LINK.SMB;
                    canceldiv = CANCEL_RECEPT;
                    break;
                case RESERV_RECEPT:    // 予約
                    dto.KbLink = L3Constant.DB.KB_LINK.OMOTENASHI;
                    canceldiv = CANCEL_RECEPT;
                    break;
                case RESERV_RAITEN:    // 来店
                    dto.KbLink = L3Constant.DB.KB_LINK.OMOTENASHI;
                    canceldiv = CANCEL_RAITEN;
                    break;

            }
            dto.KbScSupport = setData.kbScSuport;
            dto.DtWorkComp = setData.WashEndTime;
            dto.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;

            // 洗車予約を確認する
            if (DbContext.VehicleWash.GetWashVehicleIsPlan(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdYoyaku, dto.CdRtt) == 1)
            {
                // 洗車予約をキャンセルする
                SetReservWashCancel(dto.CdKaisya, dto.CdTenpo, canceldiv, dto.CdVcl, dto.CdYoyaku, dto.CdRtt);
            }

            // 洗車予約を登録する
            DbContext.VehicleWash.SetReserv(dto);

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
                    data.DT_WORKSTART = startTime;

                    // 開始の時間
                    var starthour = int.Parse(startTime.ToString("HH"));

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
                            data.DT_WORKSTART = data.DT_WORKCOMP.AddMinutes(-(timeSchedule[idx].param.GetSpecTime()));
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
        /// 次の洗車番号を取得する
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="targetTime"></param>
        /// <returns></returns>
        private int GetNextWashNo(string kaisyaCd, string tenpoCd, string ddWashPlan)
        {
            // 現在の番号を取得
            int nIdx = DbContext.VehicleWash.GetMaxWashNoAssign(kaisyaCd, tenpoCd, ddWashPlan);
            return nIdx + 1;
        }

        /// <summary>
        /// タイムスケジュールを作成する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="targetDate"></param>
        private List<TimeTable> CreateTimeSchedule(string cdKaisya, string cdTenpo, string targetDate)
        {
            // 1時間当たりの洗車時時間を取得する
            List<WashHourMasterDTO> master = DbContext.VehicleWash.GetOneHourParameter(cdKaisya, cdTenpo, targetDate);

            int year = Int32.Parse(targetDate.Substring(0, 4));
            int month = Int32.Parse(targetDate.Substring(4, 2));
            int day = Int32.Parse(targetDate.Substring(6, 2));

            // タイムスケジュール
            var data = new List<TimeTable>();

            // タイムスケジュール作成
            foreach (int i in Enumerable.Range(0, 24))
            {
                // タイム
                var work = new TimeTable();
                work.param = new WashHourMasterDTO();
                work.param.DD_WASHPLAN = targetDate;
                work.param.TM_WASHHOUR = i;
                work.param.NO_HOURSPEC = 0;
                work.MaxSetCnt = 0;           // スケジュールに登録可能な台数

                // マスタに時間データのチェック
                foreach (WashHourMasterDTO dto in master)
                {
                    // 着工時間がある
                    if (dto.TM_WASHHOUR == work.param.TM_WASHHOUR)
                    {
                        work.param = dto;
                        work.MaxSetCnt = work.param.NO_HOURSPEC;
                        break;
                    }
                }
                /* 枠がないところ全時間とする */
                if (work.param.NO_HOURSPEC == 0)
                {
                    var sc = new TimeSchedule();
                    sc.StartTime = new DateTime(year, month, day, work.param.TM_WASHHOUR, 0, 0);
                    sc.EndTime = sc.StartTime.AddHours(1);
                    sc.HourPerAmount = 60;
                    // スケジュールを登録する
                    work.schedule.Add(sc);
                }
                else
                {
                    // 1回の洗車に必要な時間
                    double unitTime = work.param.GetSpecTime();
                    var start = new DateTime(year, month, day, work.param.TM_WASHHOUR, 0, 0);
                    // 時間当たりの枠を作成する
                    for (int j = 0; j < work.param.NO_HOURSPEC; j++)
                    {
                        var sc = new TimeSchedule();

                        sc.StartTime = start.AddMinutes(j * unitTime);
                        sc.EndTime = sc.StartTime.AddMinutes(unitTime);
                        sc.HourPerAmount = unitTime;

                        if ((j + 1) == work.param.NO_HOURSPEC) 
                        {
                            var now = new DateTime(year, month, day, work.param.TM_WASHHOUR, 0, 0);
                            sc.EndTime = now.AddHours(1);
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

        #region 共通処理
        /// <summary>
        /// log出力用にデータを変換する
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        private string GetLogString(object val) 
        {
            return val != null ? val.ToString() : "null";
        }

        /// <summary>
        /// log出力用のファイル名取得
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        private string GetLogFileName(WashListType val)
        {
            return DbContext.ProgramId;
        }
        #endregion


        #region ログ出力
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private StringBuilder crtStartLog(string cdKaisya, string cdTenpo, string targetDate, WashListType mode, List<WashInfoDTO> targetList)
        {
            StringBuilder ret = new StringBuilder();

            ret.AppendLine(string.Format("CreateWashPlan: kaisya=\"{0}\", tenpo=\"{1}\", targetDate=\"{2}\", mode=\"{3}\"", cdKaisya, cdTenpo, targetDate, mode));
            ret.AppendLine("");
            ret.AppendLine(string.Format("[targetList]"));
            for (int i = 0; i < targetList.Count; i++)
                ret.AppendLine(getWashInfoLog(targetList[i]));

            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private StringBuilder crtProgressLog(List<WashInfoDTO> targetList, string title = "", string msg = "")
        {
            StringBuilder ret = new StringBuilder();
            ret.AppendLine("");
            ret.AppendLine(string.Format("[progress {0} , {1}]", "Info:" + title, (msg != "" ? "Msg:" + msg : "")));
            for (int i = 0; i < targetList.Count; i++)
                ret.AppendLine(getWashInfoLog(targetList[i]));

            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private StringBuilder crtEndLog(WashWaitList targetList)
        {
            StringBuilder ret = new StringBuilder();

            ret.AppendLine("");
            ret.AppendLine(string.Format("[timeSchedule]"));
            for (int i = 0; i < targetList.TimeTable.Count; i++)
            {
                ret.AppendLine(string.Format("  WashPlan:{0}, hour:{1}, OneHourSpec:{2}, SpecTime:{3} "
                                            , targetList.TimeTable[i].param.DD_WASHPLAN
                                            , targetList.TimeTable[i].param.TM_WASHHOUR.ToString("00")
                                            , targetList.TimeTable[i].param.NO_HOURSPEC
                                            , targetList.TimeTable[i].param.GetSpecTime()));

                for (int j = 0; j < targetList.TimeTable[i].schedule.Count; j++)
                {
                    TimeSchedule tWork = targetList.TimeTable[i].schedule[j];
                    ret.AppendLine(string.Format("    No:" + (j + 1).ToString("00") + " st:{0}  ed:{1}", tWork.StartTime.ToString("yyyy/MM/dd HH:mm:ss"), tWork.EndTime.ToString("yyyy/MM/dd HH:mm:ss")));

                    for (int k = 0; k < tWork.data.Count; k++)
                        ret.AppendLine(getWashInfoLog(tWork.data[k]));
                }
            }

            ret.AppendLine("");
            ret.AppendLine(string.Format("[resultList]"));
            for (int i = 0; i < targetList.data.Count; i++)
                ret.AppendLine(getWashInfoLog(targetList.data[i]));

            return ret;
        }

        private string getWashInfoLog(WashInfoDTO work)
        {
            return string.Format("      rtt:{0}, vcl:{1}, yoyaku:{2}, washPlan:{3}, washNo:{4}, sc:{5}, reserv:{6}, start:{7}, end:{8}"
                                     , work.CD_RTT, work.CD_VCL, work.CD_YOYAKU
                                     , work.DD_WASHPLAN, work.NO_WASH
                                     , work.KB_SCSUPPORT
                                     , work.KB_RESERV
                                     , work.DT_WORKSTART, work.DT_WORKCOMP);
        }

        /// <summary>
        /// 洗車計画のエビデンス出力
        /// </summary>
        public static void OutputWashPlanEvidencdLog(string appId, DateTime rcvDate, bool fileType, string content)
        {
            // 出力フォルダ
            string cfg = ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.Path"];

            // web.configが定義されてないと出力しない
            if (cfg == null || cfg.Equals(""))
                return;

            string folderPath = Path.Combine(cfg, DateTime.Now.ToString("yyyyMMdd"), appId);

            // フォルダがない場合は作成する
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(@folderPath);

            // ファイル名
            string fileName = Path.Combine(folderPath, rcvDate.ToString("yyyyMMdd") + "_WashPlan.txt");
            try
            {
                // ファイルに書き込む
                using (var evidence = new StreamWriter(fileName, true))
                {
                    evidence.WriteLine(string.Format("----{0} {1}--------------------------------------------------------------"
                                       , "WashPlan Log Output Start", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.ffff")));
                    evidence.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("wash plan. evidence output err : appid:{0}, message:{1}", appId, ex.Message));
            }
        }

        #endregion
    }
}
