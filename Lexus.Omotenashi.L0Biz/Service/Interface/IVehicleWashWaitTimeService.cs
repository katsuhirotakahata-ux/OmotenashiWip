using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
   public interface IVehicleWashWaitTimeService
    {
        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
       VehicleWashWaitTimeModel.VehicleWashWaitTimeInfo GetVehicleWashWaitTime(string kaisyaCd, string tenpoCd);

       /// <summary>
        /// 外出中リスト取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
       List<VehicleWashWaitTimeModel.OutTenpoList> GetOutTenpoList(string kaisyaCd, string tenpoCd);
    }
}
