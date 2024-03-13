namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 工程別ウォッチ表示選択状態登録データアクセスInterface
    /// </summary>
    public interface IIC9L00305Repository
    {
        /// <summary>
        /// 工程別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        int DeleteProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 工程別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="processCd">工程コード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <param name="notificationFlag">通知選択フラグ/param>
        /// <param name="ownAssignedOnlyFlag">担当顧客のみ通知選択フラグ</param>
        /// <returns>件数</returns>
        int InsertProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string processCd, string selectionFlag, string notificationFlag, string ownAssignedOnlyFlag);
    }
}
