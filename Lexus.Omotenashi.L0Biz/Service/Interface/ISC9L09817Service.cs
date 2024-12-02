using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L09817_CSV出力ログ画面サービス
    /// </summary>
    public interface ISC9L09817Service
    {
        /// <summary>
        /// CSV出力ログリスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        /// <param name="cdSyuturyoku">出力ユーザー</param>
        /// <param name="kbBunrui">分類</param>
        /// <returns>CSV出力ログリスト</returns>
        List<SC9L09817CsvOutputLog> GetCsvOutputLogList(string cdKaisya, string cdTenpo, string ddSyuturyokuSt, string ddSyuturyokuEd, string cdSyuturyoku, string[] kbBunrui);
    }
}
