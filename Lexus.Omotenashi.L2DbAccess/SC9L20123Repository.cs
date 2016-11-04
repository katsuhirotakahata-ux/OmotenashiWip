using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// SC9L20123_顧客車両情報検索のデータアクセスクラス
    /// </summary>
    class SC9L20123Repository : BaseRepository, ISC9L20123Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20123Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顧客車両情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetCarAndCostomerInfoList(string kaisyaCd, string tenpoCd, string tuutiDt)
        {
            DataTable dt = new DataTable();
            
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("  *");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL225T");
                sql.AppendLine("WHERE");
                sql.AppendLine("  CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  and CD_TENPO = :CD_TENPO");
                sql.AppendLine("ORDER BY");
                sql.AppendLine("  CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        #endregion
    }
}
