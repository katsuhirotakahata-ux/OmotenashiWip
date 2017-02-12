using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// SC9L20124_非通知設定管理画面のデータアクセスInterface
    /// </summary>
    public interface ISC9L20115Repository
    {
        /// <summary>
        /// ゲートカメラ情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ゲートカメラ情報</returns>
        DataTable GetGkameraInfoList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 来店通知情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaType">エリアタイプ</param>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>来店通知情報</returns>
        DataTable GetRaitenInfoList(string kaisyaCd, string tenpoCd, string areaType, string searchType, string searchValue, string[] cameraCdList = null);

        /// <summary>
        /// 来店目的情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的情報</returns>
        DataTable GetRaitenmokutekiList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 未紐づけ顔情報リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="stData">開始日時</param>
        /// <param name="edDate">終了日時</param>
        /// <returns>未紐づけ顔情報リスト</returns>
        DataTable GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd, DateTime stData, DateTime edDate);

        /// <summary>
        /// 紐づけ済顔情報リストを取得
        /// <param name="rttCdList">来店通知IDリスト</param>
        /// <returns>紐づけ済顔情報リスト</returns>
        DataTable GetPeggingFaceInfoList(decimal[] rttCdList = null);

        /// <summary>
        /// アンドン情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>アンドン情報</returns>
        DataTable GetAndonInfo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 顔画像チップの削除処理
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>更新結果</returns>
        int DeleteFaceChip(decimal KaoTutiId);

        /// <summary>
        /// 来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新結果</returns>
        int DeleteVisitChip(decimal RaitenTutiId);

        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="UketukeStatus">受付ｽﾃｰﾀｽ</param>
        /// <returns>更新結果</returns>
        int DeleteCancelVisitChip(decimal RaitenTutiId, string UketukeStatus);

        /// <summary>
        /// 来店通知チップの検索処理
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>来店通知情報</returns>
        DataTable SearchRaitenChip(string kaisyaCd, string tenpoCd, string searchType, string searchValue, string[] cameraCdList = null);

        /// <summary>
        /// 来店通知チップ非通知取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="HtSyaryoId">非通知車両ID</param>
        /// <param name="UketukeStatus">受付ｽﾃｰﾀｽ</param>
        /// <returns>更新結果</returns>
        int HitutiCancelVisitChip(decimal RaitenTutiId, decimal HtSyaryoId, string UketukeStatus);

        /// <summary>
        /// 顔通知履歴のステータスチェック処理
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="statusCdList">チェック対象のステータス</param>
        /// <returns>
        /// 引数[kaoTutiId]に該当する顔通知履歴のステータスが
        /// 引数[status]と一致する場合Ture
        /// 上記以外の場合 False
        /// </returns>
        bool KaoTutiRirekiStatusCheck(decimal kaoTutiId, string[] statusCdList);

        /// <summary>
        /// 顔通知情報の紐づけチェック
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>
        /// 引数[KaoTutiId]に該当する顔通知履歴が
        /// 既に来店通知情報と紐づいている場合Ture
        /// 上記以外の場合 False
        /// </returns>
        bool KaoInfoAssignCheck(decimal KaoTutiId);
        
        /// <summary>
        /// 顔画像チップの非通知設定処理
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>更新結果</returns>
        int FaceChipNonNotifySetting(decimal KaoTutiId);

        /// <summary>
        /// 来店通知テーブルを取得する
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店通知テーブル</returns>
        DataTable GetRaitenTutiInfo(decimal RaitenTutiId);

        /// <summary>
        /// 洗車予約テーブルを取得する
        /// </summary>
        /// <param name="CarWashId">来店通知ID</param>
        /// <returns>洗車予約テーブル</returns>
        DataTable GetCarWashInfo(decimal CarWashId);
    }
}
