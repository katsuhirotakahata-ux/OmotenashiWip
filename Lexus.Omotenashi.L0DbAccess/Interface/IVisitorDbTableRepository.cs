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
        /* 来店者/同伴者ステータス  */
        private ITVWL301TRepository _TVWL301T;
        public ITVWL301TRepository TVWL301T
        {
            get { return _TVWL301T ?? (_TVWL301T = new TVWL301TRepository(this)); }
        }

        /* 呈茶実績履歴  */
        private ITVWL303TRepository _TVWL303T;
        public ITVWL303TRepository TVWL303T
        {
            get { return _TVWL303T ?? (_TVWL303T = new TVWL303TRepository(this)); }
        }

        /* 車両ステータス     */
        private ITVWL306TRepository _TVWL306T;
        public ITVWL306TRepository TVWL306T
        {
            get { return _TVWL306T ?? (_TVWL306T = new TVWL306TRepository(this)); }
        }

        /* 作業報告実績  */
        private ITVWL307TRepository _TVWL307T;
        public ITVWL307TRepository TVWL307T
        {
            get { return _TVWL307T ?? (_TVWL307T = new TVWL307TRepository(this)); }
        }

        /* 店内情報  */
        private ITVWL310TRepository _TVWL310T;
        public ITVWL310TRepository TVWL310T
        {
            get { return _TVWL310T ?? (_TVWL310T = new TVWL310TRepository(this)); }
        }

        /* 作業実績           */
        private ITVWL313TRepository _TVWL313T;
        public ITVWL313TRepository TVWL313T
        {
            get { return _TVWL313T ?? (_TVWL313T = new TVWL313TRepository(this)); }
        }

        /* 洗車リスト         */
        private ITVWL315TRepository _TVWL315T;
        public ITVWL315TRepository TVWL315T
        {
            get { return _TVWL315T ?? (_TVWL315T = new TVWL315TRepository(this)); }
        }

        /* スタッフスケジュール  */
        private ITVWL317TRepository _TVWL317T;
        public ITVWL317TRepository TVWL317T
        {
            get { return _TVWL317T ?? (_TVWL317T = new TVWL317TRepository(this)); }
        }

        /* SC応対リスト  */
        private ITVWL318TRepository _TVWL318T;
        public ITVWL318TRepository TVWL318T
        {
            get { return _TVWL318T ?? (_TVWL318T = new TVWL318TRepository(this)); }
        }

        #region マスタ
        /* 洗車時間枠マスタ(TVWL314M)  */
        private ITVWL314MRepository _TVWL314M;
        public ITVWL314MRepository TVWL314M
        {
            get { return _TVWL314M ?? (_TVWL314M = new TVWL314MRepository(this)); }
        }

        /* 洗車作業人数マスタ(TVWL320M)  */
        private ITVWL320MRepository _TVWL320M;
        public ITVWL320MRepository TVWL320M
        {
            get { return _TVWL320M ?? (_TVWL320M = new TVWL320MRepository(this)); }
        }

        /* 洗車作業時間マスタ(TVWL321M)  */
        private ITVWL321MRepository _TVWL321M;
        public ITVWL321MRepository TVWL321M
        {
            get { return _TVWL321M ?? (_TVWL321M = new TVWL321MRepository(this)); }
        }
        #endregion
        #endregion
    }
}

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVisitorDbTableRepository
    {
    }

    #region 来店者/同伴者ステータス(TVWL301T)
    public interface ITVWL301TRepository
    {
    }
    #endregion

    #region 呈茶実績履歴(TVWL303T)
    public interface ITVWL303TRepository
    {
    }
    #endregion

    #region 車両ステータス(TVWL306T)
    public interface ITVWL306TRepository
    {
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
    }
    #endregion

    #region 作業報告(TVWL307T)
    public interface ITVWL307TRepository
    {
    }
    #endregion

    #region 店内情報(TVWL310T)
    public interface ITVWL310TRepository
    {
        /// <summary>
        /// 来店通知単位のデータを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        List<TVWL310TDTO> Select(string cdKaisya, string cdTenpo, decimal rttCd);
    }
    #endregion

    #region 作業実績(TVWL313T)
    public interface ITVWL313TRepository
    {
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

        /// <summary>
        /// 来店通知IDを変更する
        /// </summary>
        int UpDateRttChange(string kaisyaCd, decimal vclCd, decimal workActNo, decimal? befRttId, decimal? aftrRttId);
    }
    #endregion

    #region 洗車リスト(TVWL315T)
    public interface ITVWL315TRepository
    {
        /// <summary>
        /// 来店通知IDを変更
        /// </summary>
        int UpDateRtt(string kaisyaCd, string cdTenpo, string washPlan, decimal noWash, decimal rttId);
    }
    #endregion
    
    #region スタッフスケジュール(TVWL317T)
    public interface ITVWL317TRepository
    {
    }
    #endregion

    #region SC応対リスト(TVWL318T)
    public interface ITVWL318TRepository
    {
    }
    #endregion

    #region マスタ

    #region 洗車時間枠マスタ(TVWL314M)
    public interface ITVWL314MRepository
    {
        /// <summary>
        /// 洗車計画日単位のデータを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="noPeople"></param>
        /// <returns></returns>
        List<TVWL314MDTO> Select(string cdKaisya, string cdTenpo, string ddWashPlan, int tmWashHour = 99);

        /// <summary>
        /// 洗車作業人数マスタの追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        int Insert(TVWL314MDTO dto);
        int InsertAll(List<TVWL314MDTO> dto);
        /// <summary>
        /// 洗車作業人数マスタの削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="ddWashSpec"></param>
        /// <param name="noWashSetting"></param>
        /// <returns></returns>
        int Delete(string cdKaisya, string cdTenpo, string ddWashPlan);
    }
    #endregion

    #region 洗車作業人数マスタ(TVWL320M)
    public interface ITVWL320MRepository
    {
        /// <summary>
        /// 人数単位のデータを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<TVWL320MDTO> SelectAll(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 人数単位のデータを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="noPeople"></param>
        /// <returns></returns>
        TVWL320MDTO Select(string cdKaisya, string cdTenpo, decimal noPeople);

        /// <summary>
        /// 洗車作業人数マスタの追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        int Insert(TVWL320MDTO dto);

        /// <summary>
        /// 洗車作業人数マスタの削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        int DeleteAll(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 洗車作業人数マスタの削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="ddWashSpec"></param>
        /// <param name="noWashSetting"></param>
        /// <returns></returns>
        int Delete(string cdKaisya, string cdTenpo, decimal noPeople);
    }
    #endregion

    #region 洗車作業時間マスタ(TVWL321M)
    public interface ITVWL321MRepository
    {
        /// <summary>
        /// 洗車枠計画単位で取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="ddWashSpec"></param>
        /// <param name="noWashSpec"></param>
        /// <returns></returns>
        TVWL321MDTO Select(string cdKaisya, string cdTenpo, string ddWashSpec, decimal noWashSetting);

        /// <summary>
        /// 洗車作業時間マスタの追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        int Insert(TVWL321MDTO dto);

        /// <summary>
        /// 洗車作業時間マスタの削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        int Delete(string cdKaisya, string cdTenpo, string ddWashSpec, decimal noWashSetting);

        /// <summary>
        /// 洗車作業時間マスタの削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vehicleId"></param>
        /// <returns></returns>
        int Delete(string cdKaisya, string cdTenpo);
    }
    #endregion

    #endregion
}
