using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    public interface ISC9L30604Service
    {
        /// <summary>
        /// 回送車両の情報を取得する
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        SC9L30604Model GetKaisoVehicleInfo(string CdKaisya, string CdTenpo, decimal vclId);
    }
}
