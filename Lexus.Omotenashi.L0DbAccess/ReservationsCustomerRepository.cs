using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.Common.Constant;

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
        /// 来店通知と関連付けられている予約件数を取得する
        /// </summary>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>関連付けられている予約件数</returns>
        public decimal GetConnectedCount(string yoyakuDt, decimal vclCd, decimal cstmrCd, decimal rttCd)
        {
            string sql =
                "SELECT COUNT(CD_YOYAKU) "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND DT_YOYAKU = :DT_YOYAKU "
              + "  AND CD_VCL = :CD_VCL "
              + "  AND CD_CSTMR = :CD_CSTMR "
              + "  AND CD_RTT = :CD_RTT "
              + "  AND (KB_DELETE IS NULL OR KB_DELETE = '0') ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_YOYAKU", yoyakuDt);
            command.Add(":CD_VCL", vclCd);
            command.Add(":CD_CSTMR", cstmrCd);
            command.Add(":CD_RTT", rttCd);

            var dt = new DataTable();
            this.Fill(dt, command);

            return Convert.ToDecimal(dt.Rows[0][0]);
        }

        /// <summary>
        /// 来店完了時にステータスを来店中に更新する
        /// </summary>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public void UpdateVisit(string yoyakuDt, decimal vclCd, decimal cstmrCd, decimal rttCd, string kaisyaCd, string tenpoCd)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" UPDATE TVWL101T ");
            sql.AppendLine("    SET CD_STATUS = '02' ");
            sql.AppendLine("      , CD_RTT = :CD_RTT1 ");
            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
            sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND DT_YOYAKU = :DT_YOYAKU ");
            sql.AppendLine("    AND CD_VCL = :CD_VCL ");
            sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR ");
            sql.AppendLine("    AND (CD_RTT IS NULL ");
            sql.AppendLine("     OR CD_RTT = :CD_RTT2) ");
            sql.AppendLine("    AND (CD_STATUS = '01' ");
            sql.AppendLine("     OR CD_STATUS IS NULL) ");
            sql.AppendLine("    AND (KB_DELETE IS NULL ");
            sql.AppendLine("     OR KB_DELETE = '0') ");
            sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT1", rttCd);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":DT_YOYAKU", yoyakuDt);
            command.Add(":CD_VCL", vclCd);
            command.Add(":CD_CSTMR", cstmrCd);
            command.Add(":CD_RTT2", rttCd);
            command.Add(":CD_KAISYA", kaisyaCd ?? string.Empty);
            command.Add(":CD_TENPO", tenpoCd ?? string.Empty);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店完了時にステータスを来店中に更新する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void UpdateVisit(decimal yoyakuCd, decimal rttCd)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" UPDATE TVWL101T ");
            sql.AppendLine("    SET CD_STATUS = '02' ");
            sql.AppendLine("      , CD_RTT = :CD_RTT ");
            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
            sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND CD_YOYAKU = :CD_YOYAKU ");
            sql.AppendLine("    AND (CD_STATUS = '01' ");
            sql.AppendLine("     OR CD_STATUS IS NULL) ");
            sql.AppendLine("    AND (KB_DELETE IS NULL ");
            sql.AppendLine("     OR KB_DELETE = '0') ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", rttCd);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_YOYAKU", yoyakuCd);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店キャンセル時にステータスを来店予定にし
        /// 来店通知IDをnullに更新する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        public void UpdateVisitCancel(decimal yoyakuCd)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" UPDATE TVWL101T ");
            sql.AppendLine("    SET CD_STATUS = '01' ");
            sql.AppendLine("      , CD_RTT = NULL ");
            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
            sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND CD_YOYAKU = :CD_YOYAKU ");
            sql.AppendLine("    AND CD_STATUS = '02' ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_YOYAKU", yoyakuCd);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 退店時にステータスを退店済に更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void UpdateLeave(decimal rttCd)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" UPDATE TVWL101T ");
            sql.AppendLine("    SET CD_STATUS = '03' ");
            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
            sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND CD_RTT = :CD_RTT ");
            sql.AppendLine("    AND CD_STATUS <> :CD_STATUS ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_RTT", rttCd);
            command.Add(":CD_STATUS", L1Constant.TVWL101TConst.CD_STATUS.Leaving);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 退店キャンセル時にステータスを来店中に更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void UpdateLeaveCancel(decimal rttCd)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" UPDATE TVWL101T ");
            sql.AppendLine("    SET CD_STATUS = '02' ");
            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
            sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND CD_RTT = :CD_RTT ");
            sql.AppendLine("    AND CD_STATUS = '03' ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_RTT", rttCd);

            this.ExecuteNonQuery(command);
        }
        #endregion
    }
}
