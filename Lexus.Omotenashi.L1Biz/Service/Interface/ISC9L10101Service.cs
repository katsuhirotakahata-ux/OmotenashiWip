using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1DbAccess.DTO;

namespace Lexus.Omotenashi.L1Biz.Service.Interface
{
    public interface ISC9L10101Service
    {
        SC9L10101Model GetReservationData(string kaisyaCd, string tenpoCd, string yoyskuDt, string displayMode, string searchFlag, string searchText);
        GraphModel GetGraphData(string kaisyaCd, string tenpoCd, string yoyskuDt);
        void DeleteVclAndCstmr(string kaisyaCd, decimal vclCd, decimal cstmrCd);
        int DeleteReservation(string kaisyaCd, string tenpoCd, string yoyakuCd);
        string GetLatestUpdateDate(string kaisyaCd, string tenpoCd, string yoyakuDt);

        /// <summary>
        /// 来店予定リストをCSVで取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDtSt">予約年月日開始</param>
        /// <param name="yoyakuTmSt">予約時刻開始</param>
        /// <param name="yoyakuDtEd">予約年月日終了</param>
        /// <param name="yoyakuTmEd">予約時刻終了</param>
        /// <param name="displayMode">画面表示モード 2：名前車番検索の場合, 1：以外の場合</param>
        /// <param name="searchFlag">検索用のフラグ 1：名前, 2：車番</param>
        /// <param name="searchText">検索内容</param>
        /// <returns>CSV文字列</returns>
        string GetCsv(string kaisyaCd, string tenpoCd, string yoyakuDtSt, string yoyakuTmSt, string yoyakuDtEd, string yoyakuTmEd, string displayMode, string searchFlag, string searchText);

        /// <summary>
        /// 予約の復元処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        int DeleteCancelReservation(string kaisyaCd, string tenpoCd, string yoyakuCd);

        /// <summary>
        /// 登録元区分を取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>登録元区分</returns>
        string GetKbTorokmot(string cdYoyaku);

        /// <summary>
        /// CSV出力ログを作成する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbBunrui">分類</param>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        void CreatCsvOutputLog(string cdKaisya, string cdTenpo, string kbBunrui, string ddSyuturyokuSt, string ddSyuturyokuEd);
    }
}
