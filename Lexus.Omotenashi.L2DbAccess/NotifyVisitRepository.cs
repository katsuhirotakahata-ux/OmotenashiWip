using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// 来店通知APIデータアクセスクラスのInterface
    /// </summary>
    class NotifyVisitRepository : BaseRepository, INotifyVisitRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public NotifyVisitRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知テーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        public int InsertTVWL201T()
        {
            return 0;
        }

        /// <summary>
        /// 来店通知_車両テーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        public int InsertTVWL202T()
        {
            return 0;
        }

        /// <summary>
        /// 来店通知_顧客テーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        public int InsertTVWL203T()
        {
            return 0;
        }

        /// <summary>
        /// 来店通知_予定テーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        public int InsertTVWL204T()
        {
            return 0;
        }

        /// <summary>
        /// 来店通知_eケアテーブル作成処理
        /// </summary>
        /// <returns>処理結果</returns>
        public int InsertTVWL205T()
        {
            return 0;
        }

        #endregion
    }
}
