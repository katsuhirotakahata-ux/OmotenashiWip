using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public interface IVisitorTenpoOutRepository : IL3BaseRepository
    {
        /// <summary>
        /// 退店登録(退店)をする
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        int UpdateTaiten(VisitorTenpoInfoT_DTO dto, bool isNeedOpen = false, DbTransaction txn = null);

        /// <summary>
        /// 退店登録(在店)をする
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        int UpdateZaiten(VisitorTenpoInfoT_DTO dto, bool isNeedOpen = false, DbTransaction txn = null);

    }
}
