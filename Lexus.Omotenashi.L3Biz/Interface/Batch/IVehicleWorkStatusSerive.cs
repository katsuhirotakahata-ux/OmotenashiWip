using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IVehicleWorkStatusSerive
    {
        /// <summary>
        /// 作業状況登録
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        int SetWorkStatus(CommonKey commonKey, string fromDate);

        List<string> GetUpdateCdRttList();
    }
}
