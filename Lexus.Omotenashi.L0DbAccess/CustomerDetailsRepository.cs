using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class CustomerDetailsRepository : BaseRepository, ICustomerDetailsRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public CustomerDetailsRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 指定された会社コード、店舗コードの担当者リストを取得します。
        /// 店舗コードが未指定の場合は、全店舗の担当者リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>担当者リスト</returns>
        public List<StaffDTO> GetStaffList(string cdKaisya, string cdTenpo)
        {
            string sql =
                "SELECT CD_KAISYA, CD_SYAIN, KJ_SYAINMEI, CD_SYOZOTEN "
              + "FROM TBV0214M@ai21j "
              + "WHERE CD_KAISYA = :CD_KAISYA "
              + "  AND (DD_TAISYOKU IS NULL OR DD_TAISYOKU > SYSDATE) ";
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                sql = sql
                  + "AND ((CD_SYOZOTEN = :CD_TENPO1 AND (DD_IDO IS NULL OR DD_IDO <= SYSDATE))"
                  + "  OR (MJ_KYSYZTNP = :CD_TENPO2 AND DD_IDO > SYSDATE)) ";
            }
            sql = sql + "ORDER BY CD_SYAIN ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                command.Add(":CD_TENPO1", cdTenpo.PadRight(3));
                command.Add(":CD_TENPO2", cdTenpo.PadRight(3));
            }

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<StaffDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }


        /// <summary>
        /// ToDoリストを取得します。
        /// </summary>
        /// <param name="cdTodoId">ToDoリストID</param>
        /// <returns>ToDoリスト</returns>
        public List<TodoDTO> GetTodoList(decimal cdTodoId)
        {
            string sql =
                "SELECT CD_TODOID, CD_KOTEI, CD_RNBAN, MJ_NAIYO, MJ_TUTI, CD_SYAIN, "
              + "DT_SAKUSEI, DT_KOSIN, CD_SKSISYA, CD_KSNSYA, CD_SKSIKINO, CD_KSNKINO "
              + "FROM TVWL014T "
              + "WHERE CD_TODOID = :CD_TODOID "
              + "ORDER BY CD_KOTEI, CD_RNBAN ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_TODOID", cdTodoId);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<TodoDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// ToDoリストIDを採番して取得します。
        /// </summary>
        /// <returns>ToDoリストID</returns>
        public decimal GetTodoId()
        {
            string sql = "SELECT SEQ_CD_TODOID.NEXTVAL AS CD_TODOID FROM DUAL ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;

            var dt = new DataTable();
            this.Fill(dt, command);

            return dt.Rows[0].Field<decimal>(0);
        }

        /// <summary>
        /// ToDoリストを削除します。
        /// </summary>
        /// <param name="cdTodoId">ToDoリストID</param>
        public void DeleteTodoList(decimal cdTodoId)
        {
            string sql = "DELETE TVWL014T WHERE CD_TODOID = :CD_TODOID ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_TODOID", cdTodoId);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 指定された連番より大きいToDoリストを削除します。
        /// </summary>
        /// <param name="cdTdodId"></param>
        /// <param name="cdKotei"></param>
        /// <param name="cdRnban"></param>
        public void DeleteUnnecessaryTodoList(decimal cdTodoId, string cdKotei, string cdRnban)
        {
            string sql =
                "DELETE TVWL014T " 
              + "WHERE CD_TODOID = :CD_TODOID "
              + "  AND CD_KOTEI = :CD_KOTEI "
              + "  AND CD_RNBAN > :CD_RNBAN ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_TODOID", cdTodoId);
            command.Add(":CD_KOTEI", cdKotei);
            command.Add(":CD_RNBAN", cdRnban);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// ToDoリストを更新します。
        /// </summary>
        /// <param name="todo">ToDoリスト</param>
        public void UpdateTodoList(TodoDTO todo)
        {
            string sql =
                "MERGE INTO TVWL014T "
              + "USING ( SELECT "
              + "  :CD_TODOID CD_TODOID, "
              + "  :CD_KOTEI CD_KOTEI, "
              + "  :CD_RNBAN CD_RNBAN, "
              + "  :MJ_NAIYO MJ_NAIYO, "
              + "  :MJ_TUTI MJ_TUTI, "
              + "  :CD_SYAIN CD_SYAIN, "
              + "  :CD_SYA CD_SYA, "
              + "  :CD_KINO CD_KINO "
              + "FROM DUAL) t "
              + "ON ( TVWL014T.CD_TODOID = t.CD_TODOID "
              + " AND TVWL014T.CD_KOTEI = t.CD_KOTEI "
              + " AND TVWL014T.CD_RNBAN = t.CD_RNBAN ) "
              + "WHEN MATCHED THEN "
              + "UPDATE SET "
              + "  MJ_NAIYO = t.MJ_NAIYO, "
              + "  MJ_TUTI = t.MJ_TUTI, "
              + "  CD_SYAIN = t.CD_SYAIN, "
              + "  DT_KOSIN = SYSDATE, "
              + "  CD_KSNSYA = t.CD_SYA, "
              + "  CD_KSNKINO = t.CD_KINO "
              + "WHEN NOT MATCHED THEN "
              + "INSERT ( "
              + "  CD_TODOID, "
              + "  CD_KOTEI, "
              + "  CD_RNBAN, "
              + "  MJ_NAIYO, "
              + "  MJ_TUTI, "
              + "  CD_SYAIN, "
              + "  DT_SAKUSEI, "
              + "  CD_SKSISYA, "
              + "  CD_SKSIKINO "
              + ") VALUES ( "
              + "  t.CD_TODOID, "
              + "  t.CD_KOTEI, "
              + "  t.CD_RNBAN, "
              + "  t.MJ_NAIYO, "
              + "  t.MJ_TUTI, "
              + "  t.CD_SYAIN, "
              + "  SYSDATE, "
              + "  t.CD_SYA, "
              + "  t.CD_KINO "
              + ") ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_TODOID", todo.CdTodoid);
            command.Add(":CD_KOTEI", todo.CdKotei);
            command.Add(":CD_RNBAN", todo.CdRnban);
            command.Add(":MJ_NAIYO", todo.MjNaiyo);
            command.Add(":MJ_TUTI", todo.MjTuti);
            command.Add(":CD_SYAIN", todo.CdSyain);
            command.Add(":CD_SYA", this.UserId);
            command.Add(":CD_KINO", this.ProgramId);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店予定リストのToDoリストIDを更新します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdTodoId">ToDoリストID</param>
        public void UpdateReservationListTodoId(decimal cdYoyaku, decimal? cdTodoId)
        {
            string sql =
                "UPDATE TVWL101T SET "
              + " CD_TODOID = :CD_TODOID, "
              + " DT_KOSIN = SYSDATE, "
              + " CD_KSNSYA = :CD_KSNSYA, "
              + " CD_KSNKINO = :CD_KSNKINO "
              + " WHERE CD_YOYAKU = :CD_YOYAKU ";
            if (cdTodoId.HasValue)
            {
                sql = sql + "AND (CD_TODOID IS NULL OR CD_TODOID <> :CD_TODOID2)";
            }
            else
            {
                sql = sql + "AND CD_TODOID IS NOT NULL ";
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_TODOID", cdTodoId.HasValue ? (object)cdTodoId : DBNull.Value);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_YOYAKU", cdYoyaku);
            if (cdTodoId.HasValue)
            {
                command.Add(":CD_TODOID2", cdTodoId);
            }

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知のToDoリストIDを更新します。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdTodoId">ToDoリストID</param>
        public void UpdateRaitenTsuchiListTodoId(decimal cdRtt, decimal? cdTodoId)
        {
            string sql =
                "UPDATE TVWL225T SET "
              + " CD_TODOID = :CD_TODOID, "
              + " DT_KOSIN = SYSDATE, "
              + " CD_KSNSYA = :CD_KSNSYA, "
              + " CD_KSNKINO = :CD_KSNKINO "
              + " WHERE CD_RTT = :CD_RTT ";
            if (cdTodoId.HasValue)
            {
                sql = sql + "AND (CD_TODOID IS NULL OR CD_TODOID <> :CD_TODOID2)";
            }
            else
            {
                sql = sql + "AND CD_TODOID IS NOT NULL ";
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_TODOID", cdTodoId.HasValue ? (object)cdTodoId : DBNull.Value);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_RTT", cdRtt);
            if (cdTodoId.HasValue)
            {
                command.Add(":CD_TODOID2", cdTodoId);
            }

            this.ExecuteNonQuery(command);
        }
    }
}
