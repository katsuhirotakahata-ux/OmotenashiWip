using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30604Repository
    {
        /// <summary>
        /// 回送車両情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="idVehicle"></param>
        /// <returns></returns>
        SC9L30604_DTO GetKaisoViechleInfo(string kaisyaCd, string tenpoCd, decimal idVehicle);
    }
}
