using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.WebService
{
    public interface IIC9L30605Repository
    {
        /// <summary>
        /// 車両の回送情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclId">車両ID</param>
        /// <returns>車両ステータステーブル(TVWL306T)</returns>
        VehicleStatusT_DTO GetKaisoVehicleInfo(string kaisyaCd, decimal vclId);
    }
}
