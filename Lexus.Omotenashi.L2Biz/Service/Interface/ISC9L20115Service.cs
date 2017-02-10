using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20115_来店表示(管理モニター)サービスのInterface
    /// </summary>
    public interface ISC9L20115Service
    {
        /// <summary>
        /// 来店通知チップ表示エリア情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaType">エリアタイプ</param>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>エリア情報</returns>
        SC9L20115AreaData GetAreaData(string kaisyaCd, string tenpoCd, string areaType, string searchType, string searchValue, string[] cameraCd = null);

        /// <summary>
        /// アンドン情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        SC9L20115AndonAreaData GetAndonData(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 顔認識エリア情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="timeType">取得時間</param>
        /// <param name="cameraList">取得除外顔カメラコード</param>
        /// <returns></returns>
        SC9L20115FaceAreaData GetFaceAreaData(string kaisyaCd, string tenpoCd, string timeType, string[] cameraList, string groupCd = null);

        /// <summary>
        /// 顔画像情報の削除処理
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>更新結果</returns>
        string DeleteFaceChip(decimal KaoTutiId);

        /// <summary>
        /// Push通知処理を実施します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="cameraCode">更新した来店チップのカメラコード</param>
        /// <param name="TutiIdList">通知IDリスト</param>
        void ExecutPush(string kaisyaCd, string tenpoCd, decimal raitenTutiId, string cameraCode, Dictionary<string, string> TutiIdList, decimal vclCd = 0);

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
        /// <returns>更新結果</returns>
        int DeleteCancelVisitChip(decimal RaitenTutiId);

        /// <summary>
        /// ゲートカメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraList">選択中カメラリスト</param>
        /// <returns></returns>
        List<SC9L20115GateCameraData> GetGateCameraList(string kaisyaCd, string tenpoCd, string[] cameraList);

        /// <summary>
        /// 顔カメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraList">選択中カメラリスト</param>
        /// <returns>ゲートカメラ情報</returns>
        List<SC9L20115GateCameraData> GetFaceCameraList(string kaisyaCd, string tenpoCd, string[] cameraList);

        /// <summary>
        /// 来店通知チップの検索処理
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>来店通知情報</returns>
        string SearchRaitenChip(string kaisyaCd, string tenpoCd, string searchType, string searchValue, string[] cameraCdList = null);

        /// <summary>
        /// 来店通知チップ非通知取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="HtSyaryoId">非通知車両ID</param>
        /// <returns>更新結果</returns>
        int HitutiCancelVisitChip(decimal RaitenTutiId, decimal HtSyaryoId);

        /// <summary>
        /// 顔画像チップの非通知設定処理
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>更新結果</returns>
        string FaceChipNonNotifySetting(decimal KaoTutiId);
    }
}
