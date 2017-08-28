using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IVisitorDbTableService
    {
    }

    #region 来店者/同伴者ステータス(TVWL301T)
    public interface ITVWL301TService
    {
    }
    #endregion

    #region 呈茶実績履歴(TVWL303T)
    public interface ITVWL303TService
    {
    }
    #endregion

    #region 車両ステータス(TVWL306T)
    public interface ITVWL306TService
    {
        /// <summary>
        /// 車両ステータステーブルを取得する
        /// </summary>
        TVWL306TModel GetTable(string cdKaisya, decimal cdVcl);
        TVWL306TModel GetTableWashPlan(string cdKaisya, string cdTenpo, string ddWashPlan, decimal noWash);

        /// <summary>
        /// 車両ステータステーブルに登録する
        /// </summary>
        int InsertTable(TVWL306TModel model);

        /// <summary>
        /// 来店通知IDを変更する
        /// </summary>
        int UpDateRtt(string cdKaisya, decimal cdVcl, decimal? rttId);

        /// <summary>
        /// 洗車計画を変更する
        /// </summary>
        int UpDateWashPlan(string cdKaisya, decimal cdVcl, string ddWashPlan, decimal? noWash, bool Link);
    }
    #endregion

    #region 作業報告履歴(TVWL307T)
    public interface ITVWL307TService
    {
    }
    #endregion

    #region 店内情報(TVWL310T)
    public interface ITVWL310TService
    {
        /// <summary>
        /// お客様チップ情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        TVWL310TModel GetTable(string cdKaisya, string cdTenpo, decimal rttCd, decimal chipNo);
    }
    #endregion

    #region 作業実績(TVWL313T)
    public interface ITVWL313TService
    {
        /// <summary>
        /// 作業実績テーブルを取得する
        /// </summary>
        TVWL313TModel GetTable(string cdKaisya, string cdTenpo, int ActNo);
        TVWL313TModel GetTableRtt(string cdKaisya, decimal cdVcl, decimal rttId);
        TVWL313TModel GetTableYoyaku(string cdKaisya, decimal cdVcl, decimal cdYoyaku);

        /// <summary>
        /// 作業実績番号を採番する
        /// </summary>
        int GetMaxActual(string cdKaisya, decimal vclId);

        /// <summary>
        /// 作業実績テーブルに登録する
        /// </summary>
        int InsertTable(TVWL313TModel model);

    }
    #endregion

    #region 洗車リスト(TVWL315T)
    public interface ITVWL315TService
    {
        /// <summary>
        /// 来店通知IDを変更する
        /// </summary>
        int UpDateRtt(string kaisyaCd, string cdTenpo, string washPlan, decimal noWash, decimal rttId);
    }
    #endregion

    #region スタッフスケジュール(TVWL317T)
    public interface ITVWL317TService
    {
    }
    #endregion

    #region SC応対リスト(TVWL318T)
    public interface ITVWL318TService
    {
    }
    #endregion

    #region マスタ

    #region ドリンクマスタ(TVWL303M)
    public interface ITVWL303MService
    {
        /// <summary>
        /// ドリンクマスタを取得する
        /// </summary>
        List<TVWL303MModel> GetTableAll(string cdKaisya, string cdTenpo);
    }
    #endregion

    #region 洗車時間枠マスタ(TVWL314M)
    public interface ITVWL314MService
    {
        /// <summary>
        /// 洗車計画日単位のデータを取得する
        /// </summary>
        List<TVWL314MModel> GetTable(string cdKaisya, string cdTenpo, string ddWashPlan);

        /// <summary>
        /// 洗車時間枠マスタに登録
        /// </summary>
        int InsertTable(TVWL314MModel model);

        /// <summary>
        /// 洗車時間枠マスタから削除
        /// </summary>
        int DeleteTable(string cdKaisya, string cdTenpo, string ddWashPlan);
    }
    #endregion

    #region 顧客タブマスタ(TVWL315M)
    public interface ITVWL315MService
    {
        /// <summary>
        /// 全タブ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        List<TVWL315MModel> GetAll(string cdKaisya, string cdTenpo);
    }
    #endregion

    #region 洗車作業人数マスタ(TVWL320M)
    public interface ITVWL320MService
    {
        /// <summary>
        /// 人数単位のデータを取得する
        /// </summary>
        TVWL320MModel GetTable(string cdKaisya, string cdTenpo, int noPeople);

        /// <summary>
        /// 洗車作業人数マスタに登録
        /// </summary>
        int InsertTable(TVWL320MModel model);

        /// <summary>
        /// 洗車作業人数マスタから削除
        /// </summary>
        int DeleteTable(string cdKaisya, string cdTenpo, decimal noPeople);
    }
    #endregion

    #region 洗車作業時間マスタ(TVWL321M)
    public interface ITVWL321MService
    {
        /// <summary>
        /// 洗車枠計画単位で取得
        /// </summary>
        TVWL321MModel GetTable(string cdKaisya, string cdTenpo, string ddWashSpec, decimal noWashSetting);

        /// <summary>
        /// 洗車作業時間マスタに登録
        /// </summary>
        /// <returns></returns>
        int InsertTable(TVWL321MModel model);

        /// <summary>
        /// 洗車作業時間マスタから削除
        /// </summary>
        int DeleteTable(string cdKaisya, string cdTenpo, string ddWashSpec, decimal noWashSetting);
    }
    #endregion

    #endregion
}
