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
        /// <param name="context"></param>
        public CustomerDetailsRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 続柄コード：本人
        /// </summary>
        private const string ZOKUGARA_HONNIN = "10";

        /// <summary>
        /// おもてなし_顧客基本を取得します。
        /// ※ 更新時に全データをAPIに渡す必要があるため、お客様情報画面に関係無いデータも全て取得
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns></returns>
        public CustomerDTO GetCustomer(decimal cdCstmr)
        {
            string sql =
                "SELECT CD_CSTMR, CD_DCSTMR, CD_KAISYA, "
              + "KN_OKYAKUSE, KN_OKYAKUME, KJ_OKYAKUM, "
              + "CD_STAFFTEN, CD_STAFF, NO_TEL, NO_KEITAI, KB_SEX, "
              + "KJ_KYYOBIT1, KJ_KYAYOBI1, KJ_KYYOBIT2, KJ_KYAYOBI2, "
              + "CD_KAOTOROKU, MJ_SKAOIMG, MJ_LKAOIMG, "
              + "MJ_RTMEMO "
              + "FROM TVWL010T "
              + "WHERE CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new CustomerDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 顧客付加DBから本人の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <returns>本人の誕生日</returns>
        public FamilyBirthdayDTO GetCustomerBirthday(string cdKaisya, string cdOkyaku)
        {
            string sql =
                "SELECT DD_SEINEN "
              + "FROM TBAZ001M@ai21j "
              + "WHERE CD_KAISYA = :CD_KAISYA "
              + "  AND CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new FamilyBirthdayDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 家族DBから家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <param name="includeCustomer">顧客本人を含めるか否か</param>
        /// <returns>家族の誕生日</returns>
        public List<FamilyBirthdayDTO> GetCustomerFamilyBirthday(string cdKaisya, string cdOkyaku, bool includeCustomer)
        {
            string sql =
                "SELECT t1.KJ_SEIMEI KJ_SEIMEI, t1.DD_SEINEN DD_SEINEN, t2.MJ_KUBUNNAI MJ_ZOKUGARA "
              + "FROM TBAZ016M@ai21j t1 "
              + "LEFT JOIN TBV0231M@ai21j t2 "
              + "  ON  t2.CD_KAISYA = t1.CD_KAISYA "
              + "  AND t2.MJ_BLOCKID = '02' "
              + "  AND t2.MJ_KUBUNID = '0031' "
              + "  AND t2.CD_KUBUN = t1.CD_ZOKUGARA "
              + "WHERE t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";
            if (!includeCustomer)
            {
                sql = sql + "  AND t1.CD_ZOKUGARA <> '" + ZOKUGARA_HONNIN + "' ";
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<FamilyBirthdayDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 名義人と異なる利用者がいる場合、その利用者の顧客IDを取得します。
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>利用者の顧客ID。利用者と名義人が同じ場合は 0。</returns>
        public decimal GetUserCstmrCd(decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                "SELECT CD_KANRENCSTMR "
              + "FROM TVWL013T "
              + "WHERE CD_VCL = :CD_VCL "
              + "  AND CD_CSTMR = :CD_CSTMR "
              + "  AND CD_CSTMR <> CD_KANRENCSTMR "
              + "  AND KB_ZOKUGARA = 0 ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 1)
            {
                return dt.Rows[0].Field<decimal>(0);
            }

            return 0;
        }

        /// <summary>
        /// 販売店舗短縮名称を取得します。
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>販売店舗短縮名称</returns>
        public string GetHanbaiTenpoName(decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                "SELECT t3.KJ_TENTANMS "
              + "FROM TVWL011T t1 "
              + " JOIN TBV0200M@ai21j t2 "
              + "   ON t2.CD_HANBAITN = t1.CD_HANKAISY "
              + " JOIN TBV0201M@ai21j t3 "
              + "   ON t3.CD_KAISYA = t2.CD_KAISYA "
              + "  AND t3.CD_TENPO = t1.CD_HANTENPO "
              + "WHERE t1.CD_VCL = :CD_VCL "
              + "  AND t1.CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 1)
            {
                return dt.Rows[0].Field<string>(0);
            }

            return string.Empty;
        }

        /// <summary>
        /// 指定された会社コード、店舗コードの担当者リストを取得します。
        /// 店舗コードが未指定の場合は、全店舗の担当者リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>担当者リスト</returns>
        public List<StaffDTO> GetStaffPairList(string cdKaisya, string cdTenpo)
        {
            string sql =
                "SELECT t1.CD_KAISYA CD_KAISYA, t1.CD_TENPO CD_SYOZOTEN, "
              + " t1.CD_SYAIN CD_SYAIN, t1.KJ_SYAINMEI KJ_SYAINMEI, "
              + " t2.CD_SYAIN CD_PEASYAIN, t2.KJ_SYAINMEI KJ_PEASYAINMEI "
              + "FROM TVWL224V t1 "
              + "LEFT JOIN TVWL224V t2 "
              + "   ON t2.CD_KAISYA = t1.CD_KAISYA "
              + "  AND t2.CD_SYAIN = t1.CD_PEASYAIN "
              + "WHERE t1.CD_KAISYA = :CD_KAISYA "
              + "  AND (t1.DD_TAISYOKU IS NULL OR t1.DD_TAISYOKU > SYSDATE) ";
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                sql = sql
                  + "AND t1.CD_TENPO = :CD_TENPO ";
            }
            sql = sql + "ORDER BY t1.CD_SYAIN ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                command.Add(":CD_TENPO", cdTenpo.PadRight(3));
            }

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<StaffDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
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
            string sql = "SELECT TVWL014S.NEXTVAL AS CD_TODOID FROM DUAL ";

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
