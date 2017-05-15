using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Models.ScStaff;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.ScStaff;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IScStaffService _scStaff = null;
        public IScStaffService scStaff
        {
            get { return _scStaff ?? (_scStaff = new ScStaffService(this)); }
        }
    }
    #endregion

    #region 引数クラス
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class ScStaffService : BaseService<L3ServiceContext, L3DbAccessContext>, IScStaffService
    {
        public const string FUNC_ID = "AC9L30339";

        #region 変数
        enum result 
        {
            OK,
        }

        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public ScStaffService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 共通
        /// <summary>
        /// SC対象のを取得する
        /// </summary>
        /// <returns></returns>
        private string GetScSetting(CommonParameter cp) 
        {
            string SettingVal = "";

            // 設定値を取得する
            cp.GetSettingMaster(L3Constant.L03, new L0ServiceContext(FUNC_ID, this.ServiceContext));

            // 設定値取得
            SettingVal = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.SCAREA_DISP_KB);

            return SettingVal;

        }
        #endregion

        #region スタッフリスト
        /// <summary>
        /// SCリスト取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public List<ScStaffModel> GetStaffData(CommonParameter cp)
        {
            Log.Trace(cp.TraceStart());

            // パラメータチェック
            if (Util.IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L30339 KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L30339 TenpoCd)");

            // SCリスト取得
            cp.TraceProgress(string.Format("GetScList GetStaffData"));
            List<STAFF_DTO> staffs = this.DbContext.scStaff.GetStaffData(cp.cdKaisya, cp.cdTenpo, GetScSetting(cp));

            // スタッフ社員情報リスト
            var list = new List<ScStaffModel>();
            DbUtil.SetDTOListValueFromDTOList<ScStaffModel, STAFF_DTO>(list, staffs);

            foreach (var item in list)
            {
                if (item.dtScModori != null)
                {
                    if (item.KbScModori == L3Constant.DB.KB_SCMODORI.TODAY)
                    {
                        item.mjScModori = ((DateTime)item.dtScModori).ToShortTimeString();
                    }
                    else if (item.KbScModori == L3Constant.DB.KB_SCMODORI.OVER)
                    {
                        item.mjScModori = ((DateTime)item.dtScModori).ToString("MM/dd");
                    }
                }
            }
            Log.Trace(cp.TraceEnd());
            return list;
        }

        /// <summary>
        /// SCステータス一覧取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public List<StaffActionModel> GetStaffAction(CommonParameter cp)
        {
            Log.Trace(cp.TraceStart());

            // パラメータチェック
            if (Util.IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L30339 KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L30339 TenpoCd)");

            // SCリストステータス取得
            cp.TraceProgress(string.Format("GetScList GetStaffAction"));
            List<STAFF_ACTION_DTO> action = this.DbContext.scStaff.GetStaffAction(cp.cdKaisya, cp.cdTenpo);

            var list = new List<StaffActionModel>();
            DbUtil.SetDTOListValueFromDTOList<StaffActionModel, STAFF_ACTION_DTO>(list, action);
            Log.Trace(cp.TraceProgress(string.Format("ScStatusList:{0}", list.Count)));

            Log.Trace(cp.TraceEnd());
            return list;
        }

        /// <summary>
        /// 外出時戻り時間リスト取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public OutTimeScheduleModel GetOutTimeList(CommonParameter cp)
        {
            Log.Trace(cp.TraceStart());

            // パラメータチェック
            if (Util.IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L30339 KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L30339 TenpoCd)");

            // 戻り時間間隔
            int intervalTime = (int)cp.GetDbSettingInt(L3Constant.L03, L3Constant.CD_SETTING.SC_STAFF_RETURN_SET_INTERVAL);

            // SC戻り時間日付開始時間
            string endTimeStr = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.SC_STAFF_RETURN_TIME_END);

            // SC戻り時間日付期間
            string periodDate = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.SC_STAFF_RETURN_DATE);

            // endTimeまでのn分刻み
            var basicTime = DateTime.Parse("10:00");
            var endTime = DateTime.Parse(endTimeStr);

            // 外出時戻り時間リスト(時刻)
            var outTimeListHour = new List<OutTimeModel>();

            // 当日の戻り時間リスト
            while (basicTime <= endTime)
            {
                if (basicTime > DateTime.Now)
                {
                    var outTime = new OutTimeModel();
                    outTime.ModoriKb = "0";
                    outTime.ModoriTime = basicTime.ToShortTimeString();
                    outTimeListHour.Add(outTime);
                }
                basicTime = basicTime.AddMinutes((Double)intervalTime);
            }

            // 外出時戻り時間リスト(日付)
            var outTimeListDate = new List<OutTimeModel>();

            // 翌日以降の戻り時間リスト
            for (int i = 0; i < int.Parse(periodDate); i+=1)
            {
                var outTime = new OutTimeModel();
                outTime.ModoriKb = "1";
                basicTime = basicTime.AddDays(1);
                outTime.ModoriTime = basicTime.ToString("MM/dd");
                outTimeListDate.Add(outTime);
            }
            Log.Info(cp.TraceProgress(string.Format("HourList:{0}, DateList:{1}", outTimeListHour.Count, outTimeListDate.Count)));

            Log.Trace(cp.TraceEnd());
            return new OutTimeScheduleModel 
            { 
                OutTimeModelDate = outTimeListDate,
                OutTimeModelHour = outTimeListHour
            };
        }
        #endregion

        #region SC応対
        /// <summary>
        /// SC応対登録
        /// </summary>
        /// <returns></returns>
        public int SetScOutai(CommonParameter cp, decimal rttId, List<SetScInfo> sc) 
        {
            int ret = (int)result.OK;
            // パラメータチェック
            if (Util.IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L30339 KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L30339 TenpoCd)");

            // 紐づけるSCがいない場合は処理をしない
            if (sc == null || sc.Count == 0)
                return ret;

            // SC紐づけを解除する
            int cancel = SetScOutaiCancel(cp, rttId);
            if (cancel != (int)result.OK)
                throw new ArgumentException(string.Format("SC Outai Cancel Err (AC9L30339 rtt:{0})", rttId));

            // SCリスト取得
            cp.TraceProgress(string.Format("SetScOutai GetStaffData rttId:{0}", rttId));
            List<STAFF_DTO> staff = this.DbContext.scStaff.GetStaffData(cp.cdKaisya, cp.cdTenpo, GetScSetting(cp));

            // SC情報を登録する
            int NoSeq = 1;
            foreach (SetScInfo tStaff in sc) 
            {
                // 対象のスタッフデータを取得する
                List<STAFF_DTO> dbStaff = staff.Where(o => o.CdSyain == tStaff.cdSyain).ToList();
                if (dbStaff.Count == 0)
                    continue;

                // 応対登録
                ScOutaiT_DTO outai = new ScOutaiT_DTO(FUNC_ID, this.ServiceContext.UserId);
                outai.cdKaisya = cp.cdKaisya;
                outai.cdTenpo = cp.cdTenpo;
                outai.rttId = rttId;
                outai.noSeq = NoSeq;
                outai.cdSyain = dbStaff[0].CdSyain;
                outai.mjSyainYaku = dbStaff[0].KjSyainMeiYaku;
                outai.setInsertDate();                  // 作成/更新日を設定
                this.DbContext.Insert<ScOutaiT_DTO>(outai, false, DbContext.TransactionHolder.Transaction);

                // スケジュール更新
                StaffSchedule2T_DTO Schedule = new StaffSchedule2T_DTO(FUNC_ID, this.ServiceContext.UserId);
                Schedule.cdKaisya = cp.cdKaisya;
                Schedule.cdTenpo = cp.cdTenpo;
                Schedule.cdSyain = dbStaff[0].CdSyain;
                Schedule.kbAction = L3Constant.DB.KB_ACTION.SERVING;   // 応対中
                Schedule.kbScModori = null;
                Schedule.dtScModori = null;
                SetStaffSchedule(cp, Schedule);

                // シーケンスをインクリメント
                NoSeq += 1;
            }

            return ret;
        }

        /// <summary>
        /// SC応対解除
        /// </summary>
        /// <returns></returns>
        public int SetScOutaiCancel(CommonParameter cp, decimal rttId)
        {
            int ret = (int)result.OK;
            // パラメータチェック
            if (Util.IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L30339 KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L30339 TenpoCd)");

            // 現在の応対スタッフを取得
            List<OUTAI_STAFF_DTO> befStaff = this.DbContext.scStaff.GetOutaiStaffRtt(cp.cdKaisya, cp.cdTenpo, rttId);

            // SC紐づけ解除
            cp.TraceProgress(string.Format("SetOutaiStaffCancel rttId:{0}", rttId));
            int cnt = this.DbContext.scStaff.SetOutaiStaffCancel(cp.cdKaisya, cp.cdTenpo, rttId);

            foreach (OUTAI_STAFF_DTO bStaff in befStaff)
            {
                // 応対中だったスタッフを一旦出勤に戻す
                SetOutaiStaffSchedule(cp, bStaff.CdSyain);
            }

            return ret;
        }
        #endregion

        #region スタッフスケジュール
        /// <summary>
        /// SCステータス更新
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="syainCd"></param>
        /// <param name="actionKb"></param>
        /// <returns></returns>
        public int SetScStatus(CommonParameter cp, string SyainCd, string ActionKb, string ScModoriKb, string RetTime)
        {
            Log.Trace(cp.TraceStart(string.Format("SyainCd:{0}, ActionKb:{1}, ScModoriKb:{2}, RetTime:{3}", SyainCd, ActionKb, ScModoriKb, RetTime)));

            // パラメータチェック
            if (Util.IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L30339 KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L30339 TenpoCd)");
            if (Util.IsNullOrEmpty(SyainCd))
                throw new ArgumentException("Argment Err (AC9L30339 SyainCd)");

            // スケジュール更新
            StaffSchedule2T_DTO Schedule = new StaffSchedule2T_DTO(FUNC_ID, this.ServiceContext.UserId);
            Schedule.cdKaisya = cp.cdKaisya;
            Schedule.cdTenpo = cp.cdTenpo;
            Schedule.cdSyain = SyainCd;
            Schedule.kbAction = ActionKb;
            Schedule.kbScModori = ScModoriKb;
            if (!string.IsNullOrEmpty(RetTime))
            {
                Schedule.dtScModori = DateTime.Parse(RetTime);
            }
            else
            {
                Schedule.dtScModori = null;
            }
            SetStaffSchedule(cp, Schedule);

            Log.Trace(cp.TraceEnd());
            return (int)result.OK;
        }

        /// <summary>
        /// スタッフ応対解除
        /// </summary>
        /// <returns></returns>
        private int SetOutaiStaffSchedule(CommonParameter cp, string scCode)
        {
            int ret = (int)result.OK;
            // パラメータチェック
            if (Util.IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L30339 KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L30339 TenpoCd)");

            // スタッフの応対状況を取得
            List<OUTAI_STAFF_DTO> outaiCstmr = this.DbContext.scStaff.GetOutaiStaff(cp.cdKaisya, cp.cdTenpo, scCode);
            
            // スタッフのスケジュールを取得
            STAFF_SCHEDULE_DTO scSchedule = this.DbContext.scStaff.GetStaffSchedule(cp.cdKaisya, cp.cdTenpo, scCode);

            // SCが応対中で応対数が0の時は出勤中に切替
            if (outaiCstmr.Count == 0 && scSchedule.KbAction == L3Constant.DB.KB_ACTION.SERVING)
            {
                StaffSchedule2T_DTO Schedule = new StaffSchedule2T_DTO(FUNC_ID, this.ServiceContext.UserId);
                Schedule.cdKaisya = cp.cdKaisya;
                Schedule.cdTenpo = cp.cdTenpo;
                Schedule.cdSyain = scCode;
                Schedule.kbAction = L3Constant.DB.KB_ACTION.OFFICE_IN;   // 出勤中
                Schedule.kbScModori = null;
                Schedule.dtScModori = null;
                
                // スケジュール更新
                SetStaffSchedule(cp, Schedule);
            }

            return ret;
        }

        /// <summary>
        /// スタッフスケジュールを更新
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="scCode"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        private int SetStaffSchedule(CommonParameter cp, StaffSchedule2T_DTO dto) 
        {
            int ret = (int)result.OK;
            int cnt = 0;

            // スタッフのスケジュールを取得
            STAFF_SCHEDULE_DTO scSchedule = this.DbContext.scStaff.GetStaffSchedule(cp.cdKaisya, cp.cdTenpo, dto.cdSyain);
            if (scSchedule.count > 0)
            {
                dto.setUpdateDate();
                cnt = this.DbContext.scStaff.SetStaffSchedule(cp.cdKaisya, cp.cdTenpo, dto);
            }
            else
            {
                dto.setInsertDate();
                cnt = this.DbContext.Insert<StaffSchedule2T_DTO>(dto, false, DbContext.TransactionHolder.Transaction);
            }

            return ret;
        }
        #endregion

    }
}
