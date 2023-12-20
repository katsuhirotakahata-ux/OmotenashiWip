using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L2DbAccess.DTO;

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
        /// 予約候補件数取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtYoyaku">予約日</param>
        /// <param name="NoNoseiri">整理No</param>
        /// <returns>件数</returns>
        int GetYoyakuKohoCount(string cdKaisya, string cdTenpo, string dtYoyaku, string NoNoseiri);

        /// <summary>
        /// 予約の仮フラグ取得
        /// </summary>
        /// <param name="CdYoyaku">予約コード</param>
        /// <returns></returns>
        TVWL101TDTO CheckKbTempTVWL101T(decimal CdYoyaku);

        /// <summary>
        /// 来店目的情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的情報</returns>
        DataTable GetRaitenmokutekiList(string kaisyaCd, string tenpoCd);
        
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
        /// 複製先来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="userId">ユーザID</param>
        /// <returns>更新結果</returns>
        int DeleteCopyVisitChip(decimal RaitenTutiId, string userId);


        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="UketukeStatus">受付ｽﾃｰﾀｽ</param>
        /// <returns>更新結果</returns>
        int DeleteCancelVisitChip(decimal RaitenTutiId, string UketukeStatus);


        /// <summary>
        /// 入庫来店予約情報取得(来店通知IDから来店予約が紐づけられるとき)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtRaiten">来店日</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>入庫来店予約情報</returns>
        DataTable GetNyuukoRaitenYoyakuFromRaitenTuuti(string cdKaisya, string cdTenpo, string dtRaiten, decimal RaitenTutiId);

        /// <summary>
        /// 入庫来店予約情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <returns>入庫来店予約情報</returns>
        DataTable GetNyuukoRaitenYoyaku(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten);

        /// <summary>
        /// 来店通知を作成
        /// </summary>
        /// <param name="dto">設定情報</param>
        /// <param name="RaitenTutiId">出庫来店通知ID</param>
        /// <returns>作成件数</returns>
        int InsertRaitenTuuti(TVWL225TDTO dto, decimal RaitenTutiId);


        /// <summary>
        /// 来店通知ID更新
        /// </summary>
        /// <param name="Yoyakuid">予約ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新件数</returns>
        int UpdateRaitenTutiId(decimal Yoyakuid, decimal RaitenTutiId);


    }
}
