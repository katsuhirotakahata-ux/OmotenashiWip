namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 店内エリア別ウォッチ表示選択状態登録データアクセスInterface
    /// </summary>
    public interface IIC9L30328Repository
    {
        /// <summary>
        /// 店内エリア別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        int DeleteInStoreAreaWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        ///  店内エリア別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <param name="workNotiectionFlag">作業通知選択フラグ/param>
        /// <param name="floorMoveNotiectionFlag">店内移動通知選択フラグ</param>
        /// <returns>件数</returns>
        int InsertInStoreAreaWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string tAreaCd, string selectionFlag, string workNotiectionFlag, string floorMoveNotiectionFlag);
    }
}
