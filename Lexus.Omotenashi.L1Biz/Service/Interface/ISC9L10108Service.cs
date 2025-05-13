using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L1Biz.Models;

namespace Lexus.Omotenashi.L1Biz.Service.Interface
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のサービスインタフェースクラス
    /// </summary>
    public interface ISC9L10108Service
    {
        /// <summary>
        /// 表示対象時間を取得
        /// </summary>
        /// <returns></returns>
        /// <param name="model">モデル</param>
        void SetTmDisplayData(SC9L10108Model model);

        /// <summary>
        /// グラフのラベル情報を取得
        /// </summary>
        /// <returns></returns>
        /// <param name="model">モデル</param>
        void SetGraphLabelData(SC9L10108Model model);

        /// <summary>
        /// グラフ用来店予定情報を取得
        /// </summary>
        /// <param name="model">モデル</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="stDate">取得対象開始日時</param>
        /// <param name="edDate">取得対象終了日時</param>
        void GetPlanDataForGraph(SC9L10108Model model, string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate);

        /// <summary>
        /// グラフ用来店実績情報を取得
        /// </summary>
        /// <param name="model">モデル</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="stDate">取得対象開始日時</param>
        /// <param name="edDate">取得対象終了日時</param>
        void GetActualDataForGraph(SC9L10108Model model, string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate);

        /// <summary>
        /// 来店予定CSVデータを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="stDate">取得対象開始日時</param>
        /// <param name="edDate">取得対象終了日時</param>
        /// <returns>来店予定CSVデータ（文字列）</returns>
        string GetPlanCsvData(string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate);

        /// <summary>
        /// 来店実績CSVデータを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="stDate">取得対象開始日付</param>
        /// <param name="edDate">取得対象終了日付</param>
        /// <returns>来店実績CSVデータ（文字列）</returns>
        string GetActualCsvData(string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate);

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
