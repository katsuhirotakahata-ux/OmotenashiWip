using System;
namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L00149_来店詳細画面のデータアクセスクラス
    /// </summary>
    public interface ISC9L00149Repository
    {
        /// <summary>
        /// 予約情報取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報</returns>
        System.Data.DataTable GetReservation(decimal rttCd);
    }
}
