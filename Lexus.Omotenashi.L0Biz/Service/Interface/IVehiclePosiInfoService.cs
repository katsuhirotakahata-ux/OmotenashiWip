using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 
    /// </summary>
    public interface IVehiclePosiInfoService
    {

        /// <summary>
        /// 車両位置情報取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleId">車両情報の配列</param>
        /// <returns>車両位置情報クラス</returns>
        List<VehiclePosiInfo> GetVehiclePosiInfo(string kaisyaCd, string tenpoCd, decimal[] vehicleId);

    }
}
