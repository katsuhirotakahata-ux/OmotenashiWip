using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class ReservationsCustomerRepository : BaseRepository, IReservationsCustomerRepository
    {
        #region コンストラクタ
        public ReservationsCustomerRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion


        #region メソッド
        /// <summary>
        /// 来店完了時にステータスを来店中に更新する
        /// </summary>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public int UpdateVisit(string yoyakuDt, decimal vclCd, decimal cstmrCd, decimal rttCd)
        {
            int ret = 0;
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

                            StringBuilder sql = new StringBuilder();
                            sql.AppendLine(" UPDATE TVWL101T ");
                            sql.AppendLine("    SET CD_STATUS = '02' ");
                            sql.AppendLine("      , CD_RTT = :CD_RTT ");
                            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                            sql.AppendLine("  WHERE DT_YOYAKU = :DT_YOYAKU ");
                            sql.AppendLine("    AND CD_VCL = :CD_VCL ");
                            sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR ");
                            sql.AppendLine("    AND (CD_RTT IS NULL ");
                            sql.AppendLine("     OR CD_RTT = :CD_RTT) ");

                            command.CommandText = sql.ToString();

                            // パラメータ構築
                            command.Parameters.Clear();

                            command.Add(":DT_YOYAKU", yoyakuDt);
                            command.Add(":CD_VCL", vclCd);
                            command.Add(":CD_CSTMR", cstmrCd);
                            command.Add(":CD_RTT", rttCd);
                            command.Add(":CD_KSNSYA", this.UserId);
                            command.Add(":CD_KSNKINO", this.ProgramId);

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

        /// <summary>
        /// 来店完了時にステータスを来店中に更新する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public int UpdateVisit(decimal yoyakuCd, decimal rttCd)
        {
            int ret = 0;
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

                            StringBuilder sql = new StringBuilder();
                            sql.AppendLine(" UPDATE TVWL101T ");
                            sql.AppendLine("    SET CD_STATUS = '02' ");
                            sql.AppendLine("      , CD_RTT = :CD_RTT ");
                            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                            sql.AppendLine("  WHERE CD_YOYAKU = :CD_YOYAKU ");

                            command.CommandText = sql.ToString();

                            // パラメータ構築
                            command.Parameters.Clear();

                            command.Add(":CD_YOYAKU", yoyakuCd);
                            command.Add(":CD_RTT", rttCd);
                            command.Add(":CD_KSNSYA", this.UserId);
                            command.Add(":CD_KSNKINO", this.ProgramId);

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

        /// <summary>
        /// 退店時にステータスを退店済に更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public int UpdateLeave(decimal rttCd)
        {
            int ret = 0;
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

                            StringBuilder sql = new StringBuilder();
                            sql.AppendLine(" UPDATE TVWL101T ");
                            sql.AppendLine("    SET CD_STATUS = '03' ");
                            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                            sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");

                            command.CommandText = sql.ToString();

                            // パラメータ構築
                            command.Parameters.Clear();

                            command.Add(":CD_RTT", rttCd);
                            command.Add(":CD_KSNSYA", this.UserId);
                            command.Add(":CD_KSNKINO", this.ProgramId);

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

        /// <summary>
        /// 退店キャンセル時にステータスを来店中に更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public int UpdateLeaveCancel(decimal rttCd)
        {
            int ret = 0;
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

                            StringBuilder sql = new StringBuilder();
                            sql.AppendLine(" UPDATE TVWL101T ");
                            sql.AppendLine("    SET CD_STATUS = '02' ");
                            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                            sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");

                            command.CommandText = sql.ToString();

                            // パラメータ構築
                            command.Parameters.Clear();

                            command.Add(":CD_RTT", rttCd);
                            command.Add(":CD_KSNSYA", this.UserId);
                            command.Add(":CD_KSNKINO", this.ProgramId);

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
