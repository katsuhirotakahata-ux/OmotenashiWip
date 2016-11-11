using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Api
{
    public interface IVisitorAreaSetPosiRepository
    {
        /// <summary>
        /// 来店者ステータス情報の更新(NULL更新あり)
        /// </summary>
        /// <param name="dto">来店者ステータステーブル</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        int UpdateVisitorStatus(VisitorTenpoInfoT_DTO dto, DbTransaction txn);
    }
}
