using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Api
{
    public interface IParkingAreaRepository
    {
        /// <summary>
        /// 駐車場エリア登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="nextPAreaCd">移動先駐車エリアコード</param>
        /// <returns>駐車エリア登録DTOのリスト</returns>
        AC9L30401_DTO GetVehicleInfo(string kaisyaCd, decimal vclCd, string nextPAreaCd);
    }
}