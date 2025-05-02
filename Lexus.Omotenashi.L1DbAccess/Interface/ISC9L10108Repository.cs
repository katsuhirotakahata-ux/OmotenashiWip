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
    /// <summary>
    /// SC9L10108 来店グラフ画面のリポジトリインタフェースクラス
    /// </summary>
    public interface ISC9L10108Repository
    {
        /// <summary>
        /// グラフ用来店予定情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtStart">取得開始日時</param>
        /// <param name="dtEnd">取得終了日時</param>
        /// <returns>来店実績情報</returns>
        DataTable GetPlanDataForGraph(string cdKaisya, string cdTenpo, DateTime dtStart, DateTime dtEnd);

        /// <summary>
        /// グラフ用来店実績情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtStart">取得開始日時</param>
        /// <param name="dtEnd">取得終了日時</param>
        /// <returns>来店実績情報</returns>
        DataTable GetActualDataForGraph(string cdKaisya, string cdTenpo, DateTime dtStart, DateTime dtEnd);

        /// <summary>
        /// 来店実績CSV情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtStart">取得開始日付</param>
        /// <param name="dtEnd">取得終了日付</param>
        /// <returns>来店実績CSV情報</returns>
        DataTable GetActualCsvData(string cdKaisya, string cdTenpo, DateTime dtStart, DateTime dtEnd);

        /// <summary>
        /// 特記事項名称取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtStart">取得開始日時</param>
        /// <param name="dtEnd">取得終了日時</param>
        /// <returns>来店実績CSV情報</returns>
        List<string> GetTokkiJikoNameList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// SMBの単位(ストール表示区分)を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>SMBの単位(0:ストール単位 1:エンジニア単位)</returns>
        string GetSmbUnit(string cdKaisya, string cdTenpo);

        /// <summary>
        /// CSV出力ログ作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbBunrui">分類</param>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        /// <returns>件数</returns>
        void CreatCsvOutputLog(string cdKaisya, string cdTenpo, string kbBunrui, string ddSyuturyokuSt, string ddSyuturyokuEd);
    }
}
