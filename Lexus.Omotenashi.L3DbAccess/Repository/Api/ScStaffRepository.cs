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
using Lexus.Omotenashi.L3DbAccess.Repository;

namespace Lexus.Omotenashi.L3DbAccess.Repository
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
        public List<STAFF_DTO> GetStaffData(string kaisyaCd, string tenpoCd, string scCode = null)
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
                sql.AppendLine("   INNER JOIN TVWL231M L231M    ");
                sql.AppendLine("           ON L224V.CD_HANBAITEN = L231M.CD_HANBAITEN    ");
                sql.AppendLine("          AND L224V.CD_KAISYA    = L231M.CD_KAISYA    ");
                sql.AppendLine("          AND L224V.CD_TENPO     = L231M.CD_TENPO     ");
                sql.AppendLine("          AND L224V.CD_YAKUSYOKU = L231M.CD_YAKUSYOKU ");
                sql.AppendLine("   LEFT JOIN TVWL317T L317T     ");
                sql.AppendLine("          ON L224V.CD_HANBAITEN = L317T.CD_HANBAITEN ");
                sql.AppendLine("         AND L224V.CD_KAISYA = L317T.CD_KAISYA ");
                sql.AppendLine("         AND L224V.CD_TENPO  = L317T.CD_TENPO  ");
                sql.AppendLine("         AND L224V.CD_SYAIN  = L317T.CD_SYAIN  ");
                sql.AppendLine("   LEFT JOIN TVWL313M L313M         ");
                sql.AppendLine("          ON L317T.CD_HANBAITEN = L313M.CD_HANBAITEN ");
                sql.AppendLine("         AND L317T.CD_KAISYA   = L313M.CD_KAISYA ");
                sql.AppendLine("         AND L317T.CD_TENPO    = L313M.CD_TENPO  ");
                sql.AppendLine("         AND L317T.KB_ACTION = L313M.KB_ACTION ");
                sql.AppendLine(" WHERE L224V.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND L224V.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND L224V.CD_TENPO  = :CD_TENPO  ");
                if (scCode != null)
                {
                    sql.AppendLine("   AND L224V.CD_SYAIN  = :CD_SYAIN  ");
                    cmd.Add(":CD_SYAIN", scCode);
                }
                sql.AppendLine(" ORDER BY L224V.NO_GROUP , L224V.NO_DISPODR , L224V.CD_SYAIN  ");

                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  AND CD_TENPO  = :CD_TENPO");
                sql.AppendLine("ORDER BY NO_ORDER");

                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                Fill(dt, cmd);
                var dto = new List<STAFF_ACTION_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }
        #endregion



    }
}
