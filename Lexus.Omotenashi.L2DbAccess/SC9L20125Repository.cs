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
    /// SC9L20124_非通知設定管理画面のデータアクセスクラス
    /// </summary>
    class SC9L20125Repository : BaseRepository, ISC9L20125Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20125Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        public DataTable GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_KAISYA");
                sql.AppendLine("     , CD_TENPO");
                sql.AppendLine("     , CD_HTSYUBETU");
                sql.AppendLine("     , MJ_HTNM");
                sql.AppendLine("     , DT_SAKUSEI");
                sql.AppendLine("     , DT_KOSIN");
                sql.AppendLine("     , CD_SKSISYA");
                sql.AppendLine("     , CD_KSNSYA");
                sql.AppendLine("     , CD_SKSIKINO");
                sql.AppendLine("     , CD_KSNKINO");
                sql.AppendLine("  FROM TVWL202M");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 非通知対象車両リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="memo">メモ</param>
        /// <param name="regNumber">車両登録No</param>
        /// <returns>非通知対象車両リスト</returns>
        public DataTable GetNonNotifyVclList(string kaisyaCd, string tenpoCd, string nonNotifyType, string memo, string regNumber)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_HTSYARYO ");
                sql.AppendLine("     , CD_KAISYA ");
                sql.AppendLine("     , CD_TENPO ");
                sql.AppendLine("     , KJ_RIKUSIM ");
                sql.AppendLine("     , KB_NOSYASYU ");
                sql.AppendLine("     , CD_NOGYOTAI ");
                sql.AppendLine("     , NO_NOSEIRI ");
                sql.AppendLine("     , CD_HTSYUBETU ");
                sql.AppendLine("     , MJ_HTMEMO ");
                sql.AppendLine("     , DT_HTTR ");
                sql.AppendLine("     , KJ_HTTRMEI ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine("  FROM TVWL208T ");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO ");

                if (!string.IsNullOrEmpty(nonNotifyType))
                {
                    sql.AppendLine("   AND CD_HTSYUBETU = :CD_HTSYUBETU ");
                    command.Add(":CD_HTSYUBETU", nonNotifyType);
                }

                if (!string.IsNullOrEmpty(memo))
                {
                    sql.AppendLine("   AND MJ_HTMEMO LIKE '%' || :MJ_HTMEMO || '%' ");
                    command.Add(":MJ_HTMEMO", memo);
                }

                if (!string.IsNullOrEmpty(regNumber))
                {
                    sql.AppendLine("   AND (KJ_RIKUSIM || KB_NOSYASYU || CD_NOGYOTAI || NO_NOSEIRI) LIKE '%' || :REGNUM || '%' ");
                    command.Add(":REGNUM", regNumber);
                }

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 非通知対象車両情報を削除
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        public int DeleteNonNotifyInfo(decimal htsyaryoCd)
        {
            int ret;

            try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand command = this.Connection.CreateCommand();

                        command.Transaction = tx;

                        // SQL構築
                        StringBuilder sql = new StringBuilder();
                        sql.AppendLine("DELETE ");
                        sql.AppendLine("  FROM TVWL208T ");
                        sql.AppendLine(" WHERE CD_HTSYARYO = :CD_HTSYARYO ");

                        command.CommandText = sql.ToString();

                        // パラメータ構築
                        command.Add(":CD_HTSYARYO", htsyaryoCd);

                        ret = this.ExecuteNonQuery(command);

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
