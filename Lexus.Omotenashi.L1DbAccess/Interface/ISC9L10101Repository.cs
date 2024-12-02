using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L1DbAccess.DTO;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface ISC9L10101Repository
    {
        /// <summary>
        /// 来店予定リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDtSt">予約年月日開始</param>
        /// <param name="yoyakuTmSt">予約時間開始</param>
        /// <param name="yoyakuDtEd">予約年月日終了</param>
        /// <param name="yoyakuTmEd">予約時間終了</param>
        /// <param name="displayMode">画面表示モード</param>
        /// <param name="searchFlag">検索用のフラグ 1：名前, 2：車番</param>
        /// <param name="searchText">検索内容</param>
        /// <param name="searchTextKn">検索内容カナ</param>
        /// <param name="csvFlg">CSVフラグ</param>
        /// <returns>来店予定リスト</returns>
        List<SC9L10101DTO> GetReservationList(string kaisyaCd, string tenpoCd,
            string yoyakuDtSt, string yoyakuTmSt, string yoyakuDtEd, string yoyakuTmEd, string displayMode, string searchFlag, string searchText, string searchTextKn, string csvFlg);
        List<SC9L10101DTO> GetReservationListForGraph(string kaisyaCd, string tenpoCd, string yoyskuDt);
        SC9L10101DTO GetReservationList(string yoyakuCd);
        List<FilterDTO> GetStatusFilter(string kaisyaCd, string tenpoCd);
        List<FilterDTO> GetMokutekiFilter(string kaisyaCd, string tenpoCd);
        List<FilterDTO> GetKatudoFilter(string kaisyaCd, string tenpoCd);
        List<FilterDTO> GetTantoFilter(string kaisyaCd, string tenpoCd, string scCode);
        List<FilterDTO> GetServiceFilter(string kaisyaCd, string tenpoCd);
        int DeleteTVWL011T(string kaisyaCd, decimal vclCd, decimal cstmrCd);
        int DeleteTVWL013T(decimal vclCd, decimal cstmrCd);
        int DeleteTVWL010T(string kaisyaCd, decimal cstmrCd);
        int DeleteTVWL014T(string yoyakuCd);
        int DeleteTVWL101T(string yoyakuCd);
        string GetLatestUpdateDate(string kaisyaCd, string tenpoCd, string yoyakuDt);
        string GetServiceKb(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 予約の復元
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="befStatusCd">変更前ステータス</param>
        /// <param name="aftStatusCd">変更後ステータス</param>
        /// <returns>処理結果</returns>
        int UpdateReservStatus(string yoyakuCd, string befStatusCd, string aftStatusCd);

        /// <summary>
        /// 登録元区分を取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>登録元区分</returns>
        string GetKbTorokmot(string cdYoyaku);

        /// <summary>
        /// CSV出力ログ作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbBunrui">分類</param>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        /// <returns>件数</returns>
        int CreatCsvOutputLog(string cdKaisya, string cdTenpo, string kbBunrui, string ddSyuturyokuSt, string ddSyuturyokuEd);
    }
}
