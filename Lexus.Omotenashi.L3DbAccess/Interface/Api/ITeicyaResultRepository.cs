using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Api
{
    public interface ITeicyaResultRepository
    {

        /// <summary>
        /// 来店者ステータスの更新
        /// </summary>
        /// <param name="dto">呈茶ステータスDTO</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新対象</returns>
        int UpdateVisitorStatus(VisitorTenpoInfoT_DTO dto, DbTransaction txn);
    }
}
