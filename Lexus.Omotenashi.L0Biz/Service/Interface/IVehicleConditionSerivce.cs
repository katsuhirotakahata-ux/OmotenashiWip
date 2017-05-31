using System;
using Lexus.Omotenashi.L0Biz.Models.VehicleCondition;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IVehicleConditionService
    {
        /// <summary>
        /// 作業進捗予実取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="mokutekiCd">目的コード</param>
        /// <returns></returns>
        WorkSequence GetWorkSequence(string kaisyaCd, string tenpoCd, decimal rttId, string mokutekiCd);

    }
}
