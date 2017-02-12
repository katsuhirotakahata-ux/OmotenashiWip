using System;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVehicleWashReservationRepository
    {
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
