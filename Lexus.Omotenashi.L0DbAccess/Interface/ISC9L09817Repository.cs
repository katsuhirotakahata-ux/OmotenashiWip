using System.Collections.Generic;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L09817_CSVログ出力データアクセスのインターフェース
    /// </summary>
    public interface ISC9L09817Repository
    {
        #region 取得

        /// <summary>
        /// CSV出力ログを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        /// <param name="cdSyuturyoku">出力ユーザー</param>
        /// <param name="kbBunrui">分類</param>
        /// <returns>CSV出力ログリスト</returns>
        List<TVWL046TDTO> GetCsvOutputLog(string cdKaisya, string cdTenpo, string ddSyuturyokuSt, string ddSyuturyokuEd, string cdSyuturyoku, string[] kbBunrui);

        #endregion

        #region 更新

        #endregion

        #region 削除

        #endregion
    }
}
