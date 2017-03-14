using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.Api
{
    public interface IParkingAreaService
    {
        /// <summary>
        /// 駐車場エリア登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="rd">駐車場エリアクラス</param>
        /// <returns>処理結果</returns>
        int SetParkingArea(CommonKey ck, ParkingAreaInfo arg);
    }
}
