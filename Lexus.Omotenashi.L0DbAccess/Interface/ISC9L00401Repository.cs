using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L00401_画面遷移メニューのデータアクセスインターフェース
    /// </summary>
    public interface ISC9L00401Repository
    {
        /// <summary>
        /// メニューマスタよりメニュー情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>メニュー情報リスト</returns>
        DataTable GetMenuInfoList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// メニューマスタとシステムマスタよりサイトURLを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>外部サイトメニュー追加情報リスト</returns>
        DataTable GetExternalMenuInformationList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 未読のお知らせ件数を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        int GetNoticeCount(string cdKaisya, string cdSyain);
    }
}
