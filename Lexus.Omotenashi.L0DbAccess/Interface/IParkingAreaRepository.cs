using System.Collections.Generic;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IParkingAreaRepository
    {
        /// <summary>
        /// 駐車場情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<ParkingArea_DTO> GetParkingArea(string kaisyaCd, string tenpoCd);
    }
}
