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
                sql.AppendLine("        L313M.KB_COLOR          ");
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
                sql.AppendLine(" SELECT CD_RTT          ");
                sql.AppendLine("      , NO_SEQ          ");
                sql.AppendLine("      , CD_SYAIN        ");
                sql.AppendLine("      , MJ_SYAINYAKU    ");
                sql.AppendLine("   FROM TVWL318T        ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
                if (rttId != null)
                {
                    sql.AppendLine(" AND CD_RTT   = :CD_RTT    ");
                    cmd.Add(":CD_RTT", rttId);
                }
                if (scCode != null)
                {
                    sql.AppendLine(" AND CD_SYAIN = :CD_SYAIN  ");
                    cmd.Add(":CD_SYAIN", scCode);
                }
                sql.AppendLine(" ORDER BY CD_RTT, NO_SEQ       ");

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
        #endregion

    }
}
