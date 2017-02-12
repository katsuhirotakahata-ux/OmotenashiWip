using System;
namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IVehicleWashReservationService
    {
        /// <summary>
        /// 受付洗車予約登録(AC9L30902)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="reservedDate">予約日時</param>
        /// <returns>登録結果</returns>
        int SetTodayReservation(string kaisyaCd, string tenpoCd, decimal vclCd, DateTime reservedDate);

        /// <summary>
        /// 前日洗車予約登録(AC9L30903)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="reservedDate">予約日時</param>
        /// <returns>登録結果</returns>
        int SetYesterdayReservation(string kaisyaCd, string tenpoCd, decimal vclCd, DateTime reservedDate);

        /// <summary>
        /// 洗車予約登録関数(AC9L30904)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="reservedDate">予約日時</param>
        /// <returns>登録結果</returns>
        int SetCarWashReservation(string kaisyaCd, string tenpoCd, decimal vclCd, DateTime reservedDate);
    }
}
