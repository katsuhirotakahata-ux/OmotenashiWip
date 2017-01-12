using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{
    /// <summary>
    /// 動作選択サービス
    /// </summary>
    public interface ISC9L30406Service
    {
        SC9L30406Model GetViewInfo(string kaisyaCd, string tenpoCd, decimal vclCd, string prevParkingArea, string nextParkingArea);  
    }
}
