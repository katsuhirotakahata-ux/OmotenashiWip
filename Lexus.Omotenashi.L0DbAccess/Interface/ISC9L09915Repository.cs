using System.Collections.Generic;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 呈茶マスタ設定リポジトリ
    /// </summary>
    public interface ISC9L09915Repository
    {
        /// <summary>
        /// 工程情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>工程情報</returns>
        List<SC9L09915_GetProcessList_DTO> GetProcessList(string kaisyaCd, string tenpoCd, string shainCd);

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
        /// <param name="FlService">サービスモードフラグ</param>
        /// <param name="FlReference">参照のみフラグ</param>
        /// <param name="NoReference">参照のみ件数</param>
        /// <param name="NoSendoff">表示件数</param>
        /// <param name="FlDefault">初期表示設定フラグ</param>
        /// <returns>件数</returns>
        int InsertProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string processCd, string selectionFlag, string notificationFlag, string ownAssignedOnlyFlag, string FlService, string FlReference, string NoReference, string NoSendoff, string FlDefault);

        /// <summary>
        /// 工程別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        int DeleteProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 初期表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>初期表示</returns>
        List<SC9L09915InitialData> GetInitialDisplayList(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 初期表示情報を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="processCd">工程コード</param>
        /// <param name="FlDefault">初期表示設定フラグ</param>
        /// <returns>初期表示</returns>
        int InsertProcessInitialDisplay(string kaisyaCd, string tenpoCd, string shainCd, string processCd, string FlDefault);

        /// <summary>
        /// 店内エリア別ウォッチ表示選択状態を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>店内エリア別ウォッチ表示選択状態</returns>
        List<SC9L09915AreaInfoDataDTO> GetTAreaInfo(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 店内エリア別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <param name="workNotiectionFlag">作業通知選択フラグ</param>
        /// <param name="floorMoveNotiectionFlag">店内移動通知選択フラグ</param>
        /// <returns>店内エリア別ウォッチ表示選択状態</returns>
        int InsertInStoreAreaWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string tAreaCd, string selectionFlag, string workNotiectionFlag, string floorMoveNotiectionFlag);

        /// <summary>
        /// 店内エリア別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        int DeleteInStoreAreaWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>作業通知別ウォッチ表示選択状態</returns>
        List<SC9L09915WorkNotificationWatchDisplaySelectionDTO> GetWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);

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
        /// <returns>作業通知別ウォッチ表示選択状態</returns>
        int InsertWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string workNotificationCd, string selectionFlag, string smbServiceNotificationFlag, string washNotificationFlag, string ownAssignedOnlyNotificationFlag);

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        int DeleteWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// ゲートカメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>ゲートカメラ情報</returns>
        List<SC9L09915GateCameraDataDTO> GetGateCameraInfo(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// ゲートカメラ情報を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="gCameraCd">ゲートカメラコード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <returns>ゲートカメラ情報</returns>
        int InsertGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string gCameraCd, string selectionFlag);

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        int DeleteGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 詳細並び順を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>詳細並び順</returns>
        List<SC9L09915DetailDataDTO> GetDetailSortOrderList(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 詳細並び順を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="CdDetail">詳細ID</param>
        /// <param name="NuDispordr">表示順</param>
        /// <returns>詳細並び順</returns>
        int InsertGetDetailSortOrderList(string kaisyaCd, string tenpoCd, string shainCd, string CdDetail, string NuDispordr);

        /// <summary>
        /// 詳細並び順を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>詳細並び順</returns>
        int DeleteDetailSortOrderList(string kaisyaCd, string tenpoCd, string shainCd);
    }
}
