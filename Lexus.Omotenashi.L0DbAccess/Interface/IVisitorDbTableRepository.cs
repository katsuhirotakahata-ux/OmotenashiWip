using System;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;


namespace Lexus.Omotenashi.L0DbAccess
{
    public partial class L0DbAccessContext : BaseDbAccessContext
    {
        #region リポジトリ
        /* 車両ステータス     */
        private ITVWL306TRepository _TVWL306T;
        public ITVWL306TRepository TVWL306T
        {
            get { return _TVWL306T ?? (_TVWL306T = new TVWL306TRepository(this)); }
        }
        /* 作業実績           */
        private ITVWL313TRepository _TVWL313T;
        public ITVWL313TRepository TVWL313T
        {
            get { return _TVWL313T ?? (_TVWL313T = new TVWL313TRepository(this)); }
        }
        #endregion
    }
}

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVisitorDbTableRepository
    {
    }

    #region 車両ステータス(TVWL306T)
    public interface ITVWL306TRepository
    {
        #region TVWL306T
        /// <summary>
        /// 車両ステータスを取得
        /// </summary>
        TVWL306T_DTO Select(string cdKaisya, decimal cdVcl);
        TVWL306T_DTO SelectWashPlan(string cdKaisya, string cdTenpo, string washPlan, decimal washNo);

        /// <summary>
        /// 車両ステータスを追加する
        /// </summary>
        int Insert(TVWL306T_DTO dto);

        /// <summary>
        /// 来店通知IDを変更する
        /// </summary>
        int UpDateRtt(string cdKaisya, decimal cdVcl, decimal? rttId);

        /// <summary>
        /// 洗車計画を変更する
        /// </summary>
        int UpDateWashPlan(string cdKaisya, decimal cdVcl, string WashPlan, decimal? noWash, bool link);

        /// <summary>
        /// 作業実績番号を更新する
        /// </summary>
        int UpDateNoActual(string cdKaisya, decimal cdVcl, decimal noActual);

        #endregion
    }
    #endregion

    #region 作業実績(TVWL313T)
    public interface ITVWL313TRepository
    {
        #region TVWL313T
        /// <summary>
        /// 作業実績を取得
        /// </summary>
        TVWL313TDTO Select(string cdKaisya, string cdTenpo, int noActual);
        TVWL313TDTO SelectRtt(string cdKaisya, decimal cdVcl,  decimal rtt);
        TVWL313TDTO SelectYoyaku(string cdKaisya, decimal cdVcl, decimal cdYoyaku);

        /// <summary>
        /// 作業実績を追加する
        /// </summary>
        int Insert(TVWL313TDTO dto);

        /// <summary>
        /// 作業実績を採番する
        /// </summary>
        int GetMaxActual(string kaisyaCd, decimal cdVcl);
        #endregion
    }
    #endregion
}
