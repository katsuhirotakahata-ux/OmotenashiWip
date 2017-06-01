using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class TransferOfRepository : BaseRepository, ITransferOfRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public TransferOfRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 申し送りリストを取得します
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="ddTutied">通知終了日</param>
        /// <param name="taitenFlg">退店フラグ</param>
        /// <param name="cdRtuke">完了来店受付ID</param>
        /// <returns>申し送りリスト</returns>
        public List<TransferOfDTO> GetTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string ddTutied, string taitenFlg, decimal cdRtuke = 0)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand command = this.Connection.CreateCommand();

            sql.AppendLine("SELECT CD_MSOKLIST");
            sql.AppendLine("     , MJ_VALUE");
            sql.AppendLine("     , KB_TUTI");
            sql.AppendLine("     , DD_TUTIED");
            sql.AppendLine("     , CD_STATUS");
            sql.AppendLine("     , DT_SAKUSEI");
            sql.AppendLine("     , CD_RTUKE");
            sql.AppendLine("     , CD_MOUSI");
            sql.AppendLine("  FROM TVWL022T");
            sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("   AND CD_CSTMR = :CD_CSTMR");
            sql.AppendLine("   AND CD_VCL = :CD_VCL");
            if (taitenFlg != "1")
            {
                // 退店していなければ、有効のみ表示（退店してたらすべて表示）
                sql.AppendLine("   AND CD_STATUS = :CD_STATUS");
                command.Add(":CD_STATUS", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);
            }
            sql.AppendLine("   AND (");
            sql.AppendLine("          ((KB_TUTI = :KB_THIS_TIME OR KB_TUTI = :KB_EVERY_TIME) AND CD_STATUS = :CD_STATUS)");
            sql.AppendLine("       OR (KB_TUTI = :KB_PERIOD_DESIGNATION AND (DD_TUTIED IS NULL OR DD_TUTIED >= :DD_TUTIED))");

            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":KB_THIS_TIME", L0Constant.TVWL022TConst.KB_TUTI.OnlyThisTime);
            command.Add(":KB_EVERY_TIME", L0Constant.TVWL022TConst.KB_TUTI.EveryTime);
            command.Add(":CD_STATUS", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);
            command.Add(":KB_PERIOD_DESIGNATION", L0Constant.TVWL022TConst.KB_TUTI.PeriodDesignation);
            command.Add(":DD_TUTIED", ddTutied);

            if (cdRtuke != 0)
            {
                sql.AppendLine("       OR CD_RTUKE = :CD_RTUKE");
                command.Add(":CD_RTUKE", cdRtuke);
            }

            sql.AppendLine(")");
            sql.AppendLine(" ORDER BY CD_MSOKLIST");

            command.CommandText = sql.ToString();
            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<TransferOfDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 申し送りリストを作成します
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="mjValue">内容</param>
        /// <param name="kbTuti">通知区分</param>
        /// <param name="ddTutied">通知終了日</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdStatus">ステータス</param>
        public void CreateTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string mjValue, string kbTuti, string ddTutied, string cdMousi, decimal cdRtt, string cdStatus)
        {
            string sql =
                "INSERT INTO TVWL022T( "
              + "       CD_MSOKLIST "
              + "     , CD_KAISYA "
              + "     , CD_TENPO "
              + "     , CD_CSTMR "
              + "     , CD_VCL "
              + "     , MJ_VALUE "
              + "     , KB_TUTI "
              + "     , DD_TUTIED "
              + "     , CD_STATUS "
              + "     , CD_RTUKE "
              + "     , DT_SAKUSEI "
              + "     , DT_KOSIN "
              + "     , CD_SKSISYA "
              + "     , CD_KSNSYA "
              + "     , CD_SKSIKINO "
              + "     , CD_KSNKINO "
              + "     , CD_MOUSI "
              + ") "
              + "VALUES ( "
              + "       TVWL022S.NEXTVAL "
              + "     , :CD_KAISYA "
              + "     , :CD_TENPO "
              + "     , :CD_CSTMR "
              + "     , :CD_VCL "
              + "     , :MJ_VALUE "
              + "     , :KB_TUTI "
              + "     , :DD_TUTIED "
              + "     , :CD_STATUS "
              + "     , :CD_RTUKE "
              + "     , SYSDATE "
              + "     , SYSDATE "
              + "     , :CD_SKSISYA "
              + "     , :CD_KSNSYA "
              + "     , :CD_SKSIKINO "
              + "     , :CD_KSNKINO ";
              if (string.IsNullOrEmpty(cdMousi))
            {
                sql = sql + " , null) ";
            }
            else
            {
                sql = sql + " , :CD_MOUSI) ";
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":MJ_VALUE", mjValue);
            command.Add(":KB_TUTI", kbTuti);
            command.Add(":DD_TUTIED", ddTutied ?? string.Empty);
            command.Add(":CD_STATUS", cdStatus);
            command.Add(":CD_RTUKE", cdRtt == 0 ? DBNull.Value : (object)cdRtt);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            if (!string.IsNullOrEmpty(cdMousi))
            {
                command.Add(":CD_MOUSI", cdMousi);
            }

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 申し送りリストを更新します
        /// </summary>
        /// <param name="kbTuti">通知区分</param>
        /// <param name="ddTutied">通知終了日</param>
        /// <param name="cdRtuke">完了来店受付ID</param>
        /// <param name="cdMsoklist">申し送りリストID</param>
        public void UpdateTransferOfList(string kbTuti, string ddTutied, decimal cdRtuke, decimal cdMsoklist)
        {
            string sql =
                "UPDATE TVWL022T "
              + "   SET KB_TUTI = :KB_TUTI "
              + "     , DD_TUTIED = :DD_TUTIED "
              + "     , CD_RTUKE = :CD_RTUKE "
              + "     , DT_KOSIN = SYSDATE "
              + "     , CD_KSNSYA = :CD_KSNSYA "
              + "     , CD_KSNKINO = :CD_KSNKINO "
              + " WHERE CD_MSOKLIST = :CD_MSOKLIST ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":KB_TUTI", kbTuti);
            command.Add(":DD_TUTIED", ddTutied ?? string.Empty);
            if (cdRtuke == 0)
            {
                command.Add(":CD_RTUKE", string.Empty);
            }
            else
            {
                command.Add(":CD_RTUKE", cdRtuke);
            }
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_MSOKLIST", cdMsoklist);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 申し送りリストを削除します
        /// </summary>
        /// <param name="cdMsoklist">申し送りリストID</param>
        public void DeleteTransferOfList(decimal cdMsoklist)
        {
            string sql =
                "DELETE "
              + "  FROM TVWL022T "
              + " WHERE CD_MSOKLIST = :CD_MSOKLIST ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_MSOKLIST", cdMsoklist);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 退店日時を取得します
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>退店日時</returns>
        public DateTime GetLeaveDate(decimal cdRtt)
        {
            String sql =
                "SELECT DT_TAITEN "
              + "FROM TVWL225T "
              + "WHERE CD_RTT = :CD_RTT "
              + "AND DT_TAITEN IS NOT NULL ";

            DbCommand command = this.Connection.CreateCommand();
            command.Add(":CD_RTT", cdRtt);

            command.CommandText = sql;

            var dt = new DataTable();
            this.Fill(dt, command);

            DateTime date = DateTime.MinValue;
            if (dt.Rows.Count == 1)
            {
                DateTime.TryParse(dt.Rows[0][0].ToString(), out date);
            }
            return date;
        }
    }
}
