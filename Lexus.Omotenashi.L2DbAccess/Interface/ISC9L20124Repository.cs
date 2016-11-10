using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// SC9L20124_非通知追加確認画面のデータアクセスクラスInterface
    /// </summary>
    public interface ISC9L20124Repository
    {
        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <returns>来店通知情報</returns>
        DataTable GetNotifyVisitInfo(decimal notifyVisitId);

        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        DataTable GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 非通知情報の登録
        /// </summary>
        /// <param name="dto">TVWL208TテーブルDTO</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>処理結果</returns>
        int CreateNonNotificationInfo(TVWL228TDTO dto, decimal rttCd);

        /// <summary>
        /// 非通知車両IDを取得
        /// </summary>
        /// <returns>非通知車両ID</returns>
        decimal GetHtsyaryoCd();

        /// <summary>
        /// 非通知車両の登録情報重複チェックを行う
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="regNoRikusi">登録NO陸支名称</param>
        /// <param name="regNoSyasyu">登録NO車種コード</param>
        /// <param name="regNoGyotai">登録NO業態コード</param>
        /// <param name="regNoSeiri">登録NO整理番号</param>
        /// <returns>チェック結果</returns>
        bool GetNonNotificationInfo(string kaisyaCd, string tenpoCd, string regNoRikusi, string regNoSyasyu, string regNoGyotai, string regNoSeiri);
    }
}
