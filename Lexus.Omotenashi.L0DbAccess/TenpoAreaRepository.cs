using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    class TenpoAreaRepository : BaseRepository, ITenpoAreaRepository
    {
        #region コンストラクタ
        public TenpoAreaRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        ///  店内エリア情報を更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="ChipNo"></param>
        /// <param name="TableNo"></param>
        /// <param name="TAreaCd"></param>
        /// <returns></returns>
        public int UpdateVisitorTable(string kaisyaCd, string tenpoCd, decimal RttCd, decimal ChipNo, string TAreaCd, string TableNo) 
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("-- 店内エリア情報登録(AC9L30325)  ");
            sb.AppendLine("  UPDATE                          ");
            sb.AppendLine("    TVWL310T                      ");
            sb.AppendLine("  SET                             ");
            sb.AppendLine("    CD_TABLENO = :TableNo         ");
            sb.AppendLine("   ,CD_TAREA    = :TAreaCd        ");
            sb.AppendLine("  WHERE                           ");
            sb.AppendLine("        CD_HANBAITEN = :hanbaiten ");
            sb.AppendLine("    AND CD_KAISYA = :kaisyaCd     ");
            sb.AppendLine("    AND CD_TENPO  = :tenpoCd      ");
            sb.AppendLine("    AND CD_RTT    = :RttCd        ");
            sb.AppendLine("    AND NO_RCHIP  = :ChipNo       ");
           
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            if(TableNo == null){
                cmd.Add(":TableNo", DBNull.Value);
            }else{
                cmd.Add(":TableNo", TableNo);
            }
            if(TAreaCd == null){
                cmd.Add(":TAreaCd", DBNull.Value);
            }else{
                cmd.Add(":TAreaCd", TAreaCd);
            }
            cmd.Add(":hanbaiten", this.HanbaitenCd);
            cmd.Add(":kaisyaCd", kaisyaCd);
            cmd.Add(":tenpoCd", tenpoCd);
            cmd.Add(":RttCd", RttCd);
            cmd.Add(":ChipNo", ChipNo);
           
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        #region 店内空き情報取得（エリア単位）
        /// <summary>
        /// 店内エリアの空き情報を取得して返却する（エリア単位）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>取得情報</returns>
        public List<TenpoAreaDTO> GetAreaCapacity(string kaisyaCd, string tenpoCd, string[] tAreaCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();

            // 店内エリアコードのSQL生成
            String cdTareaText = "";
            if (tAreaCd != null && tAreaCd.Length > 0)
            {
                for (int i = 0; i < tAreaCd.Length; i++)
                {
                    if (i != 0) cdTareaText += ", ";
                    cdTareaText += ":CD_TAREA" + i;
                    cmd.Add(":CD_TAREA" + i, tAreaCd[i]);
                }
            }

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("-- 店内空き情報取得(AC9L30311-1) --");
            sb.AppendLine("SELECT");
            sb.AppendLine("  T1.CD_TAREA,");
            sb.AppendLine("  T1.MJ_TANAME,");
            sb.AppendLine("  T1.KB_MANSEKI,");
            sb.AppendLine("  SUM(CASE WHEN T2.CD_KAISYA IS NULL THEN '1' ELSE '0' END) EMPTY_TABLE,");
            sb.AppendLine("  SUM(CASE WHEN T2.CD_KAISYA IS NOT NULL THEN '1' ELSE '0' END) USING_TABLE");
            sb.AppendLine("FROM");
            sb.AppendLine("  (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("      L301M.CD_HANBAITEN,");
            sb.AppendLine("      L301M.CD_KAISYA,");
            sb.AppendLine("      L301M.CD_TENPO,");
            sb.AppendLine("      L301M.CD_TAREA,");
            sb.AppendLine("      L301M.MJ_TANAME,");
            sb.AppendLine("      L301M.KB_MANSEKI,");
            sb.AppendLine("      L302M.CD_TABLENO");
            sb.AppendLine("    FROM");
            sb.AppendLine("      TVWL301M L301M");
            sb.AppendLine("    INNER JOIN TVWL302M L302M");
            sb.AppendLine("      ON  L301M.CD_HANBAITEN = L302M.CD_HANBAITEN");
            sb.AppendLine("      AND L301M.CD_KAISYA   = L302M.CD_KAISYA");
            sb.AppendLine("      AND L301M.CD_TENPO    = L302M.CD_TENPO");
            sb.AppendLine("      AND L301M.CD_TAREA    = L302M.CD_TAREA");
            sb.AppendLine("    WHERE");
            sb.AppendLine("          L301M.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("      AND L301M.CD_KAISYA   = :CD_KAISYA");
            sb.AppendLine("      AND L301M.CD_TENPO    = :CD_TENPO");
            if (tAreaCd != null && tAreaCd.Length > 0 )
                sb.AppendLine( "     AND L302M.CD_TAREA    IN (" + cdTareaText + ")");

            sb.AppendLine("  ) T1");
            sb.AppendLine("  LEFT JOIN ( SELECT");
            sb.AppendLine("                L310T.CD_HANBAITEN,");
            sb.AppendLine("                L310T.CD_KAISYA,");
            sb.AppendLine("                L310T.CD_TENPO,");
            sb.AppendLine("                L310T.CD_TAREA,");
            sb.AppendLine("                L310T.CD_TABLENO");
            sb.AppendLine("              FROM");
            sb.AppendLine("                TVWL310T L310T");
            sb.AppendLine("              WHERE");
            sb.AppendLine("                    L310T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("                AND L310T.CD_KAISYA   = :CD_KAISYA");
            sb.AppendLine("                AND L310T.CD_TENPO    = :CD_TENPO");
            if (tAreaCd != null && tAreaCd.Length > 0)
                sb.AppendLine("            AND L310T.CD_TAREA    IN (" + cdTareaText + ")");

            sb.AppendLine("                AND L310T.KB_DELETE   = :KB_DELETE");
            sb.AppendLine("                AND L310T.DD_TAITEN IS NULL");
            sb.AppendLine("                AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')");
            sb.AppendLine("                AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')");
            sb.AppendLine("              GROUP BY L310T.CD_HANBAITEN,");
            sb.AppendLine("                L310T.CD_KAISYA, L310T.CD_TENPO, L310T.CD_TAREA, L310T.CD_TABLENO");
            sb.AppendLine("  ) T2");
            sb.AppendLine("  ON");
            sb.AppendLine("      T1.CD_HANBAITEN = T2.CD_HANBAITEN");
            sb.AppendLine("  AND T1.CD_KAISYA  = T2.CD_KAISYA");
            sb.AppendLine("  AND T1.CD_TENPO   = T2.CD_TENPO");
            sb.AppendLine("  AND T1.CD_TAREA   = T2.CD_TAREA");
            sb.AppendLine("  AND T1.CD_TABLENO = T2.CD_TABLENO");
            sb.AppendLine("GROUP BY");
            sb.AppendLine("  T1.CD_TAREA, T1.MJ_TANAME, T1.KB_MANSEKI");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("  1, 2, 3");

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);

            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

            var list = new List<TenpoAreaDTO>();
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);
            CommonUtil.SetDTOListValueFromDataTable<TenpoAreaDTO>(list, dt);
            return list;
        }
        #endregion

        #region 店内空き情報取得（テーブル単位）
        /// <summary>
        /// 店内エリアの空き情報を取得して返却する(テーブル単位)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>取得情報</returns>
        public List<TenpoAreaDTO> GetTableCapacity(string kaisyaCd, string tenpoCd, string[] tAreaCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();

            // 店内エリアコードのSQL生成
            String cdTareaText = "";
            if (tAreaCd != null && tAreaCd.Length > 0)
            {
                for (int i = 0; i < tAreaCd.Length; i++)
                {
                    if (i != 0) cdTareaText += ", ";
                    cdTareaText += ":CD_TAREA" + i;
                    cmd.Add(":CD_TAREA" + i, tAreaCd[i]);
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 店内空き情報取得(AC9L30311-2) --");
            sb.AppendLine("SELECT");
            sb.AppendLine("  T1.CD_TAREA,");
            sb.AppendLine("  T1.MJ_TANAME,");
            sb.AppendLine("  T1.KB_MANSEKI,");
            sb.AppendLine("  T1.NO_PEOPLE,");
            sb.AppendLine("  SUM(CASE WHEN T2.CD_KAISYA IS NULL THEN '1' ELSE '0' END) EMPTY_TABLE,");
            sb.AppendLine("  SUM(CASE WHEN T2.CD_KAISYA IS NOT NULL THEN '1' ELSE '0' END) USING_TABLE");
            sb.AppendLine("FROM");
            sb.AppendLine("  ( SELECT");
            sb.AppendLine("      L301M.CD_HANBAITEN,");
            sb.AppendLine("      L301M.CD_KAISYA,");
            sb.AppendLine("      L301M.CD_TENPO,");
            sb.AppendLine("      L301M.CD_TAREA,");
            sb.AppendLine("      L302M.CD_TABLENO,");
            sb.AppendLine("      L301M.MJ_TANAME,");
            sb.AppendLine("      L301M.KB_MANSEKI,");
            sb.AppendLine("      L302M.NO_PEOPLE");
            sb.AppendLine("    FROM");
            sb.AppendLine("      TVWL301M L301M");
            sb.AppendLine("    INNER JOIN TVWL302M L302M");
            sb.AppendLine("       ON L301M.CD_HANBAITEN = L302M.CD_HANBAITEN");
            sb.AppendLine("      AND L301M.CD_KAISYA   = L302M.CD_KAISYA");
            sb.AppendLine("      AND L301M.CD_TENPO    = L302M.CD_TENPO");
            sb.AppendLine("      AND L301M.CD_TAREA    = L302M.CD_TAREA");
            sb.AppendLine("    WHERE L301M.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("      AND L301M.CD_KAISYA   = :CD_KAISYA");
            sb.AppendLine("      AND L301M.CD_TENPO    = :CD_TENPO");
            if (tAreaCd != null && tAreaCd.Length > 0)
                sb.AppendLine("  AND L302M.CD_TAREA    IN (" + cdTareaText + ")");

            sb.AppendLine("  ) T1 ");
            sb.AppendLine("  LEFT JOIN ( SELECT");
            sb.AppendLine("                L310T.CD_HANBAITEN,");
            sb.AppendLine("                L310T.CD_KAISYA,");
            sb.AppendLine("                L310T.CD_TENPO,");
            sb.AppendLine("                L310T.CD_TAREA,");
            sb.AppendLine("                L310T.CD_TABLENO");
            sb.AppendLine("              FROM");
            sb.AppendLine("                TVWL310T L310T");
            sb.AppendLine("              WHERE");
            sb.AppendLine("                    L310T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("                AND L310T.CD_KAISYA   = :CD_KAISYA");
            sb.AppendLine("                AND L310T.CD_TENPO    = :CD_TENPO");
            sb.AppendLine("                AND L310T.KB_DELETE   = :KB_DELETE");
            sb.AppendLine("                AND L310T.DD_TAITEN IS NULL");
            sb.AppendLine("                AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')");
            sb.AppendLine("                AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')");
            if (tAreaCd != null && tAreaCd.Length > 0)
                sb.AppendLine("            AND L310T.CD_TAREA    IN (" + cdTareaText + ")");

            sb.AppendLine("              GROUP BY L310T.CD_HANBAITEN,");
            sb.AppendLine("                L310T.CD_KAISYA, L310T.CD_TENPO, L310T.CD_TAREA, L310T.CD_TABLENO");
            sb.AppendLine("  ) T2");
            sb.AppendLine("   ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
            sb.AppendLine("  AND T1.CD_KAISYA  = T2.CD_KAISYA");
            sb.AppendLine("  AND T1.CD_TENPO   = T2.CD_TENPO");
            sb.AppendLine("  AND T1.CD_TAREA   = T2.CD_TAREA");
            sb.AppendLine("  AND T1.CD_TABLENO = T2.CD_TABLENO");
            sb.AppendLine("GROUP BY");
            sb.AppendLine("  T1.CD_TAREA, T1.MJ_TANAME, T1.KB_MANSEKI, T1.NO_PEOPLE");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("  1, 2, 3, 4 desc");


            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);

            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

            var list = new List<TenpoAreaDTO>();
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);
            CommonUtil.SetDTOListValueFromDataTable<TenpoAreaDTO>(list, dt);
            return list;
        }
        #endregion


        #region 店内空き情報取得（設定対象テーブル単位）
        /// <summary>
        /// 店内エリアの空き情報を取得して返却する(テーブル単位)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="settingSeats">人掛数設定値</param>
        /// <returns>取得情報</returns>
        public List<TenpoEmptyAreaDTO> GetAreaEmpty(string kaisyaCd, string tenpoCd, List<int> settingSeats)
        {

            DbCommand cmd = this.Connection.CreateCommand();
            string NoPeopleText = "";
            if (settingSeats != null && settingSeats.Count > 0)
            {
                for (int i = 0; i < settingSeats.Count; i++)
                {
                    if (i != 0) NoPeopleText += ", ";
                    NoPeopleText += ":NO_PEOPLE" + i;
                    cmd.Add(":NO_PEOPLE" + i, settingSeats[i].ToString());
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 店内空き情報取得(AC9L30311-3) --");
            sb.AppendLine("SELECT");
            sb.AppendLine("  T1.CD_TAREA,");
            sb.AppendLine("  T1.MJ_TANAMEA,");
            sb.AppendLine("  T1.NO_PEOPLE,");
            sb.AppendLine("  T1.NO_RANDON,");
            sb.AppendLine("  T1.KB_DISPCAPA,");
            sb.AppendLine("  SUM(CASE WHEN T2.CD_KAISYA IS NULL THEN '1' ELSE '0' END) EMPTY_TABLE");
            sb.AppendLine("FROM");
            sb.AppendLine("  (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("      L301M.CD_HANBAITEN,");
            sb.AppendLine("      L301M.CD_KAISYA,");
            sb.AppendLine("      L301M.CD_TENPO,");
            sb.AppendLine("      L301M.CD_TAREA,");
            sb.AppendLine("      L301M.MJ_TANAMEA,");
            sb.AppendLine("      L302M.CD_TABLENO,");
            sb.AppendLine("      L302M.NO_PEOPLE,");
            sb.AppendLine("      L301M.FL_RANDON,");
            sb.AppendLine("      L301M.NO_RANDON,");
            sb.AppendLine("      L301M.KB_DISPCAPA");
            sb.AppendLine("    FROM");
            sb.AppendLine("      TVWL301M L301M");
            sb.AppendLine("    LEFT JOIN TVWL302M L302M");
            sb.AppendLine("      ON  L301M.CD_HANBAITEN = L302M.CD_HANBAITEN");
            sb.AppendLine("      AND L301M.CD_KAISYA   = L302M.CD_KAISYA");
            sb.AppendLine("      AND L301M.CD_TENPO    = L302M.CD_TENPO");
            sb.AppendLine("      AND L301M.CD_TAREA    = L302M.CD_TAREA");
            if (NoPeopleText != "")
            {
                sb.AppendLine("  AND (L302M.NO_PEOPLE IN (" + NoPeopleText + ")");
                sb.AppendLine("       OR L302M.NO_PEOPLE IS NULL)");
            }
            sb.AppendLine("    WHERE");
            sb.AppendLine("          L301M.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("      AND L301M.CD_KAISYA   = :CD_KAISYA");
            sb.AppendLine("      AND L301M.CD_TENPO    = :CD_TENPO");
            sb.AppendLine("      AND L301M.FL_RANDON = :FL_RANDON");
            sb.AppendLine("  ) T1");
            sb.AppendLine("  LEFT JOIN ( SELECT");
            sb.AppendLine("                L310T.CD_HANBAITEN,");
            sb.AppendLine("                L310T.CD_KAISYA,");
            sb.AppendLine("                L310T.CD_TENPO,");
            sb.AppendLine("                L310T.CD_TAREA,");
            sb.AppendLine("                L310T.CD_TABLENO");
            sb.AppendLine("              FROM");
            sb.AppendLine("                TVWL310T L310T");
            sb.AppendLine("              WHERE");
            sb.AppendLine("                    L310T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("                AND L310T.CD_KAISYA   = :CD_KAISYA");
            sb.AppendLine("                AND L310T.CD_TENPO    = :CD_TENPO");
            sb.AppendLine("                AND L310T.KB_DELETE   = :KB_DELETE");
            sb.AppendLine("                AND L310T.DD_TAITEN IS NULL");
            sb.AppendLine("                AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')");
            sb.AppendLine("                AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')");
            sb.AppendLine("              GROUP BY L310T.CD_HANBAITEN,");
            sb.AppendLine("                L310T.CD_KAISYA, L310T.CD_TENPO, L310T.CD_TAREA, L310T.CD_TABLENO");
            sb.AppendLine("  ) T2");
            sb.AppendLine("  ON  T1.CD_HANBAITEN = T2.CD_HANBAITEN");
            sb.AppendLine("  AND T1.CD_KAISYA  = T2.CD_KAISYA");
            sb.AppendLine("  AND T1.CD_TENPO   = T2.CD_TENPO");
            sb.AppendLine("  AND T1.CD_TAREA   = T2.CD_TAREA");
            sb.AppendLine("  AND T1.CD_TABLENO = T2.CD_TABLENO");
            sb.AppendLine("GROUP BY");
            sb.AppendLine("  T1.CD_TAREA, T1.MJ_TANAMEA, T1.NO_PEOPLE, T1.NO_RANDON, T1.KB_DISPCAPA");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("  NO_RANDON, CD_TAREA, NO_PEOPLE");


            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":FL_RANDON", L3Constant.DB.FL_RANDON.SHOW);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

            var list = new List<TenpoEmptyAreaDTO>();
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);
            CommonUtil.SetDTOListValueFromDataTable<TenpoEmptyAreaDTO>(list, dt);
            return list;
        }
        #endregion

        #endregion
    }
}
