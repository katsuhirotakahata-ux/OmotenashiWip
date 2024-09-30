using System;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVisitorDbTableRepository
    {
    }

    #region 来店予定リストDB(TVWL101T)
    public interface ITVWL101TRepository
    {
        /// <summary>
        /// 予約IDを利用してSMB予約IDを取得
        /// </summary>
        string GetSmbYoyakuId(decimal cdYoyaku);

        /// <summary>
        /// SMB予約IDを利用して予約ID、来店通知IDを取得する
        /// </summary>
        decimal[] GetYoyakuIdCdRtt(string cdKaisya, string cdTenpo, string cdSmbyoyaku);

        int CheckNyukoStatus(string cdKaisya, string cdTenpo, string cdSmbyoyaku);
    }
    #endregion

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
        TVWL310TDTO Select(string cdKaisya, string cdTenpo, decimal rttCd, decimal chipNo);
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
        TVWL313TDTO SelectPrimary(string cdKaisya, decimal cdVcl, decimal noActual);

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

        /// <summary>
        /// 予約IDを変更(削除)する
        /// </summary>
        int UpdateYoyakuDelete(string kaisyaCd, decimal vclCd, decimal cdYoyaku);
    }
    #endregion

    #region 洗車リスト(TVWL315T)
    public interface ITVWL315TRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="DdWashplan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        TVWL315TDTO Select(string cdKaisya, string cdTenpo, string DdWashplan, int washNo);
        /// <summary>
        /// 来店通知IDを変更
        /// </summary>
        int UpDateRtt(string kaisyaCd, string cdTenpo, string washPlan, decimal noWash, decimal rttId);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int Update(TVWL315TDTO dto);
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

    
    #region ドリンクマスタ(TVWL303M)
    public interface ITVWL303MRepository
    {
        /// <summary>
        /// ドリンクマスタを店舗分全て取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="noPeople"></param>
        /// <returns></returns>
        List<TVWL303MDTO> SelectAll(string cdKaisya, string cdTenpo);
    }
    #endregion

    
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

    #region 顧客タブマスタ(TVWL315M)
    public interface ITVWL315MRepository
    {
        /// <summary>
        /// 全取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<TVWL315MDTO> Select(string cdKaisya, string cdTenpo);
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
