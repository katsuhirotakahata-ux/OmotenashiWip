namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 作業通知別ウォッチ表示選択状態登録データアクセスInterface
    /// </summary>
    public interface IIC9L30332Repository
    {
        /// <summary>
        /// 作業通知別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        int DeleteWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="workNotificationCd">作業通知コード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <param name="smbServiceNotificationFlag">SMBサービス通知選択フラグ</param>
        /// <param name="washNotificationFlag">洗車通知選択フラグ</param>
        /// <param name="ownAssignedOnlyNotificationFlag">担当顧客のみ通知選択フラグ</param>
        /// <returns>件数</returns>
        int InsertWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string workNotificationCd, string selectionFlag, string smbServiceNotificationFlag, string washNotificationFlag, string ownAssignedOnlyNotificationFlag);
    }
}
