namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// ゲートカメラ別ウォッチ表示選択状態登録データアクセスInterface
    /// </summary>
    public interface IIC9L20133Repository
    {
        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        int DeleteGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="gCameraCd">ゲートカメラコード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <returns>件数</returns>
        int InsertGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string gCameraCd, string selectionFlag);
    }
}
