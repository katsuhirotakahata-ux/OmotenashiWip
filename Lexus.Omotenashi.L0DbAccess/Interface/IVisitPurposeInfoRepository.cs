using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 来店目的情報操作データアクセスのインターフェース
    /// </summary>
    public interface IVisitPurposeInfoRepository
    {
        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>来店目的情報</returns>
        DataTable GetVisitPurposeData(decimal cdYoyaku);

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店年月日(YYYYMMDD)形式</param>
        /// <returns>来店目的情報</returns>
        DataTable GetVisitPurposeData(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten);

        /// <summary>
        /// 来店目的[洗車]を作成
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        int CreateVisitPurposeCarWash(decimal cdRtt);

        /// <summary>
        /// 来店目的[洗車]情報を更新
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="noWash">洗車No</param>
        /// <param name="ddSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="tmSgyoed">作業終了時間(HHmm形式)</param>
        /// <returns>処理結果</returns>
        int UpdateVisitPurposeCarWash(decimal cdYoyaku, string noWash, string ddSgyoed, string tmSgyoed);

        /// <summary>
        /// 来店目的情報を新規作成します（目的編集用）
        /// </summary>
        /// <param name="dto">来店通知ID</param>
        /// <returns>処理結果</returns>
        int InsertVisitPurposeForEdit(TVWL106TDTO dto);

        /// <summary>
        /// 来店目的情報を更新します（目的編集用）
        /// </summary>
        /// <param name="dto">来店通知ID</param>
        /// <returns>処理結果</returns>
        int UpdatetVisitPurposeForEdit(TVWL106TDTO dto);

        /// <summary>
        /// 来店目的情報を削除します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>処理結果</returns>
        int DeleteVisitPurpose(decimal cdYoyaku);

        /// <summary>
        /// 来店目的情報を削除します
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>処理結果</returns>
        int DeleteVisitPurpose(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr);

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店年月日(YYYYMMDD)形式</param>
        /// <returns>来店目的情報</returns>
        DataTable GetVisitPurposeDataFromView(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten);

        /// <summary>
        /// 洗車来店の来店予定リストから来店目的情報ワークへコピー
        /// </summary>
        /// <param name="cdYoyaku">予約コード</param>
        /// <returns>来店目的情報</returns>
        int CopyBookToVisitPurposeData(decimal cdYoyaku);


        /// <summary>
        /// 来店目的ワークを来店予定リストにマージする（削除以外）
        /// また、来店予定リストのステータス及び来店IDを更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        VisitPurposeInfoRepositoryResultDTO MergeVisitPurpose(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten, decimal cdRtt);

        /// <summary>
        /// 来店目的ワークを来店予定リストにマージする（削除用）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理件数</returns>
        int UpdateVisitPurposeDelete(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten, decimal cdRtt);

        /// <summary>
        /// 来店予定リストから来店目的ワークにコピーを行う
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <returns>処理結果</returns>
        int CopyVisitPurpose(decimal cdYoyaku, string dtRaiten);

        /// <summary>
        /// 予約予定リストから来店通知IDに紐づく洗車来店と洗車を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>検索結果</returns>
        DataTable GetCarWashAndCarWashVisit(decimal cdRtt);

        /// <summary>
        /// 洗車来店を洗車データで更新する
        /// </summary>
        /// <param name="carWashVisitCdYoyaku">洗車来店予約ID</param>
        /// <param name="carWashCdYoyaku">洗車予約ID</param>
        /// <returns>更新件数</returns>
        int UpdateCarWashVisitFromCarWash(decimal carWashVisitCdYoyaku, decimal carWashCdYoyaku);

        /// <summary>
        /// 予約IDに紐づく来店予定リストDBの情報を取得する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>検索結果</returns>
        DataTable GetReservation(decimal cdYoyaku);
    }
}
