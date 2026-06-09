namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    /// <summary>
    /// SMB予約腹持ちインポートリポジトリ インターフェース
    /// </summary>
    public interface ISmbReservationImportRepository
    {
        /// <summary>
        /// 指定されたMERGE SQLをおもてなしDBに対して実行する。
        /// </summary>
        /// <param name="sql">MERGE SQL文字列（パラメータ値埋め込み済み）</param>
        void MergeTable(string sql);
    }
}
