using System.Data;
namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L00243_来店詳細画面のデータアクセスクラス
    /// </summary>
    public interface ISC9L00243Repository
    {
        /// <summary>
        /// 来店通知情報取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        DataTable GetNotifyVisit(decimal rttCd);

        /// <summary>
        /// 予約情報取得（受付完了前）
        /// </summary>
        /// <param name="kaisyaCd">会社ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="targetDate">対象日付(YYYYMMDD)</param>
        /// <param name="dtKenti">検知日時（予約がない場合用）(HH24MI)</param>
        /// <returns>予約情報</returns>
        DataTable GetReservation(string kaisyaCd, string tenpoCd, string vclCd, string cstmrCd, string targetDate, string dtKenti);

        /// <summary>
        /// 予約情報取得（受付完了後）
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報</returns>
        DataTable GetReservation(decimal rttCd);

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

        /// <summary>
        /// 来店者情報を取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaisyaCd">会社ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <returns>来店者情報</returns>
        DataTable GetVisitorInformation(decimal rttCd, string kaisyaCd, string tenpoCd);
    }
}
