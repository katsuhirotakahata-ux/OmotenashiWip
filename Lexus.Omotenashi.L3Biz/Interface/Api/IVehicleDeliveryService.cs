using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.Api
{
    public interface IVehicleDeliveryService
    {
        /// <summary>
        /// 納車登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="rd">納車登録クラス</param>
        /// <returns>処理結果</returns>
        int Set(CommonKey ck, RegistDeliveredCar rd);
    }
}
