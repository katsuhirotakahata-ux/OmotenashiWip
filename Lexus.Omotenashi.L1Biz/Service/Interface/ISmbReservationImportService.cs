using System;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L1Biz.Service.Interface
{
    /// <summary>
    /// SMB予約に紐づく腹持ちDB更新サービス インターフェース
    /// </summary>
    public interface ISmbReservationImportService
    {
        /// <summary>
        /// SMB予約に紐づく顧客情報の腹持ちDB更新を行う。
        /// </summary>
        /// <param name="searchConditions">検索条件リスト（各要素: "('会社コード','店舗コード')" 形式）</param>
        /// <param name="ddLastupdateFrom">更新日時（From）: 'YYYY/MM/DD HH24:MI:SS' 形式</param>
        /// <param name="ddLastupdateTo">更新日時（To）: 'YYYY/MM/DD HH24:MI:SS' 形式</param>
        /// <param name="ddCurrentDate">処理基準日: 'YYYY/MM/DD ' 形式（末尾スペース含む）</param>
        bool ImportBySmbReservation(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate);

        /// <summary>
        /// ふりわけくんAPI経由でai21レプリカDBの最終更新日時を取得する。
        /// </summary>
        /// <returns>レプリカDB最終更新日時</returns>
        DateTime GetReplicaDbUpdateDate();
    }
}
