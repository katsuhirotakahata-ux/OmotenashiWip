using System.Collections.Generic;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVehicleWashWaitTimeRepository
    {
        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        VehicleWashWaitTimeDTO.VehicleWashWaitTimeInfoDTO GetVehicleWashWaitTime(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 外出中リスト取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<VehicleWashWaitTimeDTO.OutTenpoDTO> GetOutTenpoList(string kaisyaCd, string tenpoCd);
    }
}
