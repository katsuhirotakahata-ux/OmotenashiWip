using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;
using Microsoft.VisualBasic;

namespace Lexus.Omotenashi.L0Biz.Service
{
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

        public static string ToStr<T>(this Nullable<T> obj) where T : struct
        {
            if (obj.HasValue)
                return obj.Value.ToString();
            else
                return "null";
        }

        public static string ToStr(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return "null";
            else
                return str;
        }
    }

    public class VehicleWashService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashService
    {

        #region 変数
        #endregion

        #region 定数
        private const string FUNC_ID = "AC9L30914";
        private enum ReservDiv
        {
            RESERV_SMB,           // SMBから予約
            RESERV_RECEPT,        // 予約から予約
            RESERV_RAITEN,        // 来店受付から予約
            RESERV_DETAIL,        // 詳細から予約
        }
        private const string RESERV_CUSTOMER = "4";      // フロア管理、エリア管理から予約

        private const string CANCEL_PLAN = "0";          // 計画から削除
        private const string CANCEL_RECEPT = "1";        // 予約から削除
        private const string CANCEL_RAITEN = "2";        // 来店受付から削除

        private const string SET = "1";   // 設定
        private const string CLEAR = "2";   // 初期化

        private const string WASH_PROCLIST = "0";   //洗車リスト or 拭上リスト
        private const string WASH_COMPLIST = "1";   //洗車拭上完了リスト

        /// <summary>
        /// 会社コード
        /// </summary>
        private const string KAISYA_CD = "kaisyaCd";

        /// <summary>
        /// 店舗コード
        /// </summary>
        private const string TENPO_CD = "tenpoCd";

        /// <summary>
        /// 来店通知ID
        /// </summary>
        private const string RTT_CD = "rttCd";


        /// <summary>
        /// 洗車iPad機能ID
        /// </summary>
        private const string WASH_FUNC_ID = "SC9L40101";

        /// <summary>
        /// 拭上iPad機能ID
        /// </summary>
        private const string WIPE_FUNC_ID = "SC9L40102";

        private const string CARWASH_WAIT = "3350";         /// 通知ID：洗車待ち
        private const string CARWASH_START = "3340";        /// 通知ID：洗車中
        private const string CARWASH_COMPLETE = "3360";     /// 通知ID：洗車完了
        private const string CARWIPE_WAIT = "3450";         /// 通知ID：拭上待ち
        private const string CARWIPE_START = "3440";        /// 通知ID：拭上中
        private const string CARWIPE_COMPLETE = "3460";     /// 通知ID：拭上完了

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
            /// <summary>
            /// iPadの洗車管理リスト取得
            /// </summary>
            WashManageList = 0,
            /// <summary>
            /// iPadの拭上管理リスト取得
            /// </summary>
            WipeManageList,
            /// <summary>
            /// 予約の洗車枠を取得情報
            /// </summary>
            WashReserv,
            /// <summary>
            /// 洗車待ち時間取得
            /// </summary>
            WashWaitTime,
            /// <summary>
            /// 洗車待ち時間取得 ＋ 無料の洗車枠取得
            /// </summary>
            WashWaitTimeAndGetFreeFrame,
            /// <summary>
            /// 洗車予約(予約詳細画面用)
            /// </summary>
            WashReservDetail,
            /// <summary>
            /// 洗車予約(外出用)
            /// </summary>
            WashReservKeep,
            /// <summary>
            /// 洗車予約(外出用)
            /// </summary>
            WashList,
            /// <summary>
            /// 洗車一覧リスト取得
            /// </summary>
            WashAllList,
            /// <summary>
            /// 洗車待ちリスト
            /// (セルフ洗車/サービス洗車一覧取得対応で追加)
            /// </summary>
            WashAppleWatch
        }

        /// <summary>
        /// 予約エラー
        /// </summary>
        public enum ReservErr
        {
            OK = 0,
            FreeReservErr = 1,
            ExpressReservErr = 2,
            SelfWashWontBeManaged = 10000, //セルフ洗車対応
            NothingWashPlan = 1101, //洗車計画0件時
        }

        /// <summary>
        /// 洗車紐づけエラー
        /// </summary>
        public enum LinkErr
        {
            OK = 0,
            WorkStart = -1,
            Err = -99
        }

        /// <summary>
        /// 洗車枠取り直しエラー
        /// </summary>
        public enum RetakeErr
        {
            Err = -1,
            OK = 0,
            NotLinked = 1,
            NotOverWrite = 2
        }

        /// <summary>
        /// 洗車開始予定日時取得エラー
        /// </summary>
        public enum WorkTimeErr
        {
            OK = 0,
            Err = -1
        }

        /// <summary>
        /// コンバート洗車エラー
        /// </summary>
        public enum cnvWashPlanErr
        {
            rtt = 1,
            OK = 0,
            Err = -1,
            NotPlan = -2,
            Length = -3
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

        #region 洗車計画情報取得

        /// <summary>
        /// 洗車計画情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<WashPlanInfo> GetWashPlanInfo(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? cdYoyaku, decimal? rttId)
        {

            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (cdYoyaku == null && rttId == null)
                throw new ArgumentException(string.Format("Argument Err (cdYoyaku:{0}, rttId:{1})",
                                                             cdYoyaku == null ? "null" : cdYoyaku.ToString(),
                                                             rttId == null ? "null" : rttId.ToString()));

            // 洗車計画情報を取得する
            List<TVWL315T_DTO> list = this.DbContext.VehicleWash.GetVehicleWashPlanRttOrYoyaku(cdKaisya, cdTenpo, rttId, cdYoyaku);
            List<WashPlanInfo> ret = new List<WashPlanInfo>();
            foreach (TVWL315T_DTO obj in list)
            {
                WashPlanInfo work = new WashPlanInfo();
                work.cdKaisya = obj.CdKaisya;
                work.cdTenpo = obj.CdTenpo;
                work.ddWashPlan = obj.DdWashPlan;
                work.noWash = obj.NoWash;
                work.cdVcl = obj.CdVcl;
                work.cdYoyaku = obj.CdYoyaku;
                work.rttId = obj.CdRtt;
                work.kbReserv = obj.KbReserv;
                work.kbLink = obj.KbLink;
                work.kbScSupport = obj.KbScSupport;
                work.dtExpress = obj.dtSetExpr;
                work.dtWorkComp = obj.DtWorkComp;
                ret.Add(work);
            }

            return ret;
        }

        /// <summary>
        /// 現在枠の洗車計画を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public NowWashPlanInfo GetNowWashPlanInfo(CommonParameter cp, decimal rttId)
        {
            string targetDate = DateTime.Now.ToWashPlan();
            List<WashInfoDTO> list = DbContext.VehicleWash.GetWashInfoList(cp.cdKaisya, cp.cdTenpo, targetDate);

            // 洗車計画を作成する
            WashWaitList data = CreateWashPlan(cp.cdKaisya, cp.cdTenpo, DateTime.Now, WashListType.WashAllList, list);

            var plan = data.Data.FirstOrDefault(r => r.CdRtt == rttId);

            NowWashPlanInfo nPlan = new NowWashPlanInfo();
            if (plan != null)
            {
                nPlan.DtWashStart = plan.DtWorkStartDisp;
                nPlan.DtWipeEnd = plan.DtWorkCompDisp;
            }

            return nPlan;
        }

        #endregion


        #region  待ち時間取得
        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <returns>洗車待ち時間(分)</returns>
        public int GetWashWaitTime(string cdKaisya, string cdTenpo)
        {
            // おもてなし-1219 調査
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("おもてなし-1219 GetWashWaitTime_SelectCarWashList(DB) Begin. kaisyaCd:{0}, tenpoCd:{1}", cdKaisya, cdTenpo));

            // 洗車日
            var washDate = DateTime.Now.ToWashPlan();

            // 洗車リストを取得する
            List<WashInfoDTO> list = DbContext.VehicleWash.SelectCarWashList(cdKaisya, cdTenpo, washDate);
            
            // おもてなし-1219 調査
            Log.Trace(string.Format("おもてなし-1219 GetWashWaitTime_SelectCarWashList(DB) End. elapsed:{0}, kaisyaCd:{1}, tenpoCd:{2}, washDate:{3}"
                , watch.Elapsed.ToString("s'.'ffff")
                , cdKaisya
                , cdTenpo
                , washDate.ToString()));


            // おもてなし-1219 調査
            var watch1 = Stopwatch.StartNew();
            Log.Trace(string.Format("おもてなし-1219 GetWashWaitTime_洗車計画作成  Begin. kaisyaCd:{0}, tenpoCd:{1}", cdKaisya, cdTenpo));

            // 洗車計画を作成する
            WashWaitList data = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now, WashListType.WashWaitTime, list);

            // 洗車計画を作成する
            var reserv = new VehicleWashReservInfo();
            reserv.CdKaisya = cdKaisya;
            reserv.CdTenpo = cdTenpo;
            reserv.WashCompleteTime = DateTime.Now;
            WashWaitInfo ret = GetFreeWashFrame(WashListType.WashWaitTime, data.TimeTable, reserv);

            // おもてなし-1219 調査
            Log.Trace(string.Format("おもてなし-1219 GetWashWaitTime_洗車計画作成 End. elapsed:{0}, kaisyaCd:{1}, tenpoCd:{2}, WashCompleteTime:{3}"
                , watch1.Elapsed.ToString("s'.'ffff")
                , cdKaisya
                , cdTenpo
                , reserv.WashCompleteTime.ToString()));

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
            reserv.CdKaisya = cdKaisya;
            reserv.CdTenpo = cdTenpo;
            reserv.CdVcl = cdVcl;
            reserv.RttId = rttId;
            reserv.WashCompleteTime = DateTime.Now;

            // 洗車計画を作成する
            WashWaitInfo ret = GetFreeWashFrame(WashListType.WashWaitTimeAndGetFreeFrame, data.TimeTable, reserv);

            return ret;
        }

        /// <summary>
        /// サービス洗車予約(SMB予約用)
        /// </summary>
        /// <returns></returns>
        // おもてなし-1300 add start 項目追加
        //public int SetReservWashSMB(string cdKaisya, string cdTenpo, decimal cdYoyaku, decimal cdVcl, decimal? rttId,
        //                            DateTime WashCompTime, string ddSeibiComp, string tmSeibiComp, string ddHYotei, string tmHYotei,
        //                            string CdJisekiSt, DateTime? dtDisable, string flRestore)
        //{
        public int SetReservWashSMB(string cdKaisya, string cdTenpo, decimal cdYoyaku, decimal cdVcl, decimal? rttId,
                                    DateTime WashCompTime, string ddSeibiComp, string tmSeibiComp, string ddHYotei, string tmHYotei,
                                    string CdJisekiSt, DateTime? dtDisable, string flRestore, string kbSensha)
        {
        // おもてなし-1300 add end 項目追加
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
            // おもてなし-1232 洗車キャンセル情報を追加
            var vehicleWashReservInfoData = new VehicleWashReservInfo()
            {
                CdKaisya = cdKaisya,
                CdTenpo = cdTenpo,
                CdVcl = cdVcl,
                YoyakuId = cdYoyaku,
                KbLink = L3Constant.DB.KB_LINK.SMB,
                RttId = rttId,
                WashCompleteTime = WashCompTime,
                DdSaGyoEnd = ddSeibiComp,
                TmSagyoEnd = tmSeibiComp,
                DdHYotei = ddHYotei,
                TmHYotei = tmHYotei,
                CdJisekiSt = CdJisekiSt,
                DtDisable = dtDisable,
                FlRestore = flRestore
                // おもてなし-1300 add start 項目追加
                ,KbSensha = kbSensha
                // おもてなし-1300 add end 項目追加
            };

            // 予約登録
            WashWaitInfo washWaitInfodata = GetFixedWashFrame(washWaitList.TimeTable, WashListType.WashReserv, ReservDiv.RESERV_SMB, vehicleWashReservInfoData);

            return washWaitInfodata.Result;
        }

        /// <summary>
        /// 外出時間に応じた洗車時間を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="back"></param>
        /// <param name="tt"></param>
        /// <returns></returns>
        private DateTime GetWashReservTime(string cdKaisya, string cdTenpo, DateTime back)
        {
            List<TimeTable> tt = CreateTimeSchedule(cdKaisya, cdTenpo, back.ToWashPlan());

            //設定値マスタから「外出時のN分前着工時間」を取得する
            SettingMasterModel setting = this.ServiceContext.SettingMaster.GetSettingMaster(cdKaisya, cdTenpo, L3Constant.L03, L3Constant.CD_SETTING.BEFORE_SAGYO_START_TIME_OUT);

            //取得設定値チェック
            int beforeTime;
            if (setting == null)
            {
                throw new InvalidOperationException("InvalidOperation Err (AC9L30914  SettingMaster)");
            }
            if (string.IsNullOrEmpty(setting.SettingValue) || string.IsNullOrWhiteSpace(setting.SettingValue) || !int.TryParse(setting.SettingValue, out beforeTime))
            {
                throw new InvalidOperationException("InvalidOperation Err (AC9L30914  SettingMaster setting.SettingValue)");
            }

            var washCompTime = back.AddMinutes(-1 * beforeTime);

            return washCompTime;
        }

        /// <summary>
        /// 洗車計画開始時刻取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="back"></param>
        /// <returns></returns>
        private DateTime GetWashWorkStartTime(string cdKaisya, string cdTenpo, DateTime back)
        {
            DateTime begin = DateTime.Now;
            if (DateTime.Now.Date < back.Date)
            {
                // 日付が違う場合は業務開始時刻まで遡る
                var model = ServiceContext.SettingMaster.GetSettingMaster(cdKaisya, cdTenpo, L3Constant.L03, L3Constant.CD_SETTING.WASH_START_TIME);
                begin = DateTime.ParseExact(back.Date.ToString("yyyyMMdd") + model.SettingValue, "yyyyMMddHHmm", null);
            }
            return begin;
        }

        /// <summary>
        /// 洗車開始時刻取得
        /// </summary>
        /// <param name="tt">タイムテーブル</param>
        /// <param name="compTime">洗車完了予定時刻</param>
        /// <returns></returns>
        private DateTime GetWashStartTime(List<TimeTable> tt, DateTime compTime)
        {
            DateTime start = compTime.AddMinutes(-tt[compTime.Hour].Param.SpecTime);
            if (start.Hour < compTime.Hour && compTime.Hour == 0)
            {
                start = start.AddMinutes(-start.Minute);    // 00分
            }
            else if (start.Hour < compTime.Hour)
            {
                start = compTime.AddMinutes(-tt[compTime.Hour - 1].Param.SpecTime);
            }
            return start;
        }

        /// <summary>
        /// 空き枠取得
        /// </summary>
        /// <param name="washWaitList"></param>
        /// <param name="begin"></param>
        /// <param name="start"></param>
        /// <param name="back"></param>
        /// <returns></returns>
        private TimeSchedule GetBlankFrame(WashWaitList washWaitList, DateTime begin, DateTime start, DateTime back)
        {
            // 詰め込み済み全洗車枠
            var schedules = washWaitList.TimeTable.SelectMany(a => a.Schedule);
            TimeSchedule t = schedules.Where(s => begin <= s.StartTime && s.EndTime < back)
                .FirstOrDefault(s => s.StartTime.TimeOfDay <= start.TimeOfDay && start.TimeOfDay < s.EndTime.TimeOfDay);
            // 該当枠が空いていない場合
            if (t == null || t.Data.Count > 0)
            {
                // 過去リスト
                var past = schedules.Where(r => begin <= r.StartTime && r.EndTime <= start);
                // 指定時間から過去方向に直近の空き枠を探索
                t = past.LastOrDefault(r => r.Data.Count == 0);
                if (DateTime.Now.Date < back.Date && (t == null || t.Data.Count > 0))
                {
                    // 翌日以降で空きがない場合は先頭枠を返す
                    t = past.FirstOrDefault();
                }
            }
            return t;
        }

        /// <summary>
        /// サービス洗車予約枠確認(外出用)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="div">動作区分</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="washCompTimeOrg">戻り指定時間</param>
        /// <returns></returns>
        public WashWaitInfo SetReservWashKeep(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId, DateTime washCompTimeOrg)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (String.IsNullOrEmpty(div))
                throw new ArgumentException("Argument Err (div)");

            // 洗車完了予定日時を文字列変換する
            string washCompTimeStr = washCompTimeOrg.ToWashPlan();

            // 取得済み洗車枠を取得
            TVWL315T_DTO dto = DbContext.VehicleWash.GetWashNo(cdKaisya, cdTenpo, cdVcl, cdYoyaku, rttId);
            if (dto == null)
                return ERROR;

            // 洗車管理有無区分を取得
            var washManage = ServiceContext.SettingMaster.GetSettingMaster(cdKaisya, cdTenpo, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting).SettingValue;

            // セルフ洗車の場合
            if (L0Constant.TVWL003MConst.L0.WashManageKbn.SELF.Equals(washManage))
            {
                if (!cdYoyaku.HasValue) { cdYoyaku = 0; }
                if (!rttId.HasValue) { rttId = 0; }

                //来店目的に「洗車」を含む場合
                var purposeList = ServiceContext.PurposeService.GetPurposeList((decimal)cdYoyaku, (decimal)rttId);
                if (purposeList.Exists(purpose => L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash.Equals(purpose.CdMokuteki)))
                {
                    return new WashWaitInfo()
                    {
                        Result = (int)ReservErr.SelfWashWontBeManaged,
                        WashDate = dto.DdWashPlan,
                        WashEndTime = dto.DtWorkComp,
                        WashNo = dto.NoWash,
                        WashStartTime = dto.DtWorkComp
                    };
                }
            }

            // 洗車リストを取得する
            List<WashInfoDTO> carWashList = DbContext.VehicleWash.SelectCarWashList(cdKaisya, cdTenpo, washCompTimeStr);

            // 戻り時間に応じた洗車完了時間を取得
            var washCompTime = GetWashReservTime(cdKaisya, cdTenpo, washCompTimeOrg);

            // 洗車計画作成時刻取得
            DateTime begin = GetWashWorkStartTime(cdKaisya, cdTenpo, washCompTimeOrg);

            WashWaitList washWaitList = CreateWashPlan(cdKaisya, cdTenpo, begin, WashListType.WashReservKeep, carWashList);

            // 予約登録情報を設定する
            var vehicleWashReservInfoData = new VehicleWashReservInfo()
            {
                CdKaisya = cdKaisya,
                CdTenpo = cdTenpo,
                CdVcl = cdVcl,
                YoyakuId = cdYoyaku,
                KbLink = L3Constant.DB.KB_LINK.OMOTENASHI,
                RttId = rttId,
                WashCompleteTime = washCompTime,
            };

            // 開始時刻取得
            DateTime start = GetWashStartTime(washWaitList.TimeTable, washCompTime);

            // 空き枠取得
            TimeSchedule frame = GetBlankFrame(washWaitList, begin, start, washCompTimeOrg);

            if (begin > washCompTime || frame == null || frame.Data.Count > 0)
            {
                // 対象時間が現在時間(翌日以降の場合は業務開始時刻)よりも前になる場合は取得不可能
                // 枠が空いていなかった場合は元々確保していた枠の情報を返す
                if (dto != null)
                {
                    var dtWorkStart = GetWashStartTime(washWaitList.TimeTable, dto.DtWorkComp);
                    return new WashWaitInfo()
                    {
                        Result = (int)ReservErr.FreeReservErr,
                        WashDate = dto.DdWashPlan,
                        WashEndTime = dto.DtWorkComp,
                        WashNo = dto.NoWash,
                        WashStartTime = dtWorkStart
                    };
                }
                else
                {
                    // 枠の確保が出来ていなかった場合
                    return ERROR;
                }
            }
            else if (frame.Data.Count == 0)
            {
                // 結果を登録し返却
                vehicleWashReservInfoData.WashCompleteTime = frame.EndTime;
                // 元の予約をキャンセルする
                if (dto != null)
                    SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, cdYoyaku, rttId);
                // 新たに枠を取得し返却
                return GetFixedWashFrame(washWaitList.TimeTable, WashListType.WashReservKeep, ReservDiv.RESERV_RAITEN, vehicleWashReservInfoData);
            }
            else if (DateTime.Now.Date < begin.Date)
            {
                // 翌日以降で空きがない場合は業務開始時刻に予約
                vehicleWashReservInfoData.WashCompleteTime = begin.AddMinutes(washWaitList.TimeTable[begin.Hour].Param.SpecTime);
                // 元の予約をキャンセルする
                if (dto != null)
                    SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, cdYoyaku, rttId);
                // 新たに枠を取得し返却
                return GetFixedWashFrame(washWaitList.TimeTable, WashListType.WashReservKeep, ReservDiv.RESERV_RAITEN, vehicleWashReservInfoData);
            }
            else
            {
                // 枠の確保が出来ていなかった場合
                return ERROR;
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
            var targetList = washWaitList.TimeTable.Where(t => (t.Param.TmWashHour > targetDate.Hour && !t.IsFull(0)) ||
                                                               (t.Param.TmWashHour == targetDate.Hour && !t.IsFull(targetDate.Minute)));
            if (targetList.Any())
            {
                // 空き枠取得
                var blankFrame = targetList.SelectMany(t => t.Schedule)
                    .OrderBy(s => s.StartTime)
                    .Where(s => s.StartTime > targetDate && s.Data.Count == 0);

                if (blankFrame.Any())
                {
                    var vehicleWashReservInfoData = new VehicleWashReservInfo()
                    {
                        CdKaisya = cdKaisya,
                        CdTenpo = cdTenpo,
                        CdVcl = cdVcl,
                        YoyakuId = cdYoyaku,
                        KbLink = L3Constant.DB.KB_LINK.OMOTENASHI,
                        RttId = null,
                        WashCompleteTime = blankFrame.First().EndTime
                    };

                    // 予約登録
                    WashWaitInfo washWaitInfodata = GetFixedWashFrame(washWaitList.TimeTable, WashListType.WashReservDetail, ReservDiv.RESERV_RECEPT, vehicleWashReservInfoData);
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

        /// <summary>
        /// 外出時洗車枠取り直し
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="RttId">来店通知ID</param>
        /// <param name="RtDate">外出戻り時間</param>
        /// <returns>洗車待ち時間クラス</returns>
        public WashWaitInfo SetReservWashRetake(CommonParameter cp, decimal RttId, DateTime? RtDate)
        {
            // 必須項目チェック
            if (cp == null)
                throw new ArgumentException("Argument Err (CommonParameter)");

            if (String.IsNullOrEmpty(cp.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cp.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 来店通知から更新条件を取得する
            VisitorInfoDTO visitorDTO = DbContext.VehicleWash.GetVisitorInfo(RttId);

            // 洗車の実績を取得する
            TVWL313T_DTO dto313t = DbContext.VehicleWash.GetVehicleWashActual(cp.cdKaisya, cp.cdTenpo, visitorDTO.cdVcl, RttId);

            var washRetake = new WashWaitInfo()
            {
                Result = (int)RetakeErr.OK
            };

            var workCompTime = DateTime.MaxValue; // 作業完了日時
            DateTime.TryParseExact(visitorDTO.ddSgyoed + visitorDTO.tmSgyoed, "yyyyMMddHHmm", new CultureInfo("ja-JP"), DateTimeStyles.None, out workCompTime);

            if (visitorDTO.kblink == L3Constant.DB.KB_LINK.OMOTENASHI &&                // 連携区分：おもてなし
                visitorDTO.kbUmatigaisyutu == L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT &&  // 待ち外出区分：外出
                (dto313t.CdWashStatus == null ||                                        // 洗車ステータス：Null
                 dto313t.CdWashStatus == L3Constant.DB.CD_WASHSTAT.WAIT) &&             // 洗車ステータス：待ち
                (RtDate != null &&                                                      // 外出戻り時間がNullでない
                 RtDate != workCompTime))                                               // 外出戻り時間が作業完了日時と同一でない
            {
                // サービス洗車予約枠確認(外出用)
                WashWaitInfo washWaitInfo = this.SetReservWashKeep(cp.cdKaisya, cp.cdTenpo, RESERV_CUSTOMER, visitorDTO.cdVcl, null, RttId, (DateTime)RtDate);

                // 返り値の設定
                washRetake.Result = (int)RetakeErr.OK;
                washRetake.WashDate = washWaitInfo.WashDate;
                washRetake.WashNo = washWaitInfo.WashNo;
                washRetake.WaitTime = washWaitInfo.WaitTime;
                washRetake.WashStartTime = washWaitInfo.WashStartTime;
                washRetake.WashEndTime = washWaitInfo.WashEndTime;

                // サービス洗車予約枠確認(外出用)の結果が0(成功)だった場合
                if (washWaitInfo.Result == (int)ReservErr.OK)
                {
                    // 洗車情報紐づけ
                    int ret = this.SetVehicleWashPlanLink(cp.cdKaisya, cp.cdTenpo, RttId, visitorDTO.cdVcl, true);
                    if (ret != (int)LinkErr.OK)
                    {
                        washRetake.Result = (int)RetakeErr.NotLinked;
                    }

                    // 来店通知テーブルの洗車情報を更新
                    this.ServiceContext.ReceptionService.UpdateCarWashReservInfo(RttId, 0, 0, washRetake.WashNo.ToString(), washRetake.WashEndTime.ToString("yyyyMMdd"), washRetake.WashEndTime.ToString("HHmm"), L3Constant.DB_L2.KB_WASHMOTO.CUSTOMER_INFO_BOARD);

                }
            }
            return washRetake;
        }

        /// <summary>
        /// 特急枠取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns>正常終了:0、異常時0以外</returns>
        public int SetExpressVehicleWash(string cdKaisya, string cdTenpo, decimal rttId, decimal cdVcl)
        {

            //StringBuilder start = crtStartLog(dateStr, mode, targetList);
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, rttId:{2}, cdVcl:{3}", cdKaisya, cdTenpo, rttId, cdVcl));

            string targetDate = DateTime.Now.ToWashPlan();
            DateTime targetDateTime = DateTime.Now;
            DateTime endTime = System.DateTime.MinValue;
            int result = (int)ReservErr.OK;

            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 洗車情報取得
            TVWL315T_DTO dto315 = this.DbContext.VehicleWash.GetVehicleWashPlanRtt(cdKaisya, cdTenpo, rttId);

            //　特急設定
            int cnt = this.DbContext.VehicleWash.UpdateReservExpress(cdKaisya, cdTenpo, dto315.DdWashPlan, dto315.NoWash);
            if (cnt == 0)
            {
                result = (int)ReservErr.ExpressReservErr;
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return result;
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
                cnt = DbContext.VehicleWash.UpdateReservCancelWorkActual(cdKaisya, cdTenpo, CLEAR, cdVcl, workActNo.Value, null, null);
                if (cnt == 0)
                    Log.Info(string.Format("UpdateReservCancelWorkActual param=(cdKaisya:{0} cdTenpo:{1} div:{2} div:{3} cdVcl:{4} workActNo:{5})", cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl, workActNo));

                // 車両ステータステーブルの洗車No、計画日をNULL更新する
                cnt = DbContext.VehicleWash.UpdateReservCancelVehicleStatus(cdKaisya, cdTenpo, CLEAR, cdVcl, null, null, null);
                if (cnt == 0)
                    Log.Info(string.Format("UpdateReservCancelVehicleStatus param=(cdKaisya:{0} cdTenpo:{1} div:{2} div:{3} cdVcl:{4})", cdKaisya, cdTenpo, CANCEL_RAITEN, cdVcl));
            }

            int ret = SetReservWashCancelCommon(cdKaisya, cdTenpo, CANCEL_PLAN, cdVcl, washPlan, washNo, null, null);

            return ((ret > 0) ? (int)ReservErr.OK : (int)ReservErr.FreeReservErr);
        }


        /// <summary>
        /// SMB洗車予約キャンセル
        /// </summary>
        public int SetReservWashCancelSMB(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdYoyaku)
        {
            int cnt = 0;

            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 車両作業実績テーブルの洗車No、計画日をNULL更新する
            cnt = DbContext.VehicleWash.UpdateReservCancelWorkActual(cdKaisya, cdTenpo, cdVcl, cdYoyaku);
            if (cnt == 0)
                Log.Info(string.Format("UpdateReservCancelWorkActual param=(cdKaisya:{0} cdTenpo:{1} cdVcl:{2} cdYoyaku:{3})", cdKaisya, cdTenpo, cdVcl, cdYoyaku));

            // 車両ステータステーブルの洗車No、計画日をNULL更新する
            cnt = DbContext.VehicleWash.UpdateReservCancelVehicleStatus(cdKaisya, cdTenpo, CLEAR, cdVcl, null, null, null);
            if (cnt == 0)
                Log.Info(string.Format("UpdateReservCancelVehicleStatus param=(cdKaisya:{0} cdTenpo:{1} div:{2} cdVcl:{3})", cdKaisya, cdTenpo, CLEAR, cdVcl));

            // 洗車予約をキャンセルする
            int ret = SetReservWashCancel(cdKaisya, cdTenpo, CANCEL_RECEPT, cdVcl, cdYoyaku, null);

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

            return cnt;
        }

        /// <summary>
        /// 整備洗車枠を無効化する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washplan"></param>
        /// <param name="washNo"></param>
        /// <param name="disable">true:無効化, false:有効化</param>
        /// <returns></returns>
        public int SetReservWashDisable(string cdKaisya, string cdTenpo, string washplan, int washNo, bool disable)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");
            if (String.IsNullOrEmpty(washplan))
                throw new ArgumentException("Argument Err (washplan)");

            var dbService = new TVWL315TService(ServiceContext);
            TVWL315TModel model = dbService.Select(cdKaisya, cdTenpo, washplan, washNo);

            // エラーチェック
            if (model.NoWash == 0)
            {
                throw new ArgumentException("指定された洗車予約が存在しません");
            }

            if (model.KbLink != L3Constant.DB.KB_LINK.SMB)
            {
                throw new ArgumentException("指定された洗車予約はSMB予約のものではありません");
            }

            if (disable)
            {
                if (model.DtDisabled != null)
                {
                    throw new ArgumentException("指定された洗車予約は削除済みです");
                }
                model.DtDisabled = DateTime.Now;
            }
            else
            {
                if (model.DtDisabled == null)
                {
                    throw new ArgumentException("指定された洗車予約は未削除です");
                }
                model.DtDisabled = null;
                model.FlRestore = L3Constant.DB.FL_RESTORE.RESTORE;
            }
            var ret = dbService.Update(model);
            return ret;
        }
        #endregion

        #region 洗車有無切替
        /// <summary>
        /// 洗車有無の切替を行う
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washplan"></param>
        /// <param name="washNo"></param>
        /// <param name="disable">true:無効化, false:有効化</param>
        /// <returns>更新件数</returns>
        /// <remarks>SetReservWashDisableの改造版。洗車有無を切り替えない場合にエラーとしない点と発生例外を分けている点が異なる。</remarks>
        public int SwitchReservWash(string cdKaisya, string cdTenpo, string washplan, int washNo, bool disable)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");
            if (String.IsNullOrEmpty(washplan))
                throw new ArgumentException("Argument Err (washplan)");

            var dbService = new TVWL315TService(ServiceContext);
            TVWL315TModel model = dbService.Select(cdKaisya, cdTenpo, washplan, washNo);

            // エラーチェック
            if (model.NoWash == 0)
            {
                throw new InvalidOperationException("指定された洗車予約が存在しません");
            }

            if (model.KbLink != L3Constant.DB.KB_LINK.SMB)
            {
                throw new InvalidOperationException("指定された洗車予約はSMB予約のものではありません");
            }

            if (disable)
            {
                if (model.DtDisabled != null)
                {
                    Log.Trace("指定された洗車予約は削除済みです");
                    return 0; //更新件数0件
                }
                model.DtDisabled = DateTime.Now;
            }
            else
            {
                if (model.DtDisabled == null)
                {
                    Log.Trace("指定された洗車予約は未削除です");
                    return 0; //更新件数0件
                }
                model.DtDisabled = null;
                model.FlRestore = L3Constant.DB.FL_RESTORE.RESTORE;
            }
            var ret = dbService.Update(model);
            return ret;
        }
        #endregion

        #region 洗車情報紐づけ
        /// <summary>
        /// 洗車計画と実績テーブルを紐づける
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="cdVcl"></param>
        /// <returns></returns>
        public int SetVehicleWashPlanLink(string cdKaisya, string cdTenpo, decimal rttId, decimal cdVcl, bool link)
        {
            int ret = (int)LinkErr.OK;

            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 来店情報を取得する
            TVWL240V_DTO dto240v = DbContext.VehicleWash.GetRttInfo(cdKaisya, cdTenpo, rttId);

            // 受付前は、紐づけ処理をしない
            if (dto240v.CD_UKEST != L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE &&
                dto240v.CD_UKEST != L3Constant.DB_L2.CD_UKEST.CD_TAITEN)
            {
                Log.Info(string.Format("VehicleWashLink AcceptComp before rtt:{0}, link:{1}", rttId, link.ToString()));
                return (int)LinkErr.OK;
            }

            // 洗車の実績を取得する
            TVWL313T_DTO dto313t = DbContext.VehicleWash.GetVehicleWashActual(cdKaisya, cdTenpo, cdVcl, rttId);

            // 洗車作業が開始していたらＮＧを返す
            if (dto313t.CdWashStatus != L3Constant.DB.CD_WASHSTAT.WAIT &&
                dto313t.CdWashStatus != null)
            {
                Log.Info(string.Format("We have already started car wash rtt:{0}, link:{1}, cdWashStatus:{2}", rttId, link.ToString(), dto313t.CdWashStatus));
                return (int)LinkErr.WorkStart;
            }

            // 洗車計画を紐づける
            int res = SetVehicleWashPlanLinkDB(cdKaisya, cdTenpo, rttId, cdVcl, link);
            if (res != 0)
            {
                return (int)LinkErr.Err;
            }

            return ret;

        }

        /// <summary>
        /// 洗車計画と実績テーブルを紐づける
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="cdVcl"></param>
        /// <returns></returns>
        private int SetVehicleWashPlanLinkDB(string cdKaisya, string cdTenpo, decimal rttId, decimal cdVcl, bool link)
        {
            int ret = 0;

            // 来店通知に紐づく車両実績を取得する
            int actNo = DbContext.VehicleWash.GetVehicleMaxActual(cdKaisya, cdVcl, rttId);

            // 来店通知に紐づく洗車計画を取得する
            TVWL315T_DTO dto315t = DbContext.VehicleWash.GetVehicleWashPlanRtt(cdKaisya, cdTenpo, rttId);

            int cnt = 0;

            // 洗車計画を紐づけるか
            if (link)
            {
                // 車両ステータスに洗車計画を紐づける
                cnt = DbContext.VehicleWash.SetVehicleStatusLinkWashPlan(cdKaisya, cdVcl, dto315t.DdWashPlan, dto315t.NoWash, true);
                if (cnt == 0)
                {
                    throw new ApplicationException(
                        string.Format("Update Err SetVehicleStatusLinkWashPlan(TVWL306T) Link:true (cdKaisya:{0}, cdVcl:{1}, ddWashPlan:{2}, NoWash:{3})"
                                                                                        , cdKaisya, cdVcl, dto315t.DdWashPlan, dto315t.NoWash));
                }

                // 車両実績に洗車計画を紐づける
                cnt = DbContext.VehicleWash.SetVehicleActualLinkWashPlan(cdKaisya, cdVcl, actNo, dto315t.DdWashPlan, dto315t.NoWash, true);
                if (cnt == 0)
                {
                    throw new ApplicationException(
                        string.Format("Update Err SetVehicleActualLinkWashPlan(TVWL306T) Link:true (cdKaisya:{0}, cdVcl:{1}, actNo:{2}, ddWashPlan:{3}, NoWash:{4})"
                                                                                        , cdKaisya, cdVcl, actNo, dto315t.DdWashPlan, dto315t.NoWash));
                }
            }
            else
            {
                // 車両ステータスに紐づ解除する
                cnt = DbContext.VehicleWash.SetVehicleStatusLinkWashPlan(cdKaisya, cdVcl, null, null, false);
                if (cnt == 0)
                {
                    throw new ApplicationException(
                        string.Format("Update Err SetVehicleStatusLinkWashPlan(TVWL306T) Link:false (cdKaisya:{0}, cdVcl:{1}, ddWashPlan:{2}, NoWash:{3})"
                                                                                        , cdKaisya, cdVcl, dto315t.DdWashPlan, dto315t.NoWash));
                }

                // 車両実績に洗車計画を解除する
                cnt = DbContext.VehicleWash.SetVehicleActualLinkWashPlan(cdKaisya, cdVcl, actNo, null, null, false);
                if (cnt == 0)
                {
                    throw new ApplicationException(
                        string.Format("Update Err SetVehicleActualLinkWashPlan(TVWL306T) Link:false (cdKaisya:{0}, cdVcl:{1}, actNo:{2}, ddWashPlan:{3}, NoWash:{4})"
                                                                                        , cdKaisya, cdVcl, actNo, dto315t.DdWashPlan, dto315t.NoWash));
                }
            }

            return ret;
        }

        /// <summary>
        /// 洗車作業実績の初期化
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public int ClearWorkActualWash(string cdKaisya, string cdTenpo, string ddwashPlan, int noWash)
        {
            // 洗車実績を初期化する
            int cnt = DbContext.VehicleWash.UpdateWorkActualWashClear(cdKaisya, cdTenpo, ddwashPlan, noWash);

            // 作業実績初期化log出力
            Log.Info(String.Format("SMB SubArea → workArea"));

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
            // おもてなし-1219 調査
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("おもてなし-1219 GetVehicleWashNumber Begin. kaisyaCd:{0}, tenpoCd:{1}", cdKaisya, cdTenpo));

            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            var ret = new VehicleWashNumberModel();

            WASH_ANDON_DTO andon = this.DbContext.VehicleWash.GetWashAndon(cdKaisya, cdTenpo, DateTime.Now.ToString("yyyyMMdd"));
            // 待ち枠
            ret.wait.FreeNumber = andon.WAIT_OMOTENASHI;
            ret.wait.MaintNumber = andon.WAIT_SMB;
            ret.wait.OtherNumber = andon.WAIT_MULTI;
            ret.wait.TotalNumber = ret.wait.FreeNumber + ret.wait.MaintNumber + ret.wait.OtherNumber;

            // 完了枠
            ret.comp.FreeNumber = andon.COMP_OMOTENASHI;
            ret.comp.MaintNumber = andon.COMP_SMB;
            ret.comp.OtherNumber = andon.COMP_MULTI;
            ret.comp.TotalNumber = ret.comp.FreeNumber + ret.comp.MaintNumber + ret.comp.OtherNumber;

            // おもてなし-1219 調査
            Log.Trace(string.Format("おもてなし-1219 GetVehicleWashNumber End. elapsed:{0}, kaisyaCd:{1}, tenpoCd:{2}", watch.Elapsed.ToString("s'.'ffff"), cdKaisya, cdTenpo));
            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <param name="kbTanmatsh"></param>
        /// <param name="kbKanryo"></param>
        /// <returns></returns>
        public List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh = "0", string kbKanryo = "0")
        //public List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain, string kbKanryo, string kbTanmatsh)
        {
            // おもてなし-1219 調査
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("おもてなし-1219 GetVehicleWashList Begin. kaisyaCd:{0}, tenpoCd:{1}, cdSyain:{2}, kbTanmatsh:{3}, kbKanryo:{4}"
                , cdKaisya
                , cdTenpo
                , cdSyain
                , kbTanmatsh
                , kbKanryo
                ));

            List<WashWaitVehicleInfo> retList = null;

            switch (kbKanryo)
            {   
                // 洗車リスト
                case WASH_PROCLIST:
                    retList = GetVehicleWashListProc(cdKaisya, cdTenpo, cdSyain, kbTanmatsh, kbKanryo);
                    // おもてなし-1219 調査
                    Log.Trace(string.Format("おもてなし-1219 GetVehicleWashList_GetVehicleWashListProc End. elapsed:{0}, kaisyaCd:{1}, tenpoCd:{2}, cdSyain:{3}, kbTanmatsh:{4}, kbKanryo:{5}"
                        , watch.Elapsed.ToString("s'.'ffff")
                        , cdKaisya
                        , cdTenpo
                        , cdSyain
                        , kbTanmatsh
                        , kbKanryo                        
                        ));
                    break;

                case WASH_COMPLIST:
                    retList = GetVehicleWashListComp(cdKaisya, cdTenpo, cdSyain, kbTanmatsh, kbKanryo);
                    break;

                default:
                    break;
            }

            return retList;
        }

        /// <summary>
        /// 洗車待ちリスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="kbTanmatsh"></param>
        /// <param name="kbKanryo"></param>
        //public List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh = "0")
        public List<WashWaitVehicleInfo> GetVehicleWashListProc(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh, string kbKanryo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("おもてなし-1219 GetVehicleWashList_GetVehicleWashListProc (DB) Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, kbTanmatsh:{3}", cdKaisya, cdTenpo, cdSyain, kbTanmatsh));

            string targetDate = DateTime.Now.ToWashPlan();
            List<WashInfoDTO> list = DbContext.VehicleWash.GetWashInfoListAW(cdKaisya, cdTenpo, targetDate, cdSyain, kbTanmatsh, kbKanryo);

            // おもてなし-1219 調査
            Log.Trace(string.Format("おもてなし-1219 GetVehicleWashList_GetVehicleWashListProc (DB) End. elapsed:{0}, kaisyaCd:{1}, tenpoCd:{2}", watch.Elapsed.ToString("s'.'ffff"), cdKaisya, cdTenpo));
            var watch1 = Stopwatch.StartNew();
            Log.Trace(string.Format("おもてなし-1219 GetVehicleWashList_GetVehicleWashListProc (CreateWashPlan) Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, kbTanmatsh:{3}", cdKaisya, cdTenpo, cdSyain, kbTanmatsh));

            // 洗車計画を作成する
            WashWaitList data = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now, WashListType.WashManageList, list);

            // 洗車計画から表示順に予約を取得する
            var temp = new List<WashInfoDTO>();
            foreach (var t in data.TimeTable.AsParallel().AsOrdered())
            {
                foreach (var s in t.Schedule.AsParallel().AsOrdered())
                {
                    if (s.Data.Count > 0)
                        temp.AddRange(s.Data);
                }
            }
            temp = temp.Select(r =>
            {
                var dto = new WashInfoDTO();
                dto.DdWashplan = r.DdWashplan;
                dto.NoWash = r.NoWash;
                dto.CdVcl = r.CdVcl;
                dto.CdRtt = r.CdRtt;
                dto.CdYoyaku = r.CdYoyaku;
                dto.CstmrInfo = r.CstmrInfo;
                dto.KbLink = r.KbLink;
                dto.KbReserv = r.KbReserv;
                dto.KbScSupport = r.KbScSupport;
                dto.setExpressTime = r.setExpressTime;
                dto.washEndTime = r.washEndTime;
                dto.wipeStartTime = r.wipeStartTime;
                dto.wipeEndTime = r.wipeEndTime;
                dto.DT_WASH_START = r.DT_WASH_START;
                dto.DtWorkStart = r.DtWorkStart.AddMilliseconds(-r.DtWorkStart.Millisecond);
                dto.DtWorkComp = r.DtWorkComp.AddMilliseconds(-r.DtWorkComp.Millisecond);
                dto.DdUmodori = r.DdUmodori;
                dto.TmUmodori = r.TmUmodori;
                dto.DtWorkStartDisp = r.DtWorkStartDisp;
                dto.DtWorkCompDisp = r.DtWorkCompDisp;
                return dto;
            }).ToList();

            // 作業中
            var working = temp.Where(r => r.CstmrInfo.CdWashStat == L3Constant.DB.CD_WASHSTAT.WORKING).OrderBy(r => r.DT_WASH_START).ToList();

            // 待ち
            var wait = temp.Where(r => r.CstmrInfo.CdWashStat == L3Constant.DB.CD_WASHSTAT.WAIT);

            // 表示順に結果リストに追加
            var result = new List<WashInfoDTO>(list.Count);
            result.AddRange(working);
            result.AddRange(wait.Where(r => r.setExpressTime != null).OrderBy(r => r.setExpressTime));
            result.AddRange(wait.Where(r => r.setExpressTime == null).OrderBy(r => r.DtWorkStartDisp));

            // 未来店レコードの来店通知IDを設定
            result = result.Select(r =>
            {
                if (!r.CdRtt.HasValue)
                {
                    var plan = new ConvertWashPlan();
                    plan.no = r.NoWash;
                    plan.plan = r.DdWashplan;
                    r.CdRtt = ecodeWashPlan(plan);
                }
                return r;
            }).ToList();

            List<WashWaitVehicleInfo> retList = null;
            retList = result.AsParallel().AsOrdered().Select(row => new WashWaitVehicleInfo(row)).ToList();

            // おもてなし-1219 調査
            Log.Trace(string.Format("おもてなし-1219 GetVehicleWashList_GetVehicleWashListProc (CreateWashPlan) End. elapsed:{0}, kaisyaCd:{1}, tenpoCd:{2}"
                , watch1.Elapsed.ToString("s'.'ffff")
                , cdKaisya
                , cdTenpo));

            //Log.Trace(string.Format("GetVehicleWashListProc End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return retList;
        }


        /// <summary>
        /// 洗車拭上完了リスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <param name="kbTanmatsh"></param>
        /// <returns></returns>
        public List<WashWaitVehicleInfo> GetVehicleWashListComp(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh, string kbKanryo)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("GetVehicleWashListComp Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, kbTanmatsh:{3}", cdKaisya, cdTenpo, cdSyain, kbTanmatsh));

            //洗車拭上完了リスト取得
            string targetDate = DateTime.Now.ToWashPlan();
            List<WashInfoDTO> list = DbContext.VehicleWash.GetWashInfoListAW(cdKaisya, cdTenpo, targetDate, cdSyain, kbTanmatsh, kbKanryo);
            list = list.Select(r =>
            {
                var dto = new WashInfoDTO();
                dto.DdWashplan = r.DdWashplan;
                dto.NoWash = r.NoWash;
                dto.CdVcl = r.CdVcl;
                dto.CdRtt = r.CdRtt;
                dto.CdYoyaku = r.CdYoyaku;
                dto.CstmrInfo = r.CstmrInfo;
                dto.KbLink = r.KbLink;
                dto.KbReserv = r.KbReserv;
                dto.KbScSupport = r.KbScSupport;
                dto.setExpressTime = r.setExpressTime;
                dto.washEndTime = r.washEndTime;
                dto.wipeStartTime = r.wipeStartTime;
                dto.wipeEndTime = r.wipeEndTime;
                dto.DT_WASH_START = r.DT_WASH_START;
                dto.DtWorkStart = r.DtWorkStart.AddMilliseconds(-r.DtWorkStart.Millisecond);
                dto.DtWorkComp = r.DtWorkComp.AddMilliseconds(-r.DtWorkComp.Millisecond);
                dto.DdUmodori = r.DdUmodori;
                dto.TmUmodori = r.TmUmodori;
                dto.DtWorkStartDisp = r.DtWorkStartDisp;
                dto.DtWorkCompDisp = r.DtWorkCompDisp;
                return dto;
            }).ToList();


            list = list.OrderByDescending(r => r.wipeEndTime).ToList();

            List<WashWaitVehicleInfo> retList = null;
            retList = list.AsParallel().AsOrdered().Select(row => new WashWaitVehicleInfo(row)).ToList();
            Log.Trace(string.Format("GetVehicleWashListComp End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return retList;
        }



        /// <summary>
        /// 拭上待ちリスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <param name="kbTanmatsh"></param>
        /// <param name="kbKanryo"></param>
        /// <returns></returns>
        public List<WashWaitVehicleInfo> GetVehicleWipeList(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh = "0", string kbKanryo = "0")
        {
            List<WashWaitVehicleInfo> ret = new List<WashWaitVehicleInfo>();

            switch (kbKanryo)
            { 
                case WASH_PROCLIST:
                    // 0:拭上リスト
                    ret = GetVehicleWipeListProc(cdKaisya, cdTenpo, cdSyain, kbTanmatsh, kbKanryo);
                    break;

                case WASH_COMPLIST:
                    ret = GetVehicleWipeListComp(cdKaisya, cdTenpo, cdSyain, kbTanmatsh, kbKanryo);
                    break;

                default:
                    break;
            }



            return ret;
        }

        /// <summary>
        /// 拭上待ちリスト取得(拭上リスト)
        /// </summary>
        public List<WashWaitVehicleInfo> GetVehicleWipeListProc(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh, string kbKanryo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, kbTanmatsh:{3}", cdKaisya, cdTenpo, cdSyain, kbTanmatsh));

            string targetDate = DateTime.Now.ToWashPlan();
            List<WashInfoDTO> list = DbContext.VehicleWash.GetWipeInfoList(cdKaisya, cdTenpo, targetDate, cdSyain, kbTanmatsh, kbKanryo);

            // タイムスケジュールを作成
            List<TimeTable> timeTable = CreateTimeSchedule(cdKaisya, cdTenpo, targetDate);

            // 洗車計画を時間順に走査して予約を取得する
            var result = list.AsParallel().AsOrdered().Select(r =>
            {
                // 未来店レコードの来店通知IDを設定
                if (!r.CdRtt.HasValue)
                {
                    var plan = new ConvertWashPlan(r.DdWashplan, r.NoWash);
                    r.CdRtt = ecodeWashPlan(plan);
                }

                if (r.KbLink == L3Constant.DB.KB_LINK.SMB ||
                    r.KbReserv == L3Constant.DB.KB_RESERV.RESERV)
                {
                    r.DtWorkStartDisp = GetWashStartTime(timeTable, r.DtWorkComp);
                    r.DtWorkCompDisp = r.DtWorkComp;
                }
                else
                {
                    r.DtWorkStartDisp = r.DT_WASH_START.Value;
                    r.DtWorkCompDisp = GetWorkEndTime(timeTable, r.DT_WASH_START.Value);
                }

                r.DtWorkStart = GetWashStartTime(timeTable, r.DtWorkComp);

                return r;
            });

            // 出力
            List<WashWaitVehicleInfo> retList =
                result.AsParallel().AsOrdered().Select(row =>
                {
                    var info = new WashWaitVehicleInfo(row);
                    return info;
                }).ToList();

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return retList;

        }


        /// <summary>
        /// 洗車拭上完了リスト取得(完了リスト)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <param name="kbTanmatsh"></param>
        /// <param name="kbKanryo"></param>
        /// <returns></returns>
        public List<WashWaitVehicleInfo> GetVehicleWipeListComp(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh, string kbKanryo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, cdSyain:{2}, kbTanmatsh:{3}", cdKaisya, cdTenpo, cdSyain, kbTanmatsh));

            string targetDate = DateTime.Now.ToWashPlan();
            List<WashInfoDTO> list = DbContext.VehicleWash.GetWipeInfoList(cdKaisya, cdTenpo, targetDate, cdSyain, kbTanmatsh, kbKanryo);

            // タイムスケジュールを作成
            //List<TimeTable> timeTable = CreateTimeSchedule(cdKaisya, cdTenpo, targetDate);

            // 洗車計画を時間順に走査して予約を取得する
            var result = list.AsParallel().AsOrdered().Select(r =>
            {
                // 未来店レコードの来店通知IDを設定
                if (!r.CdRtt.HasValue)
                {
                    var plan = new ConvertWashPlan(r.DdWashplan, r.NoWash);
                    r.CdRtt = ecodeWashPlan(plan);
                }
                r.DtWorkStartDisp = r.DT_WASH_START.Value;
                r.DtWorkCompDisp = r.DtWorkComp;

                //if (r.KbLink == L3Constant.DB.KB_LINK.SMB ||
                //    r.KbReserv == L3Constant.DB.KB_RESERV.RESERV)
                //{
                //    r.DtWorkStartDisp = GetWashStartTime(timeTable, r.DtWorkComp);
                //    r.DtWorkCompDisp = r.DtWorkComp;
                //}
                //else
                //{
                //    r.DtWorkStartDisp = r.DT_WASH_START.Value;
                //    r.DtWorkCompDisp = GetWorkEndTime(timeTable, r.DT_WASH_START.Value);
                //}

                //r.DtWorkStart = GetWashStartTime(timeTable, r.DtWorkComp);

                return r;
            });

            // 出力
            List<WashWaitVehicleInfo> retList =
                result.AsParallel().AsOrdered().Select(row =>
                {
                    var info = new WashWaitVehicleInfo(row);
                    return info;
                }).ToList();

            retList = retList.OrderByDescending(r => r.workActEndTime).ToList();

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return retList;

        }



        /// <summary>
        /// 洗車一覧リスト取得
        /// </summary>
        public List<WashVehicleInfo> GetVehicleWashAllList(string cdKaisya, string cdTenpo, string user = null, string addNumber = null)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, user:{2}, addNumber:{3}", cdKaisya, cdTenpo, user, addNumber));

            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            string targetDate = DateTime.Now.ToWashPlan();
            List<WashInfoDTO> list = DbContext.VehicleWash.GetWashInfoList(cdKaisya, cdTenpo, targetDate);

            // 洗車計画を作成する
            List<WashInfoDTO> data = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now, WashListType.WashAllList, list).Data;

            // ソート条件毎に並び替え
            var sortlist1 = list.Where(slist => slist.odrStatus == "1").OrderBy(slist => slist.DT_WASH_START);
            var sortlist2 = list.Where(slist => slist.odrStatus == "2").OrderBy(slist => slist.DT_WASH_START);
            var sortlist3 = list.Where(slist => slist.odrStatus == "3").OrderBy(slist => slist.setExpressTime);
            var sortlist4 = list.Where(slist => slist.odrStatus == "4").OrderBy(slist => slist.DtWorkStart);
            var sortlist5 = list.Where(slist => slist.odrStatus == "5").OrderBy(slist => slist.wipeEndTime);
            var sortlist6 = list.Where(slist => slist.odrStatus == "6").OrderBy(slist => slist.DtDisabled);
            var sortlist = sortlist1.Concat(sortlist2).Concat(sortlist3).Concat(sortlist4).Concat(sortlist5).Concat(sortlist6);

            int waitCnt = 1;

            List<WashVehicleInfo> washlist = new List<WashVehicleInfo>();
            foreach (var item in sortlist.Select((r, index) => new { Data = r, Index = index }))
            {
                WashInfoDTO dto = item.Data;
                WashVehicleInfo work = new WashVehicleInfo();
                work.riksim = dto.CstmrInfo.kjRikusim;                            // 陸支コード
                work.gyotai = dto.CstmrInfo.cdNogyotai;                           // 業態コード
                work.kbsyasyu = dto.CstmrInfo.kbNosyasyu;                         // 車種区分
                work.addNumber = dto.CstmrInfo.NoNoseiri;                         // 登録番号
                work.cdVcl = dto.CdVcl;
                work.color = dto.CstmrInfo.MjColor;
                work.mjSensya = dto.CstmrInfo.mjSensya;                           // 洗車名称
                work.mjMatigaisyutsu = dto.CstmrInfo.mjMatigaisyutsu;             // 待ち外出名称

                if (dto.KbLink == L3Constant.DB.KB_LINK.SMB)
                {
                    // SMBの洗車予約は引渡時間(SMB出庫日時)
                    work.Hikiwatasi = dto.CstmrInfo.tmHikiYotei;
                }
                // おもてなし-1278 mod start
                //else if (dto.CstmrInfo.kbMatigaisyutsu == L3Constant.DB_L2.KB_UMATIGAISYUTU.WAIT)
                else if (dto.CstmrInfo.kbMatigaisyutsu == L3Constant.DB_L2.KB_UMATIGAISYUTU.WAIT && dto.CstmrInfo.fgKyukeigaisyutsu != L3Constant.DB_L2.FG_KYUKEIGAISYUTU.ON)
                // おもてなし-1278 mod end
                {
                    // 洗車枠の作業完了時間
                    work.Hikiwatasi = dto.DtWorkComp.ToString("HHmm");
                }
                // おもてなし-1278 mod start
                //else if (dto.CstmrInfo.kbMatigaisyutsu == L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT)
                else if (dto.CstmrInfo.kbMatigaisyutsu == L3Constant.DB_L2.KB_UMATIGAISYUTU.OUT && dto.CstmrInfo.fgKyukeigaisyutsu != L3Constant.DB_L2.FG_KYUKEIGAISYUTU.ON)
                // おもてなし-1278 mod end
                {
                    // 外出時の戻り時間
                    work.Hikiwatasi = string.IsNullOrEmpty(dto.CstmrInfo.tmUModori) ? "----" : dto.CstmrInfo.tmUModori;
                }
                // おもてなし-1278 add start
                else if (dto.CstmrInfo.kbMatigaisyutsu == L3Constant.DB_L2.KB_UMATIGAISYUTU.WAIT && dto.CstmrInfo.fgKyukeigaisyutsu == L3Constant.DB_L2.FG_KYUKEIGAISYUTU.ON)
                {
                    // 外出時の戻り時間
                    work.Hikiwatasi = string.IsNullOrEmpty(dto.CstmrInfo.tmUModori) ? "----" : dto.CstmrInfo.tmUModori;
                }
                // おもてなし-1278 add end
                work.custmrMei = dto.CstmrInfo.KnOkyakume;
                work.custmrSei = dto.CstmrInfo.KnOkyakuse;
                work.interiorOnly = dto.CstmrInfo.FgSeiso;
                work.mainteFlg = dto.CstmrInfo.FgService;                         // 整備フラグ（元々はfgServiceと同じ値をセット）
                work.model = dto.CstmrInfo.MjSyasyu;
                work.rttId = dto.CdRtt.HasValue ? dto.CdRtt.Value : ecodeWashPlan(new ConvertWashPlan() { no = dto.NoWash, plan = dto.DdWashplan });
                work.ryui = dto.CstmrInfo.FgRyuui;
                work.userMei = dto.CstmrInfo.KnSiyomei;
                work.userSei = dto.CstmrInfo.KnSiyosei;
                work.user = dto.CstmrInfo.knSiyosya;                              // 使用者
                work.workEndTime = dto.DtWorkCompDisp;                            // 作業終了予定時間
                work.workStartTime = dto.DtWorkStartDisp;                         // 作業開始予定時間
                work.workActStartTime = dto.CstmrInfo.workActStartTime;           // 作業開始時間
                work.workActEndTime = dto.CstmrInfo.workActEndTime;               // 作業終了時間
                work.fgService = dto.CstmrInfo.FgService;                         // サービス判断フラグ
                work.Sntagyme = dto.CstmrInfo.MjSntagyme;                         // その他ご用命
                work.CdStatus = dto.CstmrInfo.CdStatus;                           // 作業ステータスコード
                // おもてなし-1300 mod start
                //work.mjStatus = dto.DtDisabled.HasValue ? "洗車キャンセル"
                //              : dto.CstmrInfo.CdStatus == L3Constant.API_CONST.CD_WASHLIST.WAIT_WASH ? dto.CstmrInfo.MjStatus + Strings.StrConv(waitCnt++.ToString(), VbStrConv.Wide)
                //              : dto.CstmrInfo.MjStatus;
                work.mjStatus = dto.DtDisabled.HasValue ? "洗車なし"
                              : dto.CstmrInfo.CdStatus == L3Constant.API_CONST.CD_WASHLIST.WAIT_WASH ? dto.CstmrInfo.MjStatus + Strings.StrConv(waitCnt++.ToString(), VbStrConv.Wide)
                              : dto.CstmrInfo.MjStatus;
                // おもてなし-1300 mod end
                work.IsChangeExpress = dto.CstmrInfo.CdStatus == L3Constant.API_CONST.CD_WASHLIST.WAIT_WASH && dto.CstmrInfo.FgService != "1" ? "1" : "0";
                work.FgExpress = dto.CstmrInfo.FgExpress;
                work.rowNum = item.Index + 1;
                work.kentiTime = dto.CstmrInfo.kentiTime;
                work.uketsukeTime = dto.CstmrInfo.uketsukeTime;
                work.noWash = dto.NoWash.ToString();
                work.washPlanDate = dto.DdWashplan;
                work.mjMokuteki = dto.CstmrInfo.mjMokuteki;
                work.noWorkAct = dto.CstmrInfo.noWorkact;
                work.maintStartTime = dto.CstmrInfo.maintStartTime;
                work.maintEndTime = dto.CstmrInfo.maintEndTime;
                work.washStartTime = dto.CstmrInfo.washStartTime;
                work.washEndTime = dto.washEndTime;
                work.wipeStartTime = dto.wipeStartTime;
                work.wipeEndTime = dto.wipeEndTime;
                work.disabledTime = dto.DtDisabled;
                // おもてなし-1300 del start
                //work.IsCancelable = dto.KbLink == L3Constant.DB.KB_LINK.SMB && dto.DtDisabled == null;  // 洗車なし指定可能なものを指定
                // おもてなし-1300 del end
                work.IsCanceled = dto.DtDisabled.HasValue;  // 洗車なし解除可能なものを指定
                // おもてなし-1300 del start
                //work.IsRestore = dto.FlRestore == L3Constant.DB.FL_RESTORE.RESTORE;
                // おもてなし-1300 del end
                washlist.Add(work);
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            if (!string.IsNullOrEmpty(user))
            {
                // 引数の名前が設定されている場合、その名前を含むレコードのみを返却
                //文字列に漢字を含むか判定
                bool isKanji = false;
                isKanji = IsKanji(user);
                user = !isKanji ? ConvertKana(user) : user;
                if (isKanji)
                {
                    //漢字の場合、使用者名漢字から検索
                    return washlist.Where(s => s.user.Contains(user)).ToList();
                }
                else
                {
                    //かな・カナ・ｶﾅの場合、使用者名性・名から検索
                    return washlist.Where(s => s.userMei.Contains(user) || s.userSei.Contains(user)).ToList();
                }

            }
            else if (!string.IsNullOrEmpty(addNumber))
            {
                // 引数の車番が設定されている場合、その車番を含むレコードのみを返却
                return washlist.Where(s => s.addNumber.Contains(addNumber)).ToList();
            }
            else
            {
                // 引数の名前と車番が設定されていない場合、全てのレコードを返却
                return washlist;
            }
        }
        #endregion

        
        #region セルフ洗車/サービス洗車一覧取得

        /// <summary>
        /// セルフ洗車/サービス洗車一覧取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washTime"></param>
        /// <returns></returns>
        public WashWaitList GetSelfAndServiceVechileWashInfoList(string cdKaisya, string cdTenpo, int washTime)
        {
            // セルフ洗車/サービス洗車一覧取得
            List<WashInfoDTO> washDataDTOList = DbContext.VehicleWash.GetWaitWashList(cdKaisya, cdTenpo);

            // 取得できなかった場合、NULLを返す。
            if (washDataDTOList.Count < 1)
            {
                return null;
            }

            // セルフ洗車/サービス洗車一覧整理用
            List<WashInfoDTO> tempWashDataSeiRiList = new List<WashInfoDTO>(washDataDTOList);

            // セルフ洗車/サービス洗車一覧初期化
            washDataDTOList = new List<WashInfoDTO>();
            // 引渡し時間
            DateTime tmHkyoutei = new DateTime();

            // 取得データの整理
            foreach (WashInfoDTO resData in tempWashDataSeiRiList)
            {
                // セルフ洗車の場合、作業完了時間に [ＲＦＩＤ紐づけ時間＋ 洗車枠時間 ] をセット
                if (resData.KbLink == L3Constant.DB.KB_LINK.OMOTENASHI)
                {
                    resData.DtWorkComp = resData.DtWorkComp.Add(TimeSpan.FromMinutes(washTime));
                }
                // SMBの場合
                else if (resData.KbLink == L3Constant.DB.KB_LINK.SMB)
                {
                    if (resData.DdHkyoTei != null && resData.TmHkyoTei != null)
                    {
                        // 引渡し時間をdatetimeに変換
                        tmHkyoutei = DateTime.Parse(resData.DdHkyoTei.Insert(4, "/").Insert(7, "/") + " " + resData.TmHkyoTei.Insert(2, ":") + ":00");
                        // 現在の日時と比較し、SMB引渡時間が現在時間を過ぎたとき、次のレコード処理する
                        if (tmHkyoutei.CompareTo(DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd HH:mm:00"))) < 0)
                        {
                            continue;
                        }
                    }
                }

                washDataDTOList.Add(resData);
            }

            // SMB引渡時間が現在時間を過ぎたサービス洗車のみ場合、NULLを返す。
            if (washDataDTOList.Count < 1)
            {
                return null;
            }

            // SMB実績ステータス取得
            List<SMBINFODTO> smbInfoList = DbContext.VehicleWash.GetVehicleSMBStatusList(cdKaisya, cdTenpo, washDataDTOList);
            if (smbInfoList != null)
            {
                for(int i = 0; i < washDataDTOList.Count; i++)
                {
                    if (washDataDTOList[i].KbLink == L3Constant.DB.KB_LINK.SMB)
                    {
                        // 取得したSMB実績ステータスをWashInfoDTOのSMB実績ステータスにセット
                        foreach (SMBINFODTO smbDTO in smbInfoList)
                        {
                            if (washDataDTOList[i].CdSmbYoYaKu == smbDTO.CdSmbYoYaKu)
                            {
                                washDataDTOList[i].CdSmbJiseKiST = smbDTO.CdSmbJiseKiST;
                                break;
                            }
                        }
                    }
                }
            }

            WashWaitList data = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now, WashListType.WashAppleWatch, washDataDTOList);

            // 洗車計画から表示順に予約を取得する
            var temp = new List<WashInfoDTO>();
            foreach (var t in data.TimeTable.AsParallel().AsOrdered())
            {
                foreach (var s in t.Schedule.AsParallel().AsOrdered())
                {
                    if (s.Data.Count > 0)
                        temp.AddRange(s.Data);
                }
            }

            data.Data = new List<WashInfoDTO>(temp);

            // 洗車対象を時間枠に詰め込み
            return data;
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

            // タイムスケジュールを作成
            var timeTable = CreateTimeSchedule(cdKaisya, cdTenpo, dateStr);

            return CreateWashPlan(timeTable, targetDate, mode, targetList);
        }

        /// <summary>
        /// 洗車計画作成
        /// </summary>
        /// <param name="timeTable"></param>
        /// <param name="targetDate"></param>
        /// <param name="mode"></param>
        /// <param name="targetList"></param>
        /// <returns></returns>
        private WashWaitList CreateWashPlan(List<TimeTable> timeTable, DateTime targetDate, WashListType mode, List<WashInfoDTO> targetList)
        {
            var dateStr = targetDate.ToWashPlan();
            StringBuilder start = crtStartLog(dateStr, mode, targetList);

            // Returnパラメータ作成
            var washList = new WashWaitList();
            washList.TimeTable = timeTable;

            var work = new List<WashInfoDTO>();
            var express = new List<WashInfoDTO>();
            var free = new List<WashInfoDTO>();
            var reservAll = new List<WashInfoDTO>();

            // 全体の洗車予約リストから種別毎に振り分ける
            if ((mode == WashListType.WashAllList) ||
                (mode == WashListType.WashManageList))
            {
                // 作業開始済み車両取得
                work.AddRange(targetList
                    .Where(o => o.DT_WASH_START.HasValue)
                    .OrderBy(o => o.DT_WASH_START)
                    .AsParallel().AsOrdered()
                    .Select(o =>
                    {
                        SetWorkStartTime(washList.TimeTable, o);
                        if (o.KbReserv == L3Constant.DB.KB_RESERV.FREE)
                        {
                            o.DtWorkStartDisp = o.DT_WASH_START.Value;
                        }
                        else
                        {
                            o.DtWorkStartDisp = o.DtWorkStart;
                        }
                        return o;
                    }));

                // 特急車取得
                express.AddRange(targetList
                    .Where(o => o.CstmrInfo.CdWashStat != L3Constant.DB.CD_WASHSTAT.WORKING &&
                                o.CstmrInfo.FgExpress == "1")
                    .OrderBy(o => o.setExpressTime)
                    .AsParallel().AsOrdered()
                    .Select(r => SetWorkStartTime(washList.TimeTable, r)));

                // 無料枠取得
                free.AddRange(targetList
                    .Where(o => o.KbReserv == L3Constant.DB.KB_RESERV.FREE &&
                                o.CstmrInfo.FgExpress == "0" &&
                                !o.DT_WASH_START.HasValue &&
                                !o.DT_WIPE_START.HasValue)
                    .OrderBy(o => o.NoWash)
                    .AsParallel().AsOrdered()
                    .Select(r => SetWorkStartTime(washList.TimeTable, r)));

                // 予約枠取得
                reservAll.AddRange(targetList
                    .Where(o => o.KbReserv == L3Constant.DB.KB_RESERV.RESERV &&
                                o.CstmrInfo.FgExpress == "0" &&
                                o.CstmrInfo.CdWashStat != L3Constant.DB.CD_WASHSTAT.WORKING)
                    .OrderBy(o => o.DtWorkComp)
                    .AsParallel().AsOrdered()
                    // 開始時間を算出
                    .Select(r => SetWorkStartTime(washList.TimeTable, r)));
            }
            // セルフ洗車/サービス洗車一覧取得対応
            else if (mode == WashListType.WashAppleWatch)
            {
                // 無料枠取得
                free.AddRange(targetList
                    .Where(o => o.KbReserv == L3Constant.DB.KB_RESERV.FREE)
                    .OrderBy(o => o.DtWorkComp)
                    .Select(r => SetWorkStartTime(washList.TimeTable, r)));

                // 予約枠取得
                reservAll.AddRange(targetList
                    .Where(o => o.KbReserv == L3Constant.DB.KB_RESERV.RESERV)
                    .OrderBy(o => o.DtWorkComp)
                    // 開始時間を算出
                    .Select(r => SetWorkStartTime(washList.TimeTable, r)));
            }
            else
            {
                // 無料枠取得
                free.AddRange(targetList
                    .Where(o => o.KbReserv == L3Constant.DB.KB_RESERV.FREE)
                    .OrderBy(o => o.NoWash)
                    .Select(r => SetWorkStartTime(washList.TimeTable, r)));

                // 予約枠取得
                reservAll.AddRange(targetList
                    .Where(o => o.KbReserv == L3Constant.DB.KB_RESERV.RESERV)
                    .OrderBy(o => o.DtWorkComp)
                    // 開始時間を算出
                    .Select(r => SetWorkStartTime(washList.TimeTable, r)));
            }

            // 実施予定
            Tuple<IList<WashInfoDTO>, IList<WashInfoDTO>> reservSplit =
                reservAll.Split<WashInfoDTO>(r => targetDate < r.DtWorkStart);
            IEnumerable<WashInfoDTO> reserv = reservSplit.Item1;
            // 予約遅れ分
            IEnumerable<WashInfoDTO> incomp = reservSplit.Item2;

            if ((mode == WashListType.WashAllList) ||
                (mode == WashListType.WashManageList))
            {
                // 作業中の洗車は開始実績時間に対応する枠に固定
                // 遅れも元の時間枠に固定
                reserv = work.Concat(reserv).Concat(incomp);
            }

            // 予約（固定）枠をタイムテーブルに適用
            washList = ApplyReservWashFrame(mode, targetDate, washList, reserv);

            // 自由枠に詰め込む対象を抽出する
            Queue<WashInfoDTO> queue = null;
            if ((mode == WashListType.WashAllList) ||
                (mode == WashListType.WashManageList))
            {
                // 未完了&作業中は時間固定のため除外
                queue = new Queue<WashInfoDTO>(express.Concat(free));
            }
            else
            {
                queue = new Queue<WashInfoDTO>(incomp.Concat(free));
            }

            // 無料（自由）枠をタイムテーブルに適用
            washList = ApplyFreeWashFrame(mode, targetDate, washList, queue);

            StringBuilder end = crtEndLog(washList);
            OutputWashPlanEvidencdLog(DbContext.ProgramId,
                                      DateTime.Now,
                                      true,
                                      start.ToString() + end.ToString());

#if DEBUG
            // 時間枠占有状況出力
            foreach (var t in washList.TimeTable)
            {
                System.Diagnostics.Debug.WriteLine(string.Format("| {0}時 ----------------------------|", t.Param.TmWashHour.ToString("00")));
                foreach (var s in t.Schedule)
                {
                    System.Diagnostics.Debug.WriteLine(ToDebugStr(s));
                }
            }
            System.Diagnostics.Debug.WriteLine("|----------------------------------|");
#endif

            return washList;
        }

        /// <summary>
        /// 固定枠を適用
        /// </summary>
        /// <param name="washList">予約適用先リスト</param>
        /// <returns>予約適用済みリスト</returns>
        private WashWaitList ApplyReservWashFrame(WashListType mode, DateTime targetDate, WashWaitList washList, IEnumerable<WashInfoDTO> reserv)
        {
            // 予約枠から詰め込む
            foreach (var r in reserv.AsParallel())
            {
                // 対象時の枠を走査
                if (washList.TimeTable.Exists(t => t.Param.TmWashHour == r.DtWorkStart.Hour))
                {
                    var s = washList.TimeTable.Single(t => t.Param.TmWashHour == r.DtWorkStart.Hour);
                    foreach (var elm in s.Schedule)
                    {
                        // 作業開始時間が枠に入っているかチェックする
                        if (elm.IsInTime(r.DtWorkStart))
                        {
                            // 時間枠に登録
                            if (elm.Data.Count > 0)
                                r.KbScSupport = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                            else
                                r.KbScSupport = L3Constant.DB.KB_SCSUPPORT.NONE;
                            r.Delete = true;

                            // 洗車一覧リストの作業中項目の作業完了予定時間には開始実績時間＋時間枠サイズを表示
                            if (mode == WashListType.WashAllList || mode == WashListType.WashManageList)
                            {
                                r.DtWorkComp = r.DtWorkComp;
                                if (r.DT_WASH_START.HasValue)
                                {
                                    r.DtWorkCompDisp = r.DtWorkStartDisp.AddMinutes(elm.HourPerAmount);
                                }
                                else
                                {
                                    r.DtWorkStartDisp = r.DtWorkStart;
                                    r.DtWorkCompDisp = r.DtWorkComp;
                                }
                            }
                            // セルフ洗車/サービス洗車一覧取得対応で追加
                            else if (mode == WashListType.WashAppleWatch)
                            {
                                r.DtWorkStartDisp = elm.StartTime;
                                r.DtWorkCompDisp = elm.EndTime;
                            }

                            elm.Data.Add(r);
                            washList.Data.Add(r);
                        }
                    }
                }
            }

            return washList;
        }

        /// <summary>
        /// 自由枠を適用
        /// </summary>
        /// <param name="washList">予約適用先リスト</param>
        /// <param name="queue">時間枠に適用する洗車予約</param>
        /// <returns>予約適用済みリスト</returns>
        private WashWaitList ApplyFreeWashFrame(WashListType mode, DateTime targetDate, WashWaitList washList, Queue<WashInfoDTO> queue)
        {
            // タイムテーブルから対象時間以降の空き時間枠を抽出する
            var schedules = washList.TimeTable
                // 現在時間以降
                .Where(t => t.Param.TmWashHour >= targetDate.Hour)
                // 枠を抽出
                .Select(t =>
                {
                    return t.Schedule
                        // 空きのみ
                        .Where(s => s.Data.Count == 0 && s.StartTime > targetDate)
                        .Select(s => new { Schedule = s, ReqTime = t.Param.SpecTime });
                })
                .SelectMany(t => t);

            // 空いている時間枠に予約を適用していく
            foreach (var s in schedules)
            {
                if (queue.Any())
                {
                    var elm = queue.Dequeue();
                    elm.KbScSupport = L3Constant.DB.KB_SCSUPPORT.NECESSARY;

                    if (mode == WashListType.WashAllList || mode == WashListType.WashManageList)
                    {
                        elm.DtWorkStartDisp = s.Schedule.StartTime;
                        elm.DtWorkCompDisp = s.Schedule.EndTime;
                    }
                    // セルフ洗車/サービス洗車一覧取得対応で追加
                    else if (mode == WashListType.WashAppleWatch)
                    {
                        elm.DtWorkStartDisp = s.Schedule.StartTime;
                        elm.DtWorkCompDisp = s.Schedule.EndTime;
                    }

                    s.Schedule.Data.Add(elm);
                    washList.Data.Add(elm);
                }
                else
                    break;
            }
            // 詰め込みきれなかった場合
            var lastHour = washList.TimeTable.Last().Schedule.Last();
            while (queue.Any())
            {
                // 最終枠に詰め込む
                var elm = queue.Dequeue();
                if (mode == WashListType.WashAllList || mode == WashListType.WashManageList)
                {
                    elm.DtWorkStartDisp = lastHour.StartTime;
                    elm.DtWorkCompDisp = lastHour.EndTime;
                }
                lastHour.Data.Add(elm);
                washList.Data.Add(elm);
            }

            return washList;
        }

        /// <summary>
        /// 洗車空き時間＋空の洗車枠を取得
        /// </summary>
        /// <returns></returns>
        private WashWaitInfo GetFreeWashFrame(WashListType mode, List<TimeTable> timeSchedule, VehicleWashReservInfo reserv)
        {
            var result = new WashWaitInfo();
            result.Result = (int)ReservErr.OK;
            DateTime targetDate = reserv.WashCompleteTime;
            TimeSchedule frame = null;
            double waitTime = 0;

            // 予約情報から探す
            foreach (TimeTable t in timeSchedule)
            {
                foreach (TimeSchedule s in t.Schedule)
                {
                    if (s.Used || s.IsInTime(targetDate))
                    {
                        // 現在時間枠もしくは
                        // 割当済み枠の時間を加算
                        waitTime += Math.Ceiling(t.Param.SpecTime);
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

            // 空き枠が存在しなかった場合は最終枠を返す
            if (frame == null)
            {
                frame = timeSchedule.Last().Schedule.Last();
            }

            if (frame != null)
            {
                result.WashDate = targetDate.ToWashPlan();
                result.WashNo = GetNextWashNo(reserv.CdKaisya, reserv.CdTenpo, result.WashDate);
                waitTime += Math.Ceiling(frame.HourPerAmount);
                result.WaitTime = (int)waitTime;
                result.WashStartTime = frame.StartTime;
                result.WashEndTime = frame.EndTime;

                if (mode == WashListType.WashWaitTimeAndGetFreeFrame)
                {
                    // 予約情報を登録
                    var sData = new SetReservWashInfo();
                    sData.CdKaisya = reserv.CdKaisya;
                    sData.CdTenpo = reserv.CdTenpo;
                    sData.CdVcl = reserv.CdVcl;
                    sData.YoyakuId = reserv.YoyakuId;
                    sData.RttId = reserv.RttId;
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
            else
            {
                result.WaitTime = (int)waitTime;
            }

            return result;
        }

        /// <summary>
        /// 無料の予約を登録する
        /// </summary>
        private int SetFreeReservWash(SetReservWashInfo setData, bool fl_express = false)
        {
            int result = 0;
            int cnt = 0;

            // 洗車予約を登録する
            var dto = new TVWL315T_DTO();
            dto.CdKaisya = setData.CdKaisya;    // 
            dto.CdTenpo = setData.CdTenpo;      //
            dto.DdWashPlan = setData.WashDate;  // 
            dto.NoWash = setData.WashNo;
            dto.CdVcl = setData.CdVcl;          //
            dto.CdYoyaku = setData.YoyakuId;    //
            dto.CdRtt = setData.RttId;          // 
            dto.KbReserv = L3Constant.DB.KB_RESERV.FREE;
            dto.KbLink = L3Constant.DB.KB_LINK.OMOTENASHI;
            dto.KbScSupport = (fl_express) ? L3Constant.DB.KB_SCSUPPORT.NECESSARY : L3Constant.DB.KB_SCSUPPORT.NONE;
            dto.DtWorkComp = setData.WashEndTime;
            dto.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;
            dto.dtSetExpr = (fl_express) ? setData.dtSetExpress : null;    //

            // 洗車予約を登録確認
            if (DbContext.VehicleWash.GetWashVehicleIsPlan(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdYoyaku, dto.CdRtt, true) == 1)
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
                                               ReservDiv div,
                                               VehicleWashReservInfo reservData)
        {
            var rData = new WashWaitInfo();
            rData.Result = (int)ReservErr.OK;
            rData.WashEndTime = reservData.WashCompleteTime;

            // 作業開始時間を取得
            var wData = new WashInfoDTO();
            wData.DtWorkComp = rData.WashEndTime;
            wData.DdWashplan = reservData.WashCompleteTime.ToWashPlan();
            wData = SetWorkStartTime(timeSchedule, wData);

            var setData = new SetReservWashInfo();
            setData.CdKaisya = reservData.CdKaisya;
            setData.CdTenpo = reservData.CdTenpo;
            setData.CdVcl = reservData.CdVcl;
            setData.YoyakuId = reservData.YoyakuId;
            setData.RttId = reservData.RttId;
            setData.WashDate = reservData.WashCompleteTime.ToWashPlan();
            setData.WashNo = GetNextWashNo(reservData.CdKaisya, reservData.CdTenpo, setData.WashDate);
            setData.WashStartTime = wData.DtWorkStart;
            setData.WashEndTime = wData.DtWorkComp;
            setData.KbScSuport = L3Constant.DB.KB_SCSUPPORT.NONE;
            setData.DdSeibiComp = reservData.DdSaGyoEnd;
            setData.TmSeibiComp = reservData.TmSagyoEnd;
            setData.DdHYotei = reservData.DdHYotei;
            setData.TmHYotei = reservData.TmHYotei;
            setData.CdJisekiSt = reservData.CdJisekiSt;
            setData.DtDisable = reservData.DtDisable;   //おもてなし-1232対応 洗車キャンセル情報追加
            setData.FlRestore = reservData.FlRestore;   //おもてなし-1232対応 洗車キャンセル情報追加
            // おもてなし-1300 add start 項目追加
            setData.KbSensha = reservData.KbSensha;
            // おもてなし-1300 add end 項目追加
            // 作業開始時間の時刻を取得
            int hour = int.Parse(wData.DtWorkStart.ToString("HH"));

            // 予約情報から探す
            foreach (TimeTable t in timeSchedule.Where(t => t.Param.TmWashHour == hour))
            {
                // 洗車計画日から同一時間帯を探す
                if (hour == t.Param.TmWashHour)
                {
                    // スケジュールがない時は強制に登録する
                    if (t.Schedule.Count == 0)
                    {
                        setData.KbScSuport = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
                        break;
                    }

                    // 時間帯で探す
                    foreach (TimeSchedule s in t.Schedule)
                    {
                        // 指定の時間帯にあるかつデータが含まれているか確認する
                        if (s.IsInTime(wData.DtWorkStart) && s.Data.Count > 0)
                        {
                            setData.KbScSuport = L3Constant.DB.KB_SCSUPPORT.NECESSARY;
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
        /// サービス洗車予約登録
        /// </summary>
        /// <param name="setData">登録対象</param>
        /// <param name="div">動作区分</param>
        /// <returns></returns>
        private int SetFixedReservWash(SetReservWashInfo setData, ReservDiv div)
        {
            int result = 0;

            // 洗車予約を登録する
            var dto = new TVWL315T_DTO();
            dto.CdKaisya = setData.CdKaisya;    // 
            dto.CdTenpo = setData.CdTenpo;      //
            dto.DdWashPlan = setData.WashDate;  // 
            dto.NoWash = setData.WashNo;
            dto.CdVcl = setData.CdVcl;          //
            dto.CdYoyaku = setData.YoyakuId;    //
            dto.CdRtt = setData.RttId;          // 
            dto.KbReserv = L3Constant.DB.KB_RESERV.RESERV;
            dto.ddSeibiComp = setData.DdSeibiComp;
            dto.tmSeibiComp = setData.TmSeibiComp;
            dto.ddHYotei = setData.DdHYotei;
            dto.tmHYotei = setData.TmHYotei;
            dto.cdJisekiSt = setData.CdJisekiSt;
            dto.DtDisable = setData.DtDisable;  //おもてなし-1232対応　洗車キャンセル情報追加
            dto.FlRestore = setData.FlRestore;  //おもてなし-1232対応　洗車キャンセル情報追加
            // おもてなし-1300 add start
            dto.KbSensha = setData.KbSensha;
            // おもてなし-1300 add end

            switch (div)
            {
                case ReservDiv.RESERV_SMB:    // SMB
                    dto.KbLink = L3Constant.DB.KB_LINK.SMB;
                    break;
                case ReservDiv.RESERV_RECEPT:    // 予約
                    dto.KbLink = L3Constant.DB.KB_LINK.OMOTENASHI;
                    break;
                case ReservDiv.RESERV_RAITEN:    // 来店
                    dto.KbLink = L3Constant.DB.KB_LINK.OMOTENASHI;
                    break;

            }
            dto.KbScSupport = setData.KbScSuport;
            dto.DtWorkComp = setData.WashEndTime;
            dto.KbDelete = L3Constant.DB.KB_DELETE.NO_DELETE;

            var commonProc = new Action(() =>
            {
                if (div == ReservDiv.RESERV_SMB)
                {   
                    if (dto.CdYoyaku.HasValue &&
                        DbContext.VehicleWash.GetWashVehicleIsPlan(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdYoyaku, null, false) == 1)
                    {   // 整備の洗車予約
                        // 予約に紐づく洗車予約をキャンセルする
                        SetReservWashCancel(dto.CdKaisya, dto.CdTenpo, CANCEL_RECEPT, dto.CdVcl, dto.CdYoyaku, null);
                    }

                    if (dto.CdRtt.HasValue &&
                        DbContext.VehicleWash.GetWashVehicleIsPlan(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, null, dto.CdRtt, false) == 1)
                    {   // サービス飛込受付後の整備の洗車予約

                        // 来店に紐づく洗車予約をキャンセルする
                        SetReservWashCancel(dto.CdKaisya, dto.CdTenpo, CANCEL_RAITEN, dto.CdVcl, null, dto.CdRtt);
                    }
                }
                else if ((div == ReservDiv.RESERV_RAITEN || div == ReservDiv.RESERV_RECEPT) &&
                         DbContext.VehicleWash.GetWashVehicleIsPlan(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, null, dto.CdRtt, true) == 1)
                {   // 無料洗車予約

                    // 来店に紐づく洗車予約をキャンセルする
                    SetReservWashCancel(dto.CdKaisya, dto.CdTenpo, CANCEL_RAITEN, dto.CdVcl, null, dto.CdRtt);
                }

                // 洗車予約を登録する
                //DbContext.VehicleWash.SetReserv(dto);
                // おもてなし-1069対応
                for (int i = 1; i <= 3; i++)
                {
                    try
                    {
                        if (DbContext.VehicleWash.SetReserv(dto) != -1) break;

                    }
                    catch (Exception ex)
                    {

                        if (i < 3)
                        {
                            //洗車番号の再取得
                            dto.NoWash = GetNextWashNo(dto.CdKaisya, dto.CdTenpo, dto.DdWashPlan);
                        }
                        else
                        {
                            throw ex;
                        }
                    }
                }
            });

            TVWL315T_DTO chgDto = null;

            // 予約情報を元に洗車計画を取得する
            if (setData.RttId.HasValue)
            {   /* 来店済み整備洗車（サービス飛込み含む）、無料洗車（外出時）*/

                // 来店通知IDで洗車予約検索
                chgDto = DbContext.VehicleWash.GetVehicleWashPlanRtt(setData.CdKaisya, setData.CdTenpo, setData.RttId.Value);
            }

            if (setData.YoyakuId.HasValue && (chgDto == null || chgDto.RecordCount == 0))
            {   /* 未来店整備洗車 */

                // 予約IDで洗車予約検索
                chgDto = DbContext.VehicleWash.GetVehicleWashPlanYoyaku(setData.CdKaisya, setData.CdTenpo, setData.YoyakuId.Value);
            }

            if (chgDto != null)
            {
                if (ReservDiv.RESERV_SMB == div && chgDto.RecordCount != 0)
                {   /* 来店済み整備洗車（サービス飛込み含む）、未来店整備洗車　かつ 洗車予約有 */

                    commonProc();

                    // 車両作業実績をキャンセル前の予約と紐付ける
                    DbContext.VehicleWash.UpdateWorkActual(setData.CdKaisya,
                        setData.CdTenpo,
                        setData.YoyakuId.Value,
                        chgDto.DdWashPlan,
                        chgDto.NoWash,
                        setData.WashDate,
                        setData.WashNo);

                    // 車両ステータスをキャンセル前の予約と紐付ける
                    DbContext.VehicleWash.UpdateVehicleStatus(setData.CdKaisya,
                        setData.CdTenpo,
                        setData.CdVcl,
                        setData.WashDate,
                        setData.WashNo);

                    // 洗車計画変更log出力
                    Log.Info(String.Format("SMB Yoyaku Change "));
                }
                else
                {   /* 無料洗車（外出時）、整備洗車（洗車予約 新規作成時）*/
                    // メモ：外出時の洗車情報の紐づけは、上位関数にて実施している
                    commonProc();
                }
            }
            else
            {
                commonProc();
            }

            return result;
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

            return CreateTimeSchedule(master, targetDate);
        }

        /// <summary>
        /// 処理能力情報からタイムスケジュールを作成する
        /// </summary>
        /// <param name="master"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        private List<TimeTable> CreateTimeSchedule(List<WashHourMasterDTO> master, string targetDate)
        {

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
                work.Param = new WashHourMasterDTO();
                work.Param.DdWashplan = targetDate;
                work.Param.TmWashHour = i;
                work.Param.NoHourSpec = 0;

                // マスタに時間データのチェック
                foreach (WashHourMasterDTO dto in master)
                {
                    // 着工時間がある
                    if (dto.TmWashHour == work.Param.TmWashHour)
                    {
                        work.Param = dto;
                        break;
                    }
                }
                /* 枠がないところ全時間とする */
                if (work.Param.NoHourSpec == 0)
                {
                    var sc = new TimeSchedule();
                    sc.StartTime = new DateTime(year, month, day, work.Param.TmWashHour, 0, 0);
                    sc.EndTime = sc.StartTime.AddHours(1);
                    if (sc.EndTime.Hour == 0)
                    {
                        // 終了時間が0時の枠は前日内に収める
                        sc.EndTime = sc.EndTime.AddMilliseconds(-1);
                    }
                    // スケジュールを登録する
                    work.Schedule.Add(sc);
                }
                else
                {
                    // 1回の洗車に必要な時間
                    double unitTime = work.Param.SpecTime;
                    var start = new DateTime(year, month, day, work.Param.TmWashHour, 0, 0);
                    // 時間当たりの枠を作成する
                    for (int j = 0; j < work.Param.NoHourSpec; j++)
                    {
                        var sc = new TimeSchedule();

                        sc.StartTime = start.AddMinutes(j * unitTime);
                        sc.EndTime = sc.StartTime.AddMinutes(unitTime);

                        if ((j + 1) == work.Param.NoHourSpec)
                        {
                            var now = new DateTime(year, month, day, work.Param.TmWashHour, 0, 0);
                            sc.EndTime = now.AddHours(1);
                            if (sc.EndTime.Hour == 0)
                            {
                                // 終了時間が0時の枠は前日内に収める
                                sc.EndTime = sc.EndTime.AddMilliseconds(-1);
                            }
                        }

                        // スケジュールを登録する
                        work.Schedule.Add(sc);
                    }
                }
                data.Add(work);
            }

            return data;
        }
        #endregion

        #region 洗車時間算出
        /// <summary>
        /// 予約の作業開始時間を算出
        /// </summary>
        /// <param name="timeSchedule"></param>
        /// <param name="reserv"></param>
        private WashInfoDTO SetWorkStartTime(List<TimeTable> timeSchedule, WashInfoDTO data)
        {
            //おもてなし-1093 詳細ログ
            string strStatus = string.Empty;
            string strDtWorkComp = string.Empty;
            string strSpecTime = string.Empty;

            for (int j = 0; j < timeSchedule.Count; j++)
            {
                // 作業終了時間
                int hour = int.Parse(data.DtWorkComp.ToString("HH"));

                // 作業時間
                if (hour == timeSchedule[j].Param.TmWashHour)
                {
                    try
                    {
                        strStatus = "開始時間算出";
                        strDtWorkComp = data.DtWorkComp.ToString();
                        strSpecTime = timeSchedule[j].Param.SpecTime.ToString();

                        // 開始時間を算出
                        DateTime startTime = data.DtWorkComp.AddMinutes(-timeSchedule[j].Param.SpecTime);
                        data.DtWorkStart = startTime;

                        // 開始の時間
                        var starthour = int.Parse(startTime.ToString("HH"));

                        // 開始時と終了時が異なる時
                        if (starthour != hour)
                        {
                            int idx = j - 1;
                            if (idx < 0)
                            {
                                // 作業終了時間の頭とする
                                data.DtWorkStart = new DateTime(data.DtWorkComp.Year, data.DtWorkComp.Month, data.DtWorkComp.Day, hour, 0, 0);
                            }
                            else if (starthour < hour)
                            {
                                strStatus = "完了時間 - 作業完了前の時間帯処理時間";
                                strSpecTime = timeSchedule[idx].Param.SpecTime.ToString();

                                // 作業完了時間の前の時間帯の処理時間を完了時間から引く
                                data.DtWorkStart = data.DtWorkComp.AddMinutes(-(timeSchedule[idx].Param.SpecTime));
                            }
                            else if (starthour > hour)
                            {
                                // 作業終了時間の頭とする
                                data.DtWorkStart = new DateTime(data.DtWorkComp.Year, data.DtWorkComp.Month, data.DtWorkComp.Day, hour, 0, 0);
                            }
                        }
                        break;

                    }
                    catch (ArgumentOutOfRangeException ax)
                    {
                        //おもてなし-1093 詳細ログ
                        Log.Error(string.Format("ArgumentOutOfRangeException (GetWorkTime Status:{0} dtWorkComp:{1} SpecTime:{2}", strStatus, strDtWorkComp, strSpecTime));
                        throw ax;
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// 作業開始時間から作業完了時間を算出する
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="StartTime"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        public DateTime GetWorkEndTime(CommonParameter cp, DateTime StartTime, string targetDate)
        {
            List<TimeTable> timeTable = CreateTimeSchedule(cp.cdKaisya, cp.cdTenpo, targetDate);
            return GetWorkEndTime(timeTable, StartTime);
        }

        /// <summary>
        /// 作業開始時間から作業完了時間を算出する
        /// </summary>
        /// <param name="timeSchedule"></param>
        /// <param name="StartTime"></param>
        /// <returns></returns>
        private DateTime GetWorkEndTime(List<TimeTable> timeSchedule, DateTime StartTime)
        {

            DateTime ret = StartTime;
            int hour = ret.Hour;

            // 時間割
            for (int i = 0; i < timeSchedule.Count; i++)
            {
                // 時間帯情報を取得
                if (hour != timeSchedule[i].Param.TmWashHour)
                {
                    continue;
                }
                else
                {
                    // その時間帯の能力値を足す
                    ret = ret.AddMinutes(timeSchedule[i].Param.SpecTime);
                    break;
                }
            }

            return ret;
        }

        #endregion

        #region 洗車実績登録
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

            // 来店通知がない事はないので処理しない。
            if (rttId == null)
                return 0;

            //設定値マスタから洗車工程区分を取得
            SettingMasterDTO workProcess = this.DbContext.GetSettingMaster.GetSettingMaster(cdKaisya, cdTenpo, L3Constant.L03, L3Constant.CD_SETTING.WORK_PROCESS);

            // 来店通知IDをコンバートする
            decimal rtt = decimal.Parse(rttId.ToString());
            TVWL315T_DTO dto315 = null;
            string errStr = "";

            ConvertWashPlan wash = dcodeWashPlan(rtt);
            switch (wash.result)
            {
                case (int)cnvWashPlanErr.OK:    /* 洗車計画情報 */

                    // 洗車計画情報を取得
                    dto315 = this.DbContext.VehicleWash.GetVehicleWashPlan(cdKaisya, cdTenpo, wash.plan, wash.no);

                    /// 洗車実績を取得
                    decimal cdYoyaku = decimal.Parse(dto315.CdYoyaku.ToString());
                    TVWL313TDTO dto313 = this.DbContext.TVWL313T.SelectYoyaku(cdKaisya, cdVcl, cdYoyaku);

                    // 洗車計画に対して既に来店通知が紐づいている
                    if (dto315.CdRtt != null)
                    {
                        if (dto313.cdWorkStatus != L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE)
                        {
                            // 洗車実績を更新
                            cnt = DbContext.VehicleWash.UpdateCarWashWipeUpRtt(cdKaisya, cdTenpo,
                                cdVcl, rtt, cdStatusDB, cdSyain, statusFlg, cdStatus, dto315.KbLink == L3Constant.DB.KB_LINK.SMB, workProcess.SettingValue);
                            if (cnt == 0)
                            {
                                errStr = string.Format("おもてなし-1072(1) rtt convert Err param: cdKaisya:{0} cdTenpo:{1} cdVcl:{2} rtt:{3} cdStatusDB:{4} cdSyain:{5} statusFlg:{6} cdStatus:{7} dto315.KbLink:{8} workProcess.SettingValue:{9}", cdKaisya, cdTenpo, cdVcl, rtt, cdStatusDB, cdSyain, statusFlg, cdStatus, dto315.KbLink, workProcess.SettingValue);
                                Log.Error(errStr);
                            }
                        }
                        else
                        {
                            cnt = 1;
                        }
                    }
                    else
                    {
                        // 作業実績番号の確定をする
                        int noActual = 0;
                        if (dto313.rCnt == 0)
                        {
                            // 洗車実績番号取得
                            TVWL313TDTO dto = new TVWL313TDTO();
                            noActual = this.DbContext.TVWL313T.GetMaxActual(cdKaisya, cdVcl);
                            dto.cdKaisya = cdKaisya;
                            dto.cdVcl = cdVcl;
                            dto.noActual = noActual;
                            dto.cdTenpo = cdTenpo;
                            dto.cdYoyaku = dto315.CdYoyaku;
                            dto.rttId = dto315.CdRtt;
                            dto.ddWashPlan = dto315.DdWashPlan;
                            dto.noWash = dto315.NoWash;
                            dto.cdWorkStatus = cdStatus;
                            switch (cdStatus)
                            {
                                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT:     /* 整備待ち */
                                    dto.cdMainteStatus = cdStatusDB;
                                    break;
                                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN:       /* 整備開始 */
                                    dto.cdMainteStatus = cdStatusDB;
                                    dto.dtMainteStart = DateTime.Now;
                                    break;
                                case L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE: /* 整備完了 */
                                    dto.cdMainteStatus = cdStatusDB;
                                    dto.dtMainteEnd = DateTime.Now;
                                    break;
                                case L3Constant.DB.CD_STTSWORK.WASH_WAIT:            /* 洗車待ち */
                                    dto.cdWashStatus = cdStatusDB;
                                    break;
                                case L3Constant.DB.CD_STTSWORK.WASH_IN:              /* 洗車開始 */
                                    dto.cdWashStatus = cdStatusDB;
                                    dto.dtWashStart = DateTime.Now;
                                    dto.cdWashSyain = cdSyain;
                                    break;
                                case L3Constant.DB.CD_STTSWORK.WASH_COMPLETE:        /* 洗車完了 */
                                    dto.cdWashStatus = cdStatusDB;
                                    dto.dtWashEnd = DateTime.Now;
                                    dto.cdWashSyain = cdSyain;
                                    break;
                                case L3Constant.DB.CD_STTSWORK.WIPE_WAIT:            /* 拭上待ち */
                                    dto.cdWipeStatus = cdStatusDB;
                                    break;
                                case L3Constant.DB.CD_STTSWORK.WIPE_IN:　　　　　　  /* 拭上開始 */
                                    dto.dtWipeStart = DateTime.Now;
                                    dto.cdWipeStatus = cdStatusDB;
                                    dto.cdWipeSyain = cdSyain;
                                    break;
                                case L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE:　　　　/* 拭上完了 */
                                    dto.dtWipeEnd = DateTime.Now;
                                    dto.cdWipeStatus = cdStatusDB;
                                    dto.cdWipeSyain = cdSyain;
                                    break;
                            }
                            cnt = this.DbContext.TVWL313T.Insert(dto);
                            if (cnt == 0)
                            {
                                errStr = string.Format("おもてなし-1072(2) rtt convert Err param: noActual:{0} cdKaisya:{1} cdVcl:{2} noActual:{3} cdTenpo:{4} dto315.CdYoyaku:{5} dto315.CdRtt:{6} dto315.DdWashPlan:{7} dto315.NoWash:{8} cdStatus:{9}", noActual, cdKaisya, cdVcl, noActual, cdTenpo, dto315.CdYoyaku, dto315.CdRtt, dto315.DdWashPlan, dto315.NoWash, cdStatus);
                                Log.Error(errStr);
                            }
                        }
                        else
                        {
                            // 洗車実績番号取得
                            noActual = (int)dto313.noActual;
                            // 洗車実績を更新
                            cnt = DbContext.VehicleWash.UpdateCarWashWipeUpPlan(cdKaisya, cdTenpo, cdVcl, wash.plan, wash.no, cdStatusDB, cdSyain, statusFlg, cdStatus, dto315.KbLink == L3Constant.DB.KB_LINK.SMB, workProcess.SettingValue);
                            if (cnt == 0)
                            {
                                errStr = string.Format("おもてなし-1072(3) rtt convert Err param: cdKaisya:{0} cdTenpo:{1} cdVcl:{2} wash.plan:{3} wash.no:{4} cdStatusDB:{5} cdSyain:{6} statusFlg:{7} cdStatus:{8} dto315.KbLink:{9} workProcess.SettingValue:{10}", cdKaisya, cdTenpo, cdVcl, wash.plan, wash.no, cdStatusDB, cdSyain, statusFlg, cdStatus, dto315.KbLink, workProcess.SettingValue);
                                Log.Error(errStr);
                            }
                        }
                    }
                    break;

                case (int)cnvWashPlanErr.rtt:   /* 来店通知ID   */

                    // 洗車計画情報を取得
                    dto315 = this.DbContext.VehicleWash.GetVehicleWashPlanRtt(cdKaisya, cdTenpo, rtt);

                    // 洗車実績を登録
                    cnt = DbContext.VehicleWash.UpdateCarWashWipeUpRtt(cdKaisya, cdTenpo, cdVcl, rtt, cdStatusDB, cdSyain, statusFlg, cdStatus, dto315.KbLink == L3Constant.DB.KB_LINK.SMB, workProcess.SettingValue);
                    if (cnt == 0)
                    {
                        errStr = string.Format("おもてなし-1072(4) rtt convert Err param: cdKaisya:{0} cdTenpo:{1} cdVcl:{2} rtt:{3} cdStatusDB:{4} cdSyain:{5} statusFlg:{6} cdStatus:{7} dto315.KbLink:{8} workProcess.SettingValue:{9}", cdKaisya, cdTenpo, cdVcl, rtt, cdStatusDB, cdSyain, statusFlg, cdStatus, dto315.KbLink, workProcess.SettingValue);
                        Log.Error(errStr);
                    }
                    break;
                default:
                    errStr = string.Format("おもてなし-1072(5) rtt convert Err param: cdVcl:{0} rttId:{1} cdStatus:{2} cdSyain:{3} statusFlg:{4}", cdVcl, rttId == null ? "null" : rtt.ToString(), cdStatus, cdSyain, statusFlg);
                    Log.Error(errStr);
                    return 0;
            }

            return cnt;
        }

        /// <summary>
        /// 洗車実績登録
        /// </summary>
        /// <returns>msg</returns>
        public int SendResultWash(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain)
        {

            // おもてなし-1219 調査
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("おもてなし-1219 SendResultWash Begin. kaisyaCd:{0}, tenpoCd:{1}", cdKaisya, cdTenpo));

            int cnt = 0;
            int resultCode = (int)ReservErr.OK;

            // 不具合-098 受付完了前にSMBを開始すると洗車開始完了ができない不具合で
            // 事前に洗車計画を取得して0件であればエラーコードを返却する
            switch (cdStatus)
            {
                case "20":
                case "21":
                case "22":
                case "30":
                case "31":
                case "32":
                    decimal rtt = decimal.Parse(rttId.ToString());
                    ConvertWashPlan wash = dcodeWashPlan(rtt);
                    if (wash.result == (int)cnvWashPlanErr.OK)
                    {
                        // 洗車計画情報を取得
                        TVWL315T_DTO dto315 = this.DbContext.VehicleWash.GetVehicleWashPlan(cdKaisya, cdTenpo, wash.plan, wash.no);

                        //取得件数が0件であればエラーコードを返却して処理を終了する
                        if (dto315.RecordCount == 0)
                        {
                            return (int)ReservErr.NothingWashPlan;
                        }
                    }
                    break;
            }

            cnt = this.SetResultWash(cdKaisya, cdTenpo, cdVcl, rttId, cdStatus, cdSyain);

            //設定値マスタから洗車工程区分を取得
            SettingMasterDTO workProcess = this.DbContext.GetSettingMaster.GetSettingMaster(cdKaisya, cdTenpo, L3Constant.L03, L3Constant.CD_SETTING.WORK_PROCESS);

            // 通知IDの判定
            var tutiCdAry = new List<string>(); 
            // 機能IDの判定
            string funcId = "0";

            // 通知IDの追加と機能IDの判定
            switch (cdStatus)
            {
                case "20":
                    funcId = WASH_FUNC_ID;
                    tutiCdAry.Add(CARWASH_WAIT);
                    break;
                case "21":
                    funcId = WASH_FUNC_ID;
                    tutiCdAry.Add(CARWASH_START);
                    break;
                case "22":
                    funcId = WASH_FUNC_ID;
                    tutiCdAry.Add(CARWASH_COMPLETE);
                    // 洗車工程区分により分岐
                    switch (workProcess.SettingValue)
	                {
                        case L3Constant.DB.KB_WPROCESS.SINGLE:
                            // 1工程管理の場合
                            tutiCdAry.Add(CARWIPE_COMPLETE);
                            break;
		                default:
                            // 通常（2工程管理）の場合
                            break;
	                }
                    break;
                case "30":
                    funcId = WIPE_FUNC_ID;
                    tutiCdAry.Add(CARWIPE_WAIT);
                    break;
                case "31":
                    funcId = WIPE_FUNC_ID;
                    tutiCdAry.Add(CARWIPE_START);
                    break;
                case "32":
                    funcId = WIPE_FUNC_ID;
                    tutiCdAry.Add(CARWIPE_COMPLETE);
                    break;
                default:
                    tutiCdAry.Add("0");
                    break;
            }

            // 通知の内容を作成
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters[KAISYA_CD] = cdKaisya;
            parameters[TENPO_CD] = cdTenpo;
            if (rttId.HasValue)
            {
                parameters[RTT_CD] = rttId.Value.ToString();
            }

            Log.Trace("おもてなし-1219 SendResultWash 通知送信 開始");
            foreach (var item in tutiCdAry)
            {
                // 通知送信
                // 一度SuccessするとDB接続が切断されるので、インスタンスを再生成
                L0ServiceContext l0Context = new L0ServiceContext(funcId);
                l0Context.GeneralPurposeNotification.Notify(cdKaisya, cdTenpo, item, parameters);
            }
            Log.Trace("おもてなし-1219 SendResultWash通知送信 終了");

            // おもてなし-1219 調査
            Log.Trace(string.Format("おもてなし-1219 SendResultWash End. elapsed:{0}, kaisyaCd:{1}, tenpoCd:{2}"
                , watch.Elapsed.ToString("s'.'ffff")
                , cdKaisya
                , cdTenpo
                ));

            return resultCode;
        }

        /// <summary>
        /// 作業開始予定時間取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ddWashPlan">洗車計画日</param>
        /// <param name="dtWorkComp">作業終了予定時間</param>
        /// <returns></returns>
        public WorkTimeInfo GetWorkTime(string cdKaisya, string cdTenpo, string ddWashPlan, DateTime dtWorkComp)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (String.IsNullOrEmpty(ddWashPlan))
                throw new ArgumentException("Argument Err (ddWashPlan)");


            var watch = Stopwatch.StartNew();

            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, ddWashPlan:{2}, dtWorkComp:{3}", cdKaisya, cdTenpo, ddWashPlan, dtWorkComp));

            //タイムスケジュールを作成
            List<TimeTable> timeSchedule = CreateTimeSchedule(cdKaisya, cdTenpo, ddWashPlan);

            //洗車情報に終了予定時間を格納
            WashInfoDTO washInfo = new WashInfoDTO()
                        {
                            DtWorkComp = dtWorkComp

                        };

            //作業開始時間の取得
            washInfo = SetWorkStartTime(timeSchedule, washInfo);

            //戻り値
            WorkTimeInfo ret = new WorkTimeInfo();

            //戻り値に格納
            ret.Result = (int)WorkTimeErr.OK;                                                   //取得結果
            ret.washStartTime = washInfo.DtWorkStart;                                           //洗車開始時間
            ret.wipeStartTime = GetWipeStartTime(washInfo.DtWorkStart, washInfo.DtWorkComp);    //拭上開始時間

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }

        /// <summary>
        /// 拭上開始時間取得
        /// </summary>
        /// <param name="startTime">作業開始時間</param>
        /// <param name="compTime">作業完了時間</param>
        /// <returns></returns>
        private DateTime GetWipeStartTime(DateTime startTime, DateTime compTime)
        {
            //戻り値
            DateTime ret = new DateTime();

            //作業開始時間と作業完了時間
            TimeSpan ts = compTime - startTime;

            //中間時間を算出
            ret = startTime + new TimeSpan(ts.Ticks / 2);

            return DateTime.Parse(ret.ToString("yyyy-MM-dd HH:mm:00"));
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

        /// <summary>
        /// log出力用のファイル名取得
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        private bool TryParseDecimal(string str, int len)
        {
            bool ret = false;
            if (str == null)
                return ret;
            if (str.Length != len)
                return ret;
            decimal dstr = 0;
            if (decimal.TryParse(str, out dstr) == false)
                return ret;

            ret = true;
            return ret;
        }

        /// <summary>
        /// 洗車計画をdecimalにコンバート
        /// </summary>
        /// <param name="washPlan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        public decimal ecodeWashPlan(ConvertWashPlan data)
        {
            decimal ret = 0;

            // データ桁数チェック
            if (!TryParseDecimal(data.plan, 8))
            {
                Log.Error(string.Format("Wash Plan convert Err : washPlan:{0} washNo:{1}", data.plan, data.no));
                return 0;
            }

            // 洗車計画をdecimal化
            ret = decimal.Parse(data.plan + data.no.ToString().PadLeft(4, '0'));
            if (ret.ToString().Length != 12)
            {
                Log.Error(string.Format("Wash Plan convert Err : washPlan:{0} washNo:{1}", data.plan, data.no));
                return 0;
            };

            return -ret;
        }
        /// <summary>
        /// 洗車計画をdecimalにデコード
        /// </summary>
        /// <param name="washPlan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        private ConvertWashPlan dcodeWashPlan(decimal cnvRtt)
        {
            ConvertWashPlan ret = new ConvertWashPlan()
            {
                result = (int)cnvWashPlanErr.Err
            };

            // targetErr
            if (cnvRtt >= 0)
            {
                Log.Trace(string.Format("Wash Plan Decode Rtt : rtt:{0}", cnvRtt));
                ret.result = (int)cnvWashPlanErr.rtt;
                return ret;
            }

            string linkWashPlan = (cnvRtt * -1).ToString();
            if (linkWashPlan.Length != 12)
            {
                Log.Error(string.Format("Wash Plan Decode Length Err : rtt:{0}", cnvRtt));
                ret.result = (int)cnvWashPlanErr.Length;
                return ret;
            }

            ret.plan = linkWashPlan.Substring(0, 8);
            ret.no = int.Parse(linkWashPlan.Substring(8, 4));
            DateTime dt = new DateTime();
            if (DateTime.TryParse(ret.plan.Substring(0, 4) + "/" + ret.plan.Substring(4, 2) + "/" + ret.plan.Substring(6, 2), out dt) == false)
            {
                Log.Error(string.Format("Wash Plan Decode Target Err : rtt:{0}", cnvRtt));
                ret.result = (int)cnvWashPlanErr.NotPlan;
                return ret;
            }

            ret.result = (int)cnvWashPlanErr.OK;
            return ret;
        }

        /// <summary>
        /// 検索条件漢字判別
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        private bool IsKanji(string keyword)
        {
            bool isKanji = false;
            //漢字が含まれていないか調べる
            if (System.Text.RegularExpressions.Regex.IsMatch(keyword,
                @"[\p{IsCJKUnifiedIdeographs}" +
                @"\p{IsCJKCompatibilityIdeographs}" +
                @"\p{IsCJKUnifiedIdeographsExtensionA}]|" +
                @"[\uD840-\uD869][\uDC00-\uDFFF]|\uD869[\uDC00-\uDEDF]"))
            {
                isKanji = true;
            }

            return isKanji;
        }

        /// <summary>
        /// 検索条件かな・カナ→ｶﾅ変換
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        private string ConvertKana(string keyword)
        {
            return Microsoft.VisualBasic.Strings.StrConv(keyword, Microsoft.VisualBasic.VbStrConv.Katakana | Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
        }
        #endregion

        #region ログ出力
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private StringBuilder crtStartLog(string targetDate, WashListType mode, List<WashInfoDTO> targetList)
        {
            StringBuilder ret = new StringBuilder();

            ret.AppendLine(string.Format("CreateWashPlan: targetDate=\"{0}\", mode=\"{1}\"", targetDate, mode));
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
        private StringBuilder crtEndLog(WashWaitList targetList)
        {
            StringBuilder ret = new StringBuilder();

            ret.AppendLine("");
            ret.AppendLine(string.Format("[timeSchedule]"));
            for (int i = 0; i < targetList.TimeTable.Count; i++)
            {
                ret.AppendLine(string.Format("  WashPlan:{0}, hour:{1}, OneHourSpec:{2}, SpecTime:{3} "
                                            , targetList.TimeTable[i].Param.DdWashplan
                                            , targetList.TimeTable[i].Param.TmWashHour.ToString("00")
                                            , targetList.TimeTable[i].Param.NoHourSpec
                                            , targetList.TimeTable[i].Param.SpecTime));

                for (int j = 0; j < targetList.TimeTable[i].Schedule.Count; j++)
                {
                    TimeSchedule tWork = targetList.TimeTable[i].Schedule[j];
                    ret.AppendLine(string.Format("    No:" + (j + 1).ToString("00") + " st:{0}  ed:{1}", tWork.StartTime.ToString("HH:mm:ss"), tWork.EndTime.ToString("HH:mm:ss")));

                    for (int k = 0; k < tWork.Data.Count; k++)
                        ret.AppendLine(getWashInfoLog(tWork.Data[k]));
                }
            }

            ret.AppendLine("");
            ret.AppendLine(string.Format("[resultList]"));
            for (int i = 0; i < targetList.Data.Count; i++)
                ret.AppendLine(getWashInfoLog(targetList.Data[i]));

            return ret;
        }

        private string getWashInfoLog(WashInfoDTO work)
        {
            return string.Format("      rtt:{0}, vcl:{1}, yoyaku:{2}, washPlan:{3}, washNo:{4}, sc:{5}, reserv:{6}, link:{7}, start:{8}, end:{9}"
                                     , work.CdRtt, work.CdVcl, work.CdYoyaku
                                     , work.DdWashplan, work.NoWash
                                     , work.KbScSupport
                                     , work.KbReserv
                                     , work.KbLink
                                     , work.DtWorkStart, work.DtWorkComp);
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

            //出力対象アプリID
            string targetAppIdStr = ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.appIds"];

            if (string.IsNullOrEmpty(targetAppIdStr))
            {
                return;
            }

            string[] targetAppIds = targetAppIdStr.Split(',');

            // web.configに定義されたIDでないと出力しない
            if (-1 == Array.IndexOf(targetAppIds, appId))
                return;

            string folderPath = Path.Combine(cfg, DateTime.Now.ToString("yyyyMMdd"), appId);

            // フォルダがない場合は作成する
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(@folderPath);




            // ファイル名
            string fileName = Path.Combine(folderPath, rcvDate.ToString("yyyyMMdd_HH00") + "_WashPlan.txt");
            try
            {
                // ファイルに書き込む
                using (LockStreamWriter evidence = new LockStreamWriter(fileName, true))
                {
                    evidence.WriteLine(string.Format("----{0} {1}---------"
                                       , "WashPlan Log Output Start", DateTime.Now.ToString("HH:mm:ss")));
                    evidence.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("wash plan. evidence output err : appid:{0}, message:{1}", appId, ex.Message));
            }
        }

#if DEBUG
        // デバッグ用情報出力
        private static string ToDebugStr(TimeSchedule s)
        {
            var b = string.Format("|{0}|{1}|", s.StartTime.ToString("HH:mm:ss"), s.EndTime.ToString("HH:mm:ss"));
            if (s.Used)
            {
                var f = s.Data.First();
                b += string.Format("洗車No.{0} {1}引渡予定 {2}|", f.NoWash.ToString("00"), f.DtWorkComp.ToString("HH:mm:ss"), f.KbReserv == "02" ? "予約" : "無料");
            }
            else
            {
                b += "空き            |";
            }
            return (b += s.IsInTime(DateTime.Now) ? "<現在時間>" : "");
        }
#endif
        #endregion
    }
}
