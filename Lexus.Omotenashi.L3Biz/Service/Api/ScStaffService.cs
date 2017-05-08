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

                // DB登録
                ScOutaiT_DTO outai = new ScOutaiT_DTO(FUNC_ID, this.ServiceContext.UserId);
                outai.cdKaisya = cp.cdKaisya;
                outai.cdTenpo = cp.cdTenpo;
                outai.rttId = rttId;
                outai.noSeq = NoSeq;
                outai.cdSyain = dbStaff[0].CdSyain;
                outai.mjSyainYaku = dbStaff[0].KjSyainMeiYaku;
                outai.setInsertDate();                  // 作成/更新日を設定
                this.DbContext.Insert<ScOutaiT_DTO>(outai, false, DbContext.TransactionHolder.Transaction);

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

            // SC紐づけ解除
            cp.TraceProgress(string.Format("SetOutaiStaffCancel rttId:{0}", rttId));
            int cnt = this.DbContext.scStaff.SetOutaiStaffCancel(cp.cdKaisya, cp.cdTenpo, rttId);

            return ret;
        }

        #endregion

        #region スタッフスケジュール
        #endregion

    }
}
