using System;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;

using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.ScStaff;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IScStaffRepository _scStaff = null;
        public IScStaffRepository scStaff
        {
            get { return _scStaff ?? (_scStaff = new ScStaffRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class ScStaffRepository : L3BaseRepository, IScStaffRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public ScStaffRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region スタッフリスト
        /// <summary>
        /// スタッフ情報取得
        /// </summary>
        /// <returns></returns>
        public List<STAFF_DTO> GetStaffData(string kaisyaCd, string tenpoCd, string scPstCode, string scCode = null)
        {
            DateTime today = DateTime.Now.Date;

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("");
                sql.AppendLine(" SELECT L224V.CD_KAISYA,        ");
                sql.AppendLine("        L224V.CD_TENPO,         ");
                sql.AppendLine("        L224V.CD_SYAIN,         ");
                sql.AppendLine("        L224V.KJ_SYAINMEI,      ");
                sql.AppendLine("        L224V.SYAINSEIYAKU,     ");
                sql.AppendLine("        L224V.NO_GROUP AS SYAIN_GROUP, ");
                sql.AppendLine("        L317T.KB_ACTION,        ");
                sql.AppendLine("        L317T.KB_SCMODORI,      ");
                sql.AppendLine("        L317T.DT_SCMODORI,      ");
                sql.AppendLine("        L313M.MJ_ACTION,        ");
                sql.AppendLine("        L313M.KB_COLOR,         ");
                sql.AppendLine("        L313M.KB_DETAIL2        ");
                sql.AppendLine("   FROM TVWL224V L224V          ");
                sql.AppendLine("   LEFT JOIN TVWL317T L317T     ");
                sql.AppendLine("          ON L224V.CD_KAISYA = L317T.CD_KAISYA ");
                sql.AppendLine("         AND L224V.CD_TENPO  = L317T.CD_TENPO  ");
                sql.AppendLine("         AND L224V.CD_SYAIN  = L317T.CD_SYAIN  ");
                sql.AppendLine("   LEFT JOIN TVWL313M L313M         ");
                sql.AppendLine("          ON L317T.CD_KAISYA   = L313M.CD_KAISYA ");
                sql.AppendLine("         AND L317T.CD_TENPO    = L313M.CD_TENPO  ");
                sql.AppendLine("         AND L317T.KB_ACTION = L313M.KB_ACTION ");
                sql.AppendLine(" WHERE L224V.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND L224V.CD_TENPO  = :CD_TENPO  ");
                if (scPstCode != null)
                {
                    string[] tPost = scPstCode.Split(',');
                    sql.Append("   AND L224V.CD_YAKUSYOKU IN (");
                    for (int i = 0; i < tPost.Length; i++)
                    {
                        if (i != 0) sql.Append(" ,");
                        sql.Append(" :CD_SC_" + i);
                        cmd.Add(":CD_SC_" + i, tPost[i]);
                    }
                    sql.AppendLine(")");
                }
                if (scCode != null)
                {
                    sql.AppendLine("   AND L224V.CD_SYAIN  = :CD_SYAIN  ");
                    cmd.Add(":CD_SYAIN", scCode);
                }
                sql.AppendLine(" ORDER BY L224V.NO_GROUP , L224V.NO_DISPODR , L224V.CD_SYAIN  ");

                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                Fill(dt, cmd);
                var dto = new List<STAFF_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// スタッフのステータス一覧取得
        /// </summary>
        /// <returns></returns>
        public List<STAFF_ACTION_DTO> GetStaffAction(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("-- スタッフのステータス一覧取得(AC9L30339:GetStaffAction)");
                sql.AppendLine("SELECT");
                sql.AppendLine("  KB_ACTION,");
                sql.AppendLine("  MJ_ACTION,");
                sql.AppendLine("  NVL(KB_DETAIL2,'0') KB_DETAIL2");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL313M");
                sql.AppendLine("WHERE");
                sql.AppendLine("      CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  AND CD_TENPO  = :CD_TENPO");
                sql.AppendLine("ORDER BY NO_ORDER");

                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                Fill(dt, cmd);
                var dto = new List<STAFF_ACTION_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }
        #endregion

        #region SC応対
        /// <summary>
        /// 来店通知IDを元に応対SCのリストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<OUTAI_STAFF_DTO> GetOutaiStaffRtt(string kaisyaCd, string tenpoCd, decimal rttId) 
        {
            return GetOutaiStaff(kaisyaCd, tenpoCd, rttId, null);
        }

        /// <summary>
        /// スタッフを元に応対SCのリストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<OUTAI_STAFF_DTO> GetOutaiStaff(string kaisyaCd, string tenpoCd, string scCode)
        {
            return GetOutaiStaff(kaisyaCd, tenpoCd, null, scCode);
        }

        /// <summary>
        /// 応対スタッフリスト取得
        /// </summary>
        /// <returns></returns>
        private List<OUTAI_STAFF_DTO> GetOutaiStaff(string kaisyaCd, string tenpoCd, decimal? rttId, string scCode)
        {
            DateTime today = DateTime.Now.Date;

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("");
                sql.AppendLine(" --応対スタッフ情報取得 ");
                sql.AppendLine(" SELECT L318T.CD_RTT        ");
                sql.AppendLine("      , L318T.NO_SEQ        ");
                sql.AppendLine("      , L318T.CD_SYAIN      ");
                sql.AppendLine("      , L318T.MJ_SYAINYAKU  ");
                sql.AppendLine("   FROM TVWL318T L318T      ");
                sql.AppendLine("  INNER JOIN TVWL240V L240V ");
                sql.AppendLine("     ON L318T.CD_RTT   = L240V.CD_RTT    ");
                sql.AppendLine("    AND L240V.DT_KENTI >= TRUNC(SYSDATE) ");
                sql.AppendLine("  WHERE L318T.CD_KAISYA      = :CD_KAISYA  ");
                sql.AppendLine("    AND L318T.CD_TENPO       = :CD_TENPO   ");
                if (rttId != null)
                {
                    sql.AppendLine(" AND L318T.CD_RTT   = :CD_RTT    ");
                    cmd.Add(":CD_RTT", rttId);
                }
                if (scCode != null)
                {
                    sql.AppendLine(" AND L318T.CD_SYAIN = :CD_SYAIN  ");
                    cmd.Add(":CD_SYAIN", scCode);
                }
                sql.AppendLine(" ORDER BY L318T.CD_RTT, L318T.NO_SEQ       ");

                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                Fill(dt, cmd);
                var dto = new List<OUTAI_STAFF_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// 応対スタッフの紐づけ解除
        /// </summary>
        /// <returns></returns>
        public int SetOutaiStaffCancel(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者_同伴者ステータスに未登録の顧客IDを追加(AC9L30312) ");
            sb.AppendLine(" DELETE FROM TVWL318T ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);
                return this.ExecuteNonQuery(cmd);
            }
        }

        #endregion

        #region スタッフスケジュール
        /// <summary>
        /// スタッフのスケジュールを取得する
        /// </summary>
        /// <returns></returns>
        public STAFF_SCHEDULE_DTO GetStaffSchedule(string kaisyaCd, string tenpoCd, string scCode)
        {
            DateTime today = DateTime.Now.Date;

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("");
                sql.AppendLine(" --スタッフスケジュール情報取得 (AC9L30339) ");
                sql.AppendLine(" SELECT CD_KAISYA     ");
                sql.AppendLine("      , CD_TENPO      ");
                sql.AppendLine("      , CD_SYAIN      ");
                sql.AppendLine("      , KB_ACTION     ");
                sql.AppendLine("      , KB_SCMODORI   ");
                sql.AppendLine("   FROM TVWL317T      ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
                sql.AppendLine("    AND CD_SYAIN  = :CD_SYAIN  ");

                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", scCode);

                Fill(dt, cmd);
                var dto = new STAFF_SCHEDULE_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
                dto.count = dt.Rows.Count;

                return dto;
            }
        }

        /// <summary>
        /// スタッフの行動登録
        /// </summary>
        /// <returns></returns>
        public int SetStaffSchedule(string kaisyaCd, string tenpoCd, StaffSchedule2T_DTO dto)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" --スタッフスケジュール情報を更新 (AC9L30339) ");
            sql.AppendLine("UPDATE TVWL317T                   ");
            sql.AppendLine("   SET KB_ACTION   = :KB_ACTION   ");
            sql.AppendLine("     , KB_SCMODORI = :KB_SCMODORI ");
            sql.AppendLine("     , DT_SCMODORI = :DT_SCMODORI ");
            sql.AppendLine("     , DT_KOSIN    = SYSTIMESTAMP ");
            sql.AppendLine("     , CD_KSNSYA   = :CD_KSNSYA   ");
            sql.AppendLine("     , CD_KSNKINO  = :CD_KSNKINO  ");
            sql.AppendLine("  WHERE CD_KAISYA  = :CD_KAISYA   ");
            sql.AppendLine("    AND CD_TENPO   = :CD_TENPO    "); 
            sql.AppendLine("    AND CD_SYAIN   = :CD_SYAIN    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", dto.cdSyain);
                cmd.Add(":KB_ACTION", dto.kbAction);
                if (dto.kbScModori != null && dto.dtScModori != null)
                {
                    cmd.Add(":KB_SCMODORI", dto.kbScModori);
                    cmd.Add(":DT_SCMODORI", dto.dtScModori);
                }
                else
                {
                    cmd.Add(":KB_SCMODORI", DBNull.Value);
                    cmd.Add(":DT_SCMODORI", DBNull.Value);
                }
                cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
                cmd.Add(":CD_KSNKINO", dto.CdKsnkino);

                return this.ExecuteNonQuery(cmd);
            }
        }


        #endregion

    }
}
