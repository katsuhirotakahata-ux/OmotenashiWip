using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// 来店通知APIデータアクセスクラスのInterface
    /// </summary>
    public interface INotifyVisitRepository
    {
        /// <summary>
        /// 来店通知テーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        int InsertTVWL201T();

        /// <summary>
        /// 来店通知_車両テーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        int InsertTVWL202T();

        /// <summary>
        /// 来店通知_顧客テーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        int InsertTVWL203T();

        /// <summary>
        /// 来店通知_予定テーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        int InsertTVWL204T();

        /// <summary>
        /// 来店通知_eケアテーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        int InsertTVWL205T();
    }
}
