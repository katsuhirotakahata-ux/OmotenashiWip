using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 来店目的情報操作サービスのインターフェース
    /// </summary>
    public interface IVisitPurposeInfoService
    {
        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>来店目的情報</returns>
        VisitPurposeModel GetVisitPurposeData(decimal cdYoyaku);

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店年月日(YYYYMMDD)形式</param>
        /// <returns>来店目的情報</returns>
        List<VisitPurposeModel> GetVisitPurposeData(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten);

        /// <summary>
        /// 来店通知情報から洗車情報の作成/更新を実施する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        int UpdateCarWashInfo(decimal cdRtt);

        /// <summary>
        /// 来店通知と紐づける予約情報を取得
        /// </summary>
        /// <param name="origNotifyVisitModel"></param>
        /// <returns></returns>
        List<VisitPurposeModel> GetOrigReservation(NotifyVisitModel origNotifyVisitModel);

        /// <summary>
        /// 複製先予約の取得処理
        /// </summary>
        /// <param name="origNotifyVisitModel"></param>
        /// <returns></returns>
        List<VisitPurposeModel> GetCopyReservation(NotifyVisitModel origNotifyVisitModel);

        /// <summary>
        /// 来店目的ワークを来店予定リストにマージし、来店目的ワークの削除を行う
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店年月日(YYYYMMDD)形式</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>処理結果</returns>
        /// <remarks>本メソッドは受付完了前のみ使用可能です。受付完了後に実施すると、対象予約が直近ではなく、予約当日の別時刻の予約（次の予約）になりデータに矛盾が生じます。</remarks>
        int ReflectVistPurposeInReservation(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten, decimal cdRtt, decimal cdYoyaku);

        /// <summary>
        /// 洗車来店から洗車へ
        /// </summary>
        /// <param name="CdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        int ChangePurposeCarWashVisit(decimal CdYoyaku, decimal cdRtt);

        /// <summary>
        /// 来店目的の一括登録を実施する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdMokutekiList">登録対象の来店目的コードリスト</param>
        /// <param name="compCdMokutekiList">登録完了した来店目的リスト</param>
        /// <returns></returns>
        string CreateVisitPurpose(decimal cdRtt, string[] cdMokutekiList, ref List<string> compCdMokutekiList);

        /// <summary>
        /// 来店目的情報をViewから取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店年月日(YYYYMMDD)形式</param>
        /// <returns>来店目的情報</returns>
        List<VisitPurposeModel> GetVisitPurposeDataFromView(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten);
    }
}
