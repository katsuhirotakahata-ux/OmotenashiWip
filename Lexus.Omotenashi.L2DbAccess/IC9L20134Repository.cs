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
    /// IC9L20134_お出迎え回答受信IFのデータアクセスクラス
    /// </summary>
    class IC9L20134Repository : BaseRepository, IIC9L20134Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20134Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// お出迎え担当スタッフ情報を更新
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <param name="welcomeDate">お出迎え応答日時</param>
        /// <param name="welcomeStaffCode">お出迎えスタッフコード</param>
        /// <param name="welcomeStaffName">お出迎えスタッフ名</param>
        /// <returns></returns>
        public int UpdateWelcomeStaffInfo(string notifyVisitId, string welcomeDate, string welcomeStaffCode, string welcomeStaffName)
        {
            int ret;
            try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        using (DbCommand command = this.Connection.CreateCommand())
                        {
                            command.Transaction = tx;

                            // SQL構築
                            StringBuilder sql = new StringBuilder();
                            sql.AppendLine("UPDATE TVWL201T ");
                            sql.AppendLine("   SET DT_WEL = :DT_WEL "); // TODO: 項目名未確定の為仮実装
                            sql.AppendLine("     , CD_WELST = :CD_WELST "); // TODO: 項目名未確定の為仮実装
                            sql.AppendLine("     , MJ_WELST = :MJ_WELST "); // TODO: 項目名未確定の為仮実装
                            sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                            sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                            sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                            sql.AppendLine(" WHERE CD_RTT = :CD_RTT ");

                            command.CommandText = sql.ToString();

                            // パラメータ構築
                            command.Add(":DT_WEL", welcomeDate);
                            command.Add(":CD_WELST", welcomeStaffCode);
                            command.Add(":MJ_WELST", welcomeStaffName);
                            command.Add(":CD_KSNSYA", this.UserId);
                            command.Add(":CD_KSNKINO", this.ProgramId);
                            command.Add(":CD_RTT", notifyVisitId);

                            ret = this.ExecuteNonQuery(command);
                        }

                        // コミット
                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }

            return ret;
        }
        #endregion
    }
}
