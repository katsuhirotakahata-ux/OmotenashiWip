using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    ///  SC9L20138_スタッフ連絡先管理画面のデータアクセスInterface
    /// </summary>
    public interface ISC9L20138Repository
    {
        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="name">氏名</param>
        /// <returns>スタッフ情報</returns>
        DataTable GetStaffInfoList(string kaisyaCd, string tenpoCd, string name);

        /// <summary>
        /// 役職リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>スタッフ情報</returns>
        DataTable GetYakuSyokuList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// ペアSCリストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>スタッフ情報</returns>
        DataTable GetPeaSyainList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 排他チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ</param>
        /// <returns>顔削除・非通知情報</returns>
        DataTable ExclusiveCheck(string kaisyaCd, string tenpoCd, string searchType, string id);

        /// <summary>
        /// 顔通知履歴を更新する
        /// </summary>
        /// <param name="CdKaotuti">顔通知ID</param>
        /// <param name="KbZyoutai">状態区分</param>
        /// <returns>処理結果</returns>
        int ResetDeleteFaceInfo(string CdKaotuti, string KbZyoutai);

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
