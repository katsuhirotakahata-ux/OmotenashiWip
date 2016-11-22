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
    /// SC9L20116_来店情報 受付詳細画面のデータアクセスクラス
    /// </summary>
    public interface ISC9L20116Repository
    {
        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <returns>来店通知情報</returns>
        DataTable GetNotifyVisitInfo(decimal notifyVisitId);

        /// <summary>
        /// 来店通知チップのステータスチェック
        /// </summary>
        /// <returns>true/false</returns>
        bool CheckNotifyVisitInfo(decimal notifyVisitId);

        /// <summary>
        /// 来店目的情報を更新する
        /// </summary>
        /// <returns>true/false</returns>
        void UpdateNotifyVisitInfo(decimal notifyVisitId, DateTime DtUketsike, string CdUkest, string CdUkesya);
    }
}
