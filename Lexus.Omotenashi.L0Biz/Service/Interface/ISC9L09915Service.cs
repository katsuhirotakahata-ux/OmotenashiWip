using System.Collections.Generic;
using Lexus.Omotenashi.L0DbAccess.DTO;
using static Lexus.Omotenashi.L0Biz.Models.SC9L09915Model;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// iPhone用_通知設定サービス
    /// </summary>
    public interface ISC9L09915Service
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
        /// 工程情報を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="ProcessList">工程リスト</param>
        /// <returns>工程情報</returns>
        void RegisterProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915ModelProcess> ProcessList);

        /// <summary>
        /// 初期表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>初期表示情報</returns>
        List<SC9L09915InitialData> GetInitialDisplayList(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// エリア情報一覧を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        List<SC9L09915AreaInfoDataDTO> GetTAreaInfo(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// エリア情報一覧を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">エリア情報リスト</param>
        /// <returns>エリア情報</returns>
        void RegisterInStoreAreaWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915AreaInfoData> dataList);

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>作業通知別ウォッチ表示選択状態</returns>
        List<SC9L09915WorkNotificationWatchDisplaySelectionDTO> GetWorkNotificationWatchDisplaySelectionList(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="WorkList">作業通知別ウォッチ表示選択状態リスト</param>
        /// <returns>作業通知別ウォッチ表示選択状態</returns>
        void RegisterWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915WorkNotificationWatchDisplaySelectionData> WorkList);

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>ゲートカメラ別ウォッチ表示選択状態</returns>
        List<SC9L09915GateCameraDataDTO> GetGateCameraInfo(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="GateCameraData">ゲートカメラ別ウォッチ表示選択状態</param>
        /// <returns>ゲートカメラ別ウォッチ表示選択状態</returns>
        void RegisterGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915GateCameraData> GateCameraData);

        /// <summary>
        /// 詳細並び順情報取
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>詳細並び順情</returns>
        List<SC9L09915DetailDataDTO> GetDetailSortOrderList(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// 詳細並び順登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="DetailSortOrder">詳細並び順情</param>
        /// <returns>詳細並び順情</returns>
        void RegisterDetailSortSelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915DetailSortOrderData> DetailSortOrder);
    }
}