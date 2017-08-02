using System;
using System.Text;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository;

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    /// <summary>
    /// お客様行先管理画面(統合管理タブ)
    /// </summary>
    public class SC9L30332Repository : L3BaseRepository, ISC9L30332Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30332Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region Initial
        /// <summary>
        /// レイアウト設定を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="LayoutId"></param>
        /// <returns></returns>
        public List<LAYOUT_DTO> GetLayout(string cdKaisya, string cdTenpo, string LayoutId)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- フロア設定画面取得(SC9L30332-GetLayout) 
                SELECT L317M.NO_TFSETING AS SETNO
                     , L317M.CD_TFLOOR   AS CD_TFLOOR
                     , L316M.KB_TFLOOR   AS KB_TFLOOR
                  FROM TVWL317M L317M
                 LEFT JOIN TVWL316M L316M
                   ON L317M.CD_KAISYA  = L316M.CD_KAISYA
                  AND L317M.CD_TENPO   = L316M.CD_TENPO
                  AND L317M.CD_TFLOOR  = L316M.CD_TFLOOR
                 WHERE L317M.CD_KAISYA  = :CD_KAISYA
                   AND L317M.CD_TENPO   = :CD_TENPO
                   AND L317M.CD_VLAYOUT = :CD_VLAYOUT
              ORDER BY 
                       L317M.NO_TFSETING ASC";

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);
            cmd.Add(":CD_VLAYOUT", LayoutId);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<LAYOUT_DTO> list = new List<LAYOUT_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// フロア情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<TFLOOR_DTO> GetTFloorInfo(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- フロア情報取得(SC9L30332-GetLayout) 
                SELECT CD_TFLOOR  AS CD_TFLOOR 
                     , KB_TFLOOR  AS KB_TFLOOR 
                     , MJ_TFLOORP AS MJ_TFLOORP 
                     , KB_MGRTFLR AS KB_MGRTFLR 
                     , CD_TAREA   AS CD_TAREA 
                  FROM TVWL316M L316M
                 WHERE CD_KAISYA = :CD_KAISYA
                   AND CD_TENPO  = :CD_TENPO
              ORDER BY CD_TFLOOR ";

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<TFLOOR_DTO> list = new List<TFLOOR_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// エリア情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<TAREA_DTO> GetTAreaInfo(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- フロア情報取得(SC9L30332-GetLayout) 
                  SELECT CD_TFLOOR AS CD_TFLOOR
                       , CD_TAREA  AS CD_TAREA
                       , KB_TAREA  AS KB_TAREA
                    FROM TVWL301M L301M
                   WHERE CD_KAISYA = :CD_KAISYA 
                     AND CD_TENPO  = :CD_TENPO
                   ORDER BY CD_TAREA";

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<TAREA_DTO> list = new List<TAREA_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
        #endregion

        #region SC処理
        /// <summary>
        /// スタッフ情報取得
        /// </summary>
        /// <returns></returns>
        public IEnumerable<STAFF_DTO> GetStaffData(string kaisyaCd, string tenpoCd, string scPstCode, string scCode = null)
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
                sql.AppendLine("        L224V.NO_GROUP AS SYAIN_GROUP, ");
                sql.AppendLine("        SCHEDULE.DT_SCHEDULE,   ");
                sql.AppendLine("        SCHEDULE.DT_SCHESTAT,   ");
                sql.AppendLine("        SCHEDULE.DT_SCHEEND,    ");
                sql.AppendLine("        SCHEDULE.KB_SCHEDULE,   ");
                sql.AppendLine("        SCHEDULE.MJ_SCHEDULE,   ");
                sql.AppendLine("        L313M.MJ_ACTION,        ");
                sql.AppendLine("        L313M.KB_COLOR          ");
                sql.AppendLine("   FROM TVWL224V L224V          ");
                sql.AppendLine("   LEFT JOIN ( SELECT CD_KAISYA, CD_TENPO    ");
                sql.AppendLine("                   , CD_SYAIN                ");
                sql.AppendLine("                   , NO_SEQ, DT_SCHEDULE, KB_SCHEDULE, MJ_SCHEDULE ");
                sql.AppendLine("                   , DT_SCHESTAT, DT_SCHEEND ");
                sql.AppendLine("                   , ROW_NUMBER() OVER ( PARTITION BY CD_KAISYA ,CD_TENPO ,CD_SYAIN                        ");
                sql.AppendLine("                                         ORDER BY CD_KAISYA ,CD_TENPO ,CD_SYAIN,NO_SEQ DESC) as row_number ");
                sql.AppendLine("                FROM TVWL311T L311T          ");
                sql.AppendLine("                WHERE L311T.DT_SCHEDULE >= TO_DATE(TO_CHAR(SYSDATE,'YYYY-MM-DD'), 'YYYY-MM-DD')            ");
                sql.AppendLine("                  AND L311T.DT_SCHEDULE < TO_DATE(TO_CHAR(SYSDATE　+ 1,'YYYY-MM-DD'), 'YYYY-MM-DD')        ");
                sql.AppendLine("            ) SCHEDULE          ");
                sql.AppendLine("         ON L224V.CD_KAISYA = SCHEDULE.CD_KAISYA ");
                sql.AppendLine("        AND L224V.CD_TENPO  = SCHEDULE.CD_TENPO  ");
                sql.AppendLine("        AND L224V.CD_SYAIN  = SCHEDULE.CD_SYAIN  ");
                sql.AppendLine("        AND row_number = 1        ");
                sql.AppendLine("   LEFT JOIN TVWL313M L313M       ");
                sql.AppendLine("          ON SCHEDULE.CD_KAISYA   = L313M.CD_KAISYA ");
                sql.AppendLine("         AND SCHEDULE.CD_TENPO    = L313M.CD_TENPO  ");
                sql.AppendLine("         AND SCHEDULE.KB_SCHEDULE = L313M.KB_ACTION ");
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
        /// 応対しているお客様の件数を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public int CntOutaiVisitor(string kaisyaCd, string tenpoCd, string syainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- SC9L30332 応対中客数をカウント
                      SELECT
                        COUNT(1) as CNT
                      FROM
                        TVWL310T L310T
                      LEFT JOIN
                        TVWL240V L240V
                      ON
                        L310T.CD_RTT = L240V.CD_RTT
                      WHERE
                            L310T.CD_KAISYA  = :kaisyaCd
                        AND L310T.CD_TENPO   = :tenpoCd
                        AND L310T.DD_TAITEN  IS NULL
                        AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L310T.KB_DELETE  = :notDel
                        AND L240V.CD_OUTAISC = :syainCd";

                cmd.Add(":kaisyaCd", kaisyaCd);
                cmd.Add(":tenpoCd", tenpoCd);
                cmd.Add(":syainCd", syainCd);
                cmd.Add(":notDel", L3Constant.DB.KB_DELETE.NO_DELETE);

                Fill(dt, cmd);
                if (dt.Rows.Count > 0)
                    return Decimal.ToInt32((decimal)dt.Rows[0][0]);
                else
                    return 0;
            }
        }

        /// <summary>
        /// 来店に紐づけられた応対社員コードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public string GetOutaiSyainCode(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- SC9L30332 応対SCの社員コードを取得
                      SELECT
                        L240V.CD_OUTAISC
                      FROM
                        TVWL240V L240V
                      WHERE
                            L240V.CD_KAISYA = :kaisyaCd
                        AND L240V.CD_TENPO  = :tenpoCd
                        AND L240V.CD_RTT    = :rttId";

                cmd.Add(":kaisyaCd", kaisyaCd);
                cmd.Add(":tenpoCd", tenpoCd);
                cmd.Add(":rttId", rttId);
                Fill(dt, cmd);

                string ret = null;
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][0] != DBNull.Value)
                    {
                        return (string)dt.Rows[0][0];
                    }
                }
                return ret;
            }
        }
        #endregion

    }
}
