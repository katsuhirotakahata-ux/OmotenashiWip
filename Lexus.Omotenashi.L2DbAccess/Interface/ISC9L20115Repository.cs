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
        /// 顔カメラ情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ゲートカメラ情報</returns>
        DataTable GetFaceCameraInfoList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="type">取得区分(00:来店, 10:削除)</param>
        /// <param name="excludedCameraList">除外カメラコードリスト</param>
        /// <returns>来店通知情報</returns>
        DataTable GetVisitNoticeList(string kaisyaCd, string tenpoCd, string type, string[] excludedCameraList = null);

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
        /// <param name="cameraList">取得除外顔カメラコード</param>
        /// <returns>未紐づけ顔情報リスト</returns>
        DataTable GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd, DateTime stData, DateTime edDate, string[] cameraList);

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
    }
}
