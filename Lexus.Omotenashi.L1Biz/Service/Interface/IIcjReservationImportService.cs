using System.Collections.Generic;

namespace Lexus.Omotenashi.L1Biz.Service.Interface
{
    /// <summary>
    /// 現行i-CROP-J予約腹持ちDB更新サービス インターフェース
    /// </summary>
    public interface IIcjReservationImportService
    {
        /// <summary>
        /// 現行i-CROP-J予約に紐づく顧客情報の腹持ちDB更新を行う。
        /// </summary>
        /// <param name="searchConditions">検索条件リスト（各要素: "('会社コード','店舗コード')" 形式）</param>
        /// <param name="ddLastupdateFrom">更新日時（From）: 'YYYY/MM/DD HH24:MI:SS' 形式</param>
        /// <param name="ddLastupdateTo">更新日時（To）: 'YYYY/MM/DD HH24:MI:SS' 形式</param>
        /// <param name="ddCurrentDate">処理基準日: 'yyyyMMdd' 形式（GetReservationBatchFromICjのDD_CurrentDateと同一形式）</param>
        void ImportByIcjReservation(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate);
    }
}
