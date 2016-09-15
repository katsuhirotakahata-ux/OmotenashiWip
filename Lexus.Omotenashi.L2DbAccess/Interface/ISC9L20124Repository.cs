using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.L2DbAccess.Entity;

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
        /// <param name="entity">TVWL208TテーブルEntity</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>処理結果</returns>
        int CreateNonNotificationInfo(TVWL208TEntity entity, decimal rttCd);

        /// <summary>
        /// 非通知車両IDを取得
        /// </summary>
        /// <returns>非通知車両ID</returns>
        decimal GetHtsyaryoCd();
    }
}
