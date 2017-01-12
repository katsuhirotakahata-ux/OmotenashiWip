using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Service.Api;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{

    public interface IParkingAreaService
    {
        /// <summary>
        /// 駐車場空きエリア情報取得
        /// </summary>
        /// <param name="commonKey">共通キー</param>
        /// <returns></returns>
        List<ParkingInfo> Get(CommonKey commonKey);
    }
}
