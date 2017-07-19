using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ITenpoFloorService
    {
        /// <summary>
        /// 店内フロア一覧取得
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <returns></returns>
        List<TenpoFloorModel> GetTFloorInfo(CommonParameter cp);
    }
}
