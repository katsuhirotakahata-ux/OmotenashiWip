using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30331;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 作業通知別ウォッチ表示選択状態取得のデータアクセスInterface
    /// </summary>
    public interface IIC9L30331Repository
    {
        /// <summary>
        /// 作業通知別ウォッチ表示選択状態を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>作業通知別ウォッチ表示選択状態</returns>
        List<IC9L30331WorkNotificationWatchDisplaySelectionDTO> GetWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);
    }
}
