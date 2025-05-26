using System;
using System.Linq;
using System.Data;
using System.Collections.Generic;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class ScStaffControlService : BaseService<L0ServiceContext, L0DbAccessContext>, IScStaffControlService
    {
        public const string FUNC_ID = "AC9L09808";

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
        public ScStaffControlService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 共通

        /// <summary>
        /// Null、空文字チェック
        /// </summary>
        /// <param name="str">対象文字列</param>
        /// <param name="isTrim">対象文字列をトリムしてからチェックするかどうか</param>
        /// <returns>Null、空文字の場合：true／それ以外：false</returns>
        public static bool IsNullOrEmpty(string str, bool isTrim = false)
        {
            var target = str;
            if (target == null)
            {
                return true;
            }

            if (isTrim)
            {
                target = target.Trim();
            }
            return (target == string.Empty);
        }

        #endregion

        /// <summary>
        /// SC応対スタッフ解除
        /// </summary>
        /// <returns></returns>
        public List<decimal> SetScOutaiStaffCancel(CommonParameter cp, string scCode)
        {
            List<decimal> ret = new List<decimal>();
            // パラメータチェック
            if (IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L09808 KaisyaCd)");
            if (IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L09808 TenpoCd)");
            if (IsNullOrEmpty(scCode, true))
                throw new ArgumentException("Argment Err (AC9L09808 scCode)");

            // スタッフの応対状況を取得(当日分のみ)
            List<OUTAI_STAFF_DTO> outaiCstmr = this.DbContext.ScStaffControlRepository.GetOutaiStaff(cp.cdKaisya, cp.cdTenpo, scCode, true);

            // SC応対解除
            foreach (var outai in outaiCstmr)
            {
                int cancel = SetScOutaiCancel(cp, outai.CdRtt);
                // 戻り値に対象となる来店通知IDを格納
                ret.Add(outai.CdRtt);
            }

            return ret;
        }

        #region SC応対

        /// <summary>
        /// SC応対解除
        /// </summary>
        /// <returns></returns>
        public int SetScOutaiCancel(CommonParameter cp, decimal rttId)
        {
            int ret = (int)result.OK;
            // パラメータチェック
            if (IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L09808 KaisyaCd)");
            if (IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L09808 TenpoCd)");

            // 現在の応対スタッフを取得
            List<OUTAI_STAFF_DTO> befStaff = this.DbContext.ScStaffControlRepository.GetOutaiStaffRtt(cp.cdKaisya, cp.cdTenpo, rttId);

            // SC紐づけ解除
            cp.TraceProgress(string.Format("SetOutaiStaffCancel rttId:{0}", rttId));
            int cnt = this.DbContext.ScStaffControlRepository.SetOutaiStaffCancel(cp.cdKaisya, cp.cdTenpo, rttId);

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
        /// スタッフ応対解除
        /// </summary>
        /// <returns></returns>
        private int SetOutaiStaffSchedule(CommonParameter cp, string scCode)
        {
            int ret = (int)result.OK;
            // パラメータチェック
            if (IsNullOrEmpty(cp.cdKaisya, true))
                throw new ArgumentException("Argment Err (AC9L09808 KaisyaCd)");
            if (IsNullOrEmpty(cp.cdTenpo, true))
                throw new ArgumentException("Argment Err (AC9L09808 TenpoCd)");

            // スタッフの応対状況を取得
            List<OUTAI_STAFF_DTO> outaiCstmr = this.DbContext.ScStaffControlRepository.GetOutaiStaff(cp.cdKaisya, cp.cdTenpo, scCode);

            // スタッフのスケジュールを取得
            STAFF_SCHEDULE_DTO scSchedule = this.DbContext.ScStaffControlRepository.GetStaffSchedule(cp.cdKaisya, cp.cdTenpo, scCode);

            // SCが応対中で応対数が0の時は出勤中に切替
            if (outaiCstmr.Count == 0 && scSchedule.KbAction == L3Constant.DB.KB_ACTION.SERVING)
            {
                STAFF_SCHEDULE2T_DTO Schedule = new STAFF_SCHEDULE2T_DTO(FUNC_ID, this.ServiceContext.UserId);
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
        public int SetStaffSchedule(CommonParameter cp, STAFF_SCHEDULE2T_DTO dto)
        {
            int ret = (int)result.OK;
            int cnt = 0;
            bool flSelfOpen = false;

            dto.hanbaitenCd = this.ServiceContext.HanbaitenCd;

            // コネクション判定
            if (this.DbContext.Connection.State != ConnectionState.Open)
            {
                // コネクションを開く
                this.DbContext.Connection.Open();
                flSelfOpen = true;
            }

            // スタッフのスケジュールを取得
            STAFF_SCHEDULE_DTO scSchedule = this.DbContext.ScStaffControlRepository.GetStaffSchedule(cp.cdKaisya, cp.cdTenpo, dto.cdSyain);
            if (scSchedule.count > 0)
            {
                dto.setUpdateDate();
                cnt = this.DbContext.ScStaffControlRepository.SetStaffSchedule(cp.cdKaisya, cp.cdTenpo, dto);
            }
            else
            {
                if (dto.kbScModori == null || dto.dtScModori == null)
                {
                    dto.kbScModori = null;
                    dto.dtScModori = null;
                }
                dto.setInsertDate();
                cnt = this.DbContext.Insert<STAFF_SCHEDULE2T_DTO>(dto, false, DbContext.TransactionHolder.Transaction);
            }

            // コネクションを開いた場合、コネクションを閉じる
            if (flSelfOpen)
            {
                this.DbContext.Connection.Close();
            }

            return ret;
        }

        #endregion

    }
}