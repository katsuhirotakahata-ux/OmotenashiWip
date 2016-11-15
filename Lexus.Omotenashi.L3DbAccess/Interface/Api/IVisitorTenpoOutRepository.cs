using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 退店登録APIリポジトリ
    /// </summary>
    public interface IVisitorTenpoOutRepository : IL3BaseRepository
    {
        /// <summary>
        /// 退店登録する
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        int RegisterTaiten(VisitorStatusT_DTO dto, int[] cstmrCd);

        /// <summary>
        /// 退店取消する
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        int CancelTaiten(VisitorStatusT_DTO dto, int[] cstmrCd);

    }
}
