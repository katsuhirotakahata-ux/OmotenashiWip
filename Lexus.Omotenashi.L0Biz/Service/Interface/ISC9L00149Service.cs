using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Data;
namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L00243_来店詳細画面サービス
    /// </summary>
    public interface ISC9L00243Service
    {
        /// <summary>
        /// 予約情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報モデル</returns>
        SC9L00243Reservation GetReservationInfo(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// お好み情報（来店者メモ）を取得する
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>お好み情報（来店者メモ）</returns>
        string GetOkonomiJoho(decimal cstmrCd);

        /// <summary>
        /// お好み情報（来店者メモ）を更新する
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="mjRtmemo">来店者メモ</param>
        void UpdateOkonomiJoho(decimal cstmrCd, string mjRtmemo);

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
