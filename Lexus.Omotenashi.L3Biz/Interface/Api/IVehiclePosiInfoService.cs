using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.Api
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
        /// <param name="vehicleId">車両情報クラス</param>
        /// <returns>車両位置情報クラス</returns>
        //Dictionary<decimal, string> GetVehiclePosiInfo(CommonKey ck, decimal[] vehicleId);
        Dictionary<string, string> GetVehiclePosiInfo(CommonKey ck, decimal[] vehicleId);

    }
}
