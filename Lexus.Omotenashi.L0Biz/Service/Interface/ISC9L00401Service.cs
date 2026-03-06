using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L00401_画面遷移メニューサービス
    /// </summary>
    public interface ISC9L00401Service
    {
        /// <summary>
        /// メニュー情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>メニュー情報リスト</returns>
        List<SC9L00401MenuInformation> GetMenuInformationList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 外部メニュー情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>外部サイトメニュー追加情報リスト</returns>
        List<SC9L00401ExternalMenuInformation> GetExternalMenuInformationList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 未読のお知らせ件数を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        int GetNoticeCountService(string cdKaisya, string cdSyain);
    }
}
