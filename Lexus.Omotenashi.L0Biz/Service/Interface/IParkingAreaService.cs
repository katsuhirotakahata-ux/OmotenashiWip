using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{

    public interface IParkingAreaService
    {
        /// <summary>
        /// 駐車場空きエリア情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<ParkingAreaModel.ParkingInfo> Get(string kaisyaCd, string tenpoCd);
    }
}
