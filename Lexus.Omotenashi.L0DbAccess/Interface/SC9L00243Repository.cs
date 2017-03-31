using System;
namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L00243_来店詳細画面のデータアクセスクラス
    /// </summary>
    public interface ISC9L00243Repository
    {
        /// <summary>
        /// 予約情報取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報</returns>
        System.Data.DataTable GetReservation(decimal rttCd);

        /// <summary>
        /// 来店者メモ取得
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>お好み情報（来店者メモ）</returns>
        string GetMjRtMemo(decimal cstmrCd);

        /// <summary>
        /// 来店者メモ更新
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="mjRtmemo">来店者メモ</param>
        int UpdateMjRtMemo(decimal cstmrCd, string mjRtmemo);

        /// <summary>
        /// 顧客IDを取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <returns>顧客ID</returns>
        decimal GetCstmrCd(decimal rttCd, decimal kaotutiCd);

    }
}
