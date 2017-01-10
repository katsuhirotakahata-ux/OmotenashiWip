using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20138_スタッフ連絡先管理画面サービスのInterface
    /// </summary>
    public interface ISC9L20138Service
    {
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        SC9L20138Model GetInitData(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 【共通処理】スタッフ連絡先情報エリア更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="name">氏名</param>
        /// <returns></returns>
        SC9L20138Model SearchDetail(string kaisyaCd, string tenpoCd, string name);

        /// <summary>
        /// スタッフマスタを更新する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainCd">社員コード</param>
        /// <param name="mjMail">ﾒｰﾙｱﾄﾞﾚｽ</param>
        /// <param name="cdPeasyain">ペア社員</param>
        /// <param name="cdYakusyoku">役職</param>
        /// <param name="kbKmailumu">休日メール送信有無区分</param>
        /// <returns>処理結果</returns>
        int UpdateStaffInfo(string kaisyaCd, string tenpoCd, string syainCd, string mjMail, string cdPeasyain, string cdYakusyoku, string kbKmailumu);
    }
}
