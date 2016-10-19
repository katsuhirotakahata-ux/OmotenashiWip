using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 店内エリアの空き情報ステータステーブルリポジトリ
    /// </summary>
    public interface ITenpoAreaInfoRepository : IL3BaseRepository
    {
        /// <summary>
        /// 店内エリアの空き情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>取得レコード</returns>
        DataTable GetAvailablesSeats(string kaisyaCd, string tenpoCd);
    }
}
