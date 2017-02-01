using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Api
{
    /// <summary>
    /// 車両位置情報取得API
    /// </summary>
    public interface IVehiclePosiInfoRepository
    {
        /// <summary>
        /// 車両位置情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTempo">店舗コード</param>
        /// <param name="vehicleId">車両ID配列</param>
        /// <returns>データテーブル</returns>
        List<VehiclePosiInfoT_DTO> GetVehicleArea(string cdKaisya, string cdTempo, decimal[] vehicleId);
    }
}
