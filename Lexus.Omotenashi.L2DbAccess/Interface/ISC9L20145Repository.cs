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
    ///  SC9L20145_非通知設定管理(顔認証)画面のデータアクセスInterface
    /// </summary>
    public interface ISC9L20145Repository
    {
        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ</param>
        /// <returns>顔削除・非通知情報</returns>
        DataTable GetNonNotificationInfoList(string kaisyaCd, string tenpoCd, string searchType);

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
        /// 顔通知履歴を更新する
        /// </summary>
        /// <param name="CdKaotuti">顔通知ID</param>
        /// <returns>処理結果</returns>
        int ResetNonNotifFaceInfo(string CdKaotuti);

        /// <summary>
        /// 顔認証非通知設定を削除する
        /// </summary>
        /// <param name="KaoTouHttId">非顔認証非通知ID</param>
        /// <returns>処理結果</returns>
        int DeleteNonNotifFaceInfo(string KaoTouHttId);

        /// <summary>
        /// おもてなし顧客を取得
        /// </summary>
        /// <param name="CdKaotouroku">顔登録ID</param>
        /// <returns>おもてなし顧客情報</returns>
        DataTable GetOmotenashiKokyaku(decimal CdKaotouroku);
    }
}
