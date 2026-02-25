using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30342;
using Lexus.Omotenashi.L3DbAccess.Interface;

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    /// <summary>
    /// お客様検索結果リスト
    /// </summary>
    public class SC9L30342Repository : L3BaseRepository, ISC9L30342Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30342Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 検索モード
        /// </summary>
        private enum SearchMode
        {
            /// <summary>
            /// お客様名
            /// </summary>
            CstmrName,
            /// <summary>
            /// 車番
            /// </summary>
            NoSeiri,
        }
        #endregion

        #region お客様チップ検索
        /// <summary>
        /// お客様名称で検索
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cstmrName">お客様名称</param>
        /// <param name="isKanji">漢字有りフラグ</param>
        /// <returns></returns>
        public List<SC9L30342_DTO> GetSearchCstmrInfoCstmrName(string cdKaisya, string cdTenpo, string cstmrName, bool isKanji)
        {
            return GetSearchCstmrInfo(cdKaisya, cdTenpo, SearchMode.CstmrName, cstmrName, isKanji);
        }

        /// <summary>
        /// 登録番号で検索
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="noSeiri">登録番号</param>
        /// <returns></returns>
        public List<SC9L30342_DTO> GetSearchCstmrInfoNoSeiri(string cdKaisya, string cdTenpo, string noSeiri)
        {
            return GetSearchCstmrInfo(cdKaisya, cdTenpo, SearchMode.NoSeiri, noSeiri);
        }

        /// <summary>
        /// お客様検索結果リスト
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="mode">検索モード</param>
        /// <param name="searchKey">検索キー文字列</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <returns></returns>
        private List<SC9L30342_DTO> GetSearchCstmrInfo(string cdKaisya, string cdTenpo, SearchMode mode, string searchKey, bool isKanji = false)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" /* お客様検索結果リスト(SC9L30342) */");
            sb.AppendLine("SELECT");
            sb.AppendLine("      L310T.CD_RTT");
            sb.AppendLine("    , L310T.NO_RCHIP");
            sb.AppendLine("    , L225T.KJ_OKYAKUM");
            sb.AppendLine("    , NVL(");
            sb.AppendLine("        NVL(T101P.MJ_MOKUP, V107.MJ_MOKUP)");
            sb.AppendLine("        , L225T.MJ_UMOKUTEKI");
            sb.AppendLine("      ) MJ_UMOKUTEKI");
            sb.AppendLine("    , L316M.CD_TFLOOR");
            sb.AppendLine("    , L310T.CD_TAREA");
            sb.AppendLine("    , L310T.CD_TABLENO");
            sb.AppendLine("    , CASE WHEN L310T.DD_TAITEN IS NOT NULL");
            sb.AppendLine("                THEN '退店'");
            sb.AppendLine("           WHEN L301M.KB_TAREA IN ('03', '05', '06')");
            sb.AppendLine("                THEN L316M.MJ_TFLOORP");
            sb.AppendLine("           ELSE L316M.MJ_TFLOORP || ' ' || L301M.MJ_TANAME || ' ' || L302M.MJ_TABLENO");
            sb.AppendLine("      END NOW_AREA_NAME");
            sb.AppendLine("    , TRIM(");
            sb.AppendLine("        TRIM(L225T.KJ_RIKUSIM) || ' ' || L225T.KB_NOSYASYU || ' ' || L225T.CD_NOGYOTAI || ' ' || L225T.NO_NOSEIRI");
            sb.AppendLine("      ) VE_NUMBER");
            sb.AppendLine("    , CASE WHEN L310T.DD_TAITEN IS NOT NULL");
            sb.AppendLine("                THEN L315M_T.MJ_VTABURL");
            sb.AppendLine("           ELSE L315M.MJ_VTABURL");
            sb.AppendLine("      END LINK_URL");
            sb.AppendLine("    , L312M.CD_VLAYOUT");
            sb.AppendLine("FROM");
            sb.AppendLine("    TVWL310T L310T");
            sb.AppendLine("INNER JOIN (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("          T25.CD_HANBAITEN");
            sb.AppendLine("        , T25.CD_RTT");
            sb.AppendLine("        , T25.CD_KAISYA");
            sb.AppendLine("        , T25.CD_TENPO");
            sb.AppendLine("        , T25.DT_KENTI");
            sb.AppendLine("        , T25.KJ_RIKUSIM");
            sb.AppendLine("        , T25.KB_NOSYASYU");
            sb.AppendLine("        , T25.CD_NOGYOTAI");
            sb.AppendLine("        , T25.NO_NOSEIRI");
            sb.AppendLine("        , T25.CD_CSTMR");
            sb.AppendLine("        , T25.KN_OKYAKUSE");
            sb.AppendLine("        , T25.KN_OKYAKUME");
            sb.AppendLine("        , CASE WHEN T25.FG_NEW = '1'");
            sb.AppendLine("                    THEN");
            sb.AppendLine("                        CASE WHEN T25.CD_YOYAKU = 0");
            sb.AppendLine("                                  THEN '新規お客様'");
            sb.AppendLine("                             ELSE '予約お客様'");
            sb.AppendLine("                        END");
            sb.AppendLine("               ELSE T25.KJ_OKYAKUM");
            sb.AppendLine("          END KJ_OKYAKUM");
            sb.AppendLine("        , T25.CD_VCL");
            sb.AppendLine("        , T25.MJ_UMOKUTEKI");
            sb.AppendLine("    FROM");
            sb.AppendLine("        TVWL225T T25");
            sb.AppendLine("    WHERE");
            sb.AppendLine("         T25.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("     AND T25.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("     AND T25.CD_TENPO = :CD_TENPO");
            sb.AppendLine(") L225T");
            sb.AppendLine("  ON L225T.CD_HANBAITEN = L310T.CD_HANBAITEN");
            sb.AppendLine(" AND L225T.CD_RTT = L310T.CD_RTT");
            sb.AppendLine("LEFT JOIN (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("          T101.CD_HANBAITEN");
            sb.AppendLine("        , T101.CD_RTT");
            sb.AppendLine("        , LISTAGG(T101.MJ_MOKUP, '/') WITHIN GROUP (");
            sb.AppendLine("            ORDER BY");
            sb.AppendLine("                  M.KB_MOKUTEKI");
            sb.AppendLine("                , TO_NUMBER(T101.CD_MOKUTEKI)");
            sb.AppendLine("                , T101.CD_YOYAKU");
            sb.AppendLine("          ) MJ_MOKUP");
            sb.AppendLine("    FROM");
            sb.AppendLine("        TVWL101T T101");
            sb.AppendLine("    LEFT JOIN");
            sb.AppendLine("        TVWL221M M");
            sb.AppendLine("      ON M.CD_HANBAITEN = T101.CD_HANBAITEN");
            sb.AppendLine("     and M.CD_KAISYA = T101.CD_KAISYA");
            sb.AppendLine("     AND M.CD_TENPO = T101.CD_TENPO");
            sb.AppendLine("     AND M.CD_MOKUTEKI = T101.CD_MOKUTEKI");
            sb.AppendLine("    WHERE");
            sb.AppendLine("         T101.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("     AND T101.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("     AND T101.CD_TENPO = :CD_TENPO");
            sb.AppendLine("     AND T101.CD_RTT > 0");
            sb.AppendLine("     AND T101.CD_STATUS IN('02', '03', '04')");
            sb.AppendLine("     AND T101.KB_DELETE = :KB_DELETE");
            sb.AppendLine("    GROUP BY");
            sb.AppendLine("          T101.CD_HANBAITEN");
            sb.AppendLine("        , T101.CD_RTT");
            sb.AppendLine(") T101P");
            sb.AppendLine("  ON L225T.CD_HANBAITEN = T101P.CD_HANBAITEN");
            sb.AppendLine(" AND L225T.CD_RTT = T101P.CD_RTT");
            sb.AppendLine("LEFT JOIN (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("          V107.CD_HANBAITEN");
            sb.AppendLine("        , V107.CD_KAISYA");
            sb.AppendLine("        , V107.CD_TENPO");
            sb.AppendLine("        , V107.CD_VCL");
            sb.AppendLine("        , V107.CD_CSTMR");
            sb.AppendLine("        , V107.DT_RAITEN");
            sb.AppendLine("        , LISTAGG(V107.MJ_MOKUP, '/') WITHIN GROUP (");
            sb.AppendLine("            ORDER BY");
            sb.AppendLine("                  M.KB_MOKUTEKI");
            sb.AppendLine("                , TO_NUMBER(V107.CD_MOKUTEKI)");
            sb.AppendLine("                , V107.CD_YOYAKU");
            sb.AppendLine("          ) MJ_MOKUP");
            sb.AppendLine("    FROM (");
            sb.AppendLine("        SELECT");
            sb.AppendLine("              T101.CD_HANBAITEN");
            sb.AppendLine("            , T101.CD_KAISYA");
            sb.AppendLine("            , T101.CD_TENPO");
            sb.AppendLine("            , T101.CD_VCL");
            sb.AppendLine("            , T101.CD_CSTMR");
            sb.AppendLine("            , T101.DT_YOYAKU DT_RAITEN");
            sb.AppendLine("            , T101.CD_YOYAKU");
            sb.AppendLine("            , T101.CD_MOKUTEKI");
            sb.AppendLine("            , T101.MJ_MOKUP");
            sb.AppendLine("        FROM");
            sb.AppendLine("            TVWL101T T101");
            sb.AppendLine("        INNER JOIN (");
            sb.AppendLine("            SELECT");
            sb.AppendLine("                  T101.CD_HANBAITEN");
            sb.AppendLine("                , T101.CD_KAISYA");
            sb.AppendLine("                , T101.CD_TENPO");
            sb.AppendLine("                , T101.CD_VCL");
            sb.AppendLine("                , T101.CD_CSTMR");
            sb.AppendLine("                , T101.DT_YOYAKU DT_RAITEN");
            sb.AppendLine("                , MIN(T101.TM_YOTEI) TM_RAITEN");
            sb.AppendLine("                , MIN(T101.DT_SAKUSEI) DT_SAKUSEI");
            sb.AppendLine("            FROM");
            sb.AppendLine("                TVWL101T T101");
            sb.AppendLine("            WHERE");
            sb.AppendLine("                 T101.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("             AND T101.DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sb.AppendLine("             AND T101.CD_STATUS = '01'");
            sb.AppendLine("             AND T101.KB_DELETE = :KB_DELETE");
            sb.AppendLine("            GROUP BY");
            sb.AppendLine("                  T101.CD_HANBAITEN");
            sb.AppendLine("                , T101.CD_KAISYA");
            sb.AppendLine("                , T101.CD_TENPO");
            sb.AppendLine("                , T101.DT_YOYAKU");
            sb.AppendLine("                , T101.CD_VCL");
            sb.AppendLine("                , T101.CD_CSTMR");
            sb.AppendLine("        ) TGT");
            sb.AppendLine("          ON T101.CD_HANBAITEN = TGT.CD_HANBAITEN");
            sb.AppendLine("         AND T101.CD_KAISYA = TGT.CD_KAISYA");
            sb.AppendLine("         AND T101.CD_TENPO = TGT.CD_TENPO");
            sb.AppendLine("         AND T101.DT_YOYAKU = TGT.DT_RAITEN");
            sb.AppendLine("         AND T101.TM_YOTEI = TGT.TM_RAITEN");
            sb.AppendLine("         AND T101.CD_VCL = TGT.CD_VCL");
            sb.AppendLine("         AND T101.CD_CSTMR = TGT.CD_CSTMR");
            sb.AppendLine("        LEFT JOIN");
            sb.AppendLine("            TVWL106T TW");
            sb.AppendLine("          ON TW.CD_HANBAITEN = T101.CD_HANBAITEN");
            sb.AppendLine("         AND TW.CD_YOYAKU = T101.CD_YOYAKU");
            sb.AppendLine("        LEFT JOIN");
            sb.AppendLine("            TVWL225T T25");
            sb.AppendLine("          ON T25.CD_HANBAITEN = T101.CD_HANBAITEN");
            sb.AppendLine("         AND T25.CD_KAISYA = T101.CD_KAISYA");
            sb.AppendLine("         AND T25.CD_TENPO = T101.CD_TENPO");
            sb.AppendLine("         AND T25.CD_CSTMR = T101.CD_CSTMR");
            sb.AppendLine("         AND T25.CD_VCL = T101.CD_VCL");
            sb.AppendLine("         AND T25.DT_KENTI BETWEEN TRUNC(SYSDATE) AND SYSDATE");
            sb.AppendLine("         AND T25.CD_UKEST IN ('00', '10', '20')");
            sb.AppendLine("         AND TGT.DT_SAKUSEI > T25.DT_SAKUSEI");
            sb.AppendLine("        WHERE");
            sb.AppendLine("             T101.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("         AND T101.CD_STATUS IN('01', '02', '03')");
            sb.AppendLine("         AND T101.KB_DELETE = :KB_DELETE");
            sb.AppendLine("         AND TW.CD_YOYAKU IS NULL");
            sb.AppendLine("         AND T25.CD_KAISYA IS NULL");
            sb.AppendLine("        UNION ALL");
            sb.AppendLine("        SELECT");
            sb.AppendLine("              T106.CD_HANBAITEN");
            sb.AppendLine("            , T106.CD_KAISYA");
            sb.AppendLine("            , T106.CD_TENPO");
            sb.AppendLine("            , T106.CD_VCL");
            sb.AppendLine("            , T106.CD_CSTMR");
            sb.AppendLine("            , T106.DT_RAITEN");
            sb.AppendLine("            , T106.CD_YOYAKU");
            sb.AppendLine("            , T106.CD_MOKUTEKI");
            sb.AppendLine("            , T106.MJ_MOKUP");
            sb.AppendLine("        FROM");
            sb.AppendLine("            TVWL106T T106");
            sb.AppendLine("        WHERE");
            sb.AppendLine("             T106.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("         AND T106.DT_RAITEN = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sb.AppendLine("         AND T106.KB_DELETE = :KB_DELETE");
            sb.AppendLine("    ) V107");
            sb.AppendLine("    LEFT JOIN");
            sb.AppendLine("        TVWL221M M");
            sb.AppendLine("      ON M.CD_HANBAITEN = V107.CD_HANBAITEN");
            sb.AppendLine("     AND M.CD_KAISYA = V107.CD_KAISYA");
            sb.AppendLine("     AND M.CD_TENPO = V107.CD_TENPO");
            sb.AppendLine("     AND M.CD_MOKUTEKI = V107.CD_MOKUTEKI");
            sb.AppendLine("    GROUP BY");
            sb.AppendLine("          V107.CD_HANBAITEN");
            sb.AppendLine("        , V107.CD_KAISYA");
            sb.AppendLine("        , V107.CD_TENPO");
            sb.AppendLine("        , V107.CD_VCL");
            sb.AppendLine("        , V107.CD_CSTMR");
            sb.AppendLine("        , V107.DT_RAITEN");
            sb.AppendLine(") V107");
            sb.AppendLine("  ON L225T.CD_HANBAITEN = V107.CD_HANBAITEN");
            sb.AppendLine(" AND L225T.CD_KAISYA = V107.CD_KAISYA");
            sb.AppendLine(" AND L225T.CD_TENPO = V107.CD_TENPO");
            sb.AppendLine(" AND L225T.CD_VCL = V107.CD_VCL");
            sb.AppendLine(" AND L225T.CD_CSTMR = V107.CD_CSTMR");
            sb.AppendLine(" AND L225T.DT_KENTI BETWEEN TO_DATE(V107.DT_RAITEN, 'YYYYMMDD') AND TO_DATE(V107.DT_RAITEN || '235959', 'YYYYMMDDHH24MISS')");
            sb.AppendLine("LEFT JOIN");
            sb.AppendLine("    TVWL301M L301M");
            sb.AppendLine("  ON L301M.CD_HANBAITEN = L310T.CD_HANBAITEN");
            sb.AppendLine(" AND L301M.CD_KAISYA = L310T.CD_KAISYA");
            sb.AppendLine(" AND L301M.CD_TENPO = L310T.CD_TENPO");
            sb.AppendLine(" AND L301M.CD_TAREA = L310T.CD_TAREA");
            sb.AppendLine("LEFT JOIN");
            sb.AppendLine("    TVWL302M L302M");
            sb.AppendLine("  ON L302M.CD_HANBAITEN = L310T.CD_HANBAITEN");
            sb.AppendLine(" AND L302M.CD_KAISYA = L310T.CD_KAISYA");
            sb.AppendLine(" AND L302M.CD_TENPO = L310T.CD_TENPO");
            sb.AppendLine(" AND L302M.CD_TAREA = L310T.CD_TAREA");
            sb.AppendLine(" AND L302M.CD_TABLENO = L310T.CD_TABLENO");
            sb.AppendLine("LEFT JOIN");
            sb.AppendLine("    TVWL316M L316M");
            sb.AppendLine("  ON L316M.CD_HANBAITEN = L301M.CD_HANBAITEN");
            sb.AppendLine(" AND L316M.CD_KAISYA = L301M.CD_KAISYA");
            sb.AppendLine(" AND L316M.CD_TENPO = L301M.CD_TENPO");
            sb.AppendLine(" AND L316M.CD_TFLOOR = L301M.CD_TFLOOR");
            sb.AppendLine("LEFT JOIN");
            sb.AppendLine("    TVWL315M L315M");
            sb.AppendLine("  ON L315M.CD_HANBAITEN = L316M.CD_HANBAITEN");
            sb.AppendLine(" AND L315M.CD_KAISYA = L316M.CD_KAISYA");
            sb.AppendLine(" AND L315M.CD_TENPO = L316M.CD_TENPO");
            sb.AppendLine(" AND L315M.CD_VTAB = L316M.CD_VTAB");
            sb.AppendLine("LEFT JOIN");
            sb.AppendLine("    TVWL315M L315M_T");
            sb.AppendLine("  ON L315M_T.CD_HANBAITEN = L316M.CD_HANBAITEN");
            sb.AppendLine(" AND L315M_T.CD_KAISYA = L316M.CD_KAISYA");
            sb.AppendLine(" AND L315M_T.CD_TENPO = L316M.CD_TENPO");
            sb.AppendLine(" AND L315M_T.KB_VTAB = :KB_VTAB_TAITEN");
            sb.AppendLine("LEFT JOIN (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("          TVWL312M.CD_HANBAITEN");
            sb.AppendLine("        , TVWL312M.CD_KAISYA");
            sb.AppendLine("        , TVWL312M.CD_TENPO");
            sb.AppendLine("        , TVWL312M.CD_TFLOOR");
            sb.AppendLine("        , TVWL312M.CD_VLAYOUT");
            sb.AppendLine("        , TVWL312M.CD_TAREA");
            sb.AppendLine("    FROM");
            sb.AppendLine("        TVWL312M");
            sb.AppendLine("    GROUP BY");
            sb.AppendLine("          TVWL312M.CD_HANBAITEN");
            sb.AppendLine("        , TVWL312M.CD_KAISYA");
            sb.AppendLine("        , TVWL312M.CD_TENPO");
            sb.AppendLine("        , TVWL312M.CD_TFLOOR");
            sb.AppendLine("        , TVWL312M.CD_VLAYOUT");
            sb.AppendLine("        , TVWL312M.CD_TAREA");
            sb.AppendLine(") L312M");
            sb.AppendLine("  ON L312M.CD_HANBAITEN = L310T.CD_HANBAITEN");
            sb.AppendLine(" AND L312M.CD_KAISYA = L310T.CD_KAISYA");
            sb.AppendLine(" AND L312M.CD_TENPO = L310T.CD_TENPO");
            sb.AppendLine(" AND L312M.CD_TFLOOR = L301M.CD_TFLOOR");
            sb.AppendLine(" AND L312M.CD_TAREA = L310T.CD_TAREA");
            sb.AppendLine("WHERE");
            sb.AppendLine("     L310T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND L310T.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND L310T.CD_TENPO = :CD_TENPO");
            sb.AppendLine(" AND L310T.KB_RCHIP = :KB_RCHIP");
            sb.AppendLine(" AND L310T.KB_DELETE = :KB_DELETE");
            sb.AppendLine(" AND (");
            sb.AppendLine("     L310T.DT_SAKUSEI >= :DT_SAKUSEI_DAY");
            sb.AppendLine("     OR (");
            sb.AppendLine("         L310T.DD_TAITEN IS NULL");
            sb.AppendLine("         AND L301M.KB_TAREA = :KB_TAREA_OUT");
            sb.AppendLine("     )");
            sb.AppendLine("     OR (");
            sb.AppendLine("         L310T.DD_TAITEN IS NOT NULL");
            sb.AppendLine("         AND L310T.DD_TAITEN >= :DT_SAKUSEI_DAY");
            sb.AppendLine("     )");
            sb.AppendLine(" )");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                switch (mode)
                {
                    case SearchMode.CstmrName:
                        if (isKanji == true)
                        {
                            sb.AppendLine(" AND L225T.KJ_OKYAKUM LIKE :KJ_OKYAKUM");
                        }
                        else
                        {
                            sb.AppendLine(" AND (");
                            sb.AppendLine("      L225T.KN_OKYAKUSE LIKE :KJ_OKYAKUM");
                            sb.AppendLine("      OR L225T.KN_OKYAKUME LIKE :KJ_OKYAKUM");
                            sb.AppendLine(" )");
                        }
                        cmd.Add(":KJ_OKYAKUM", searchKey + "%");
                        break;

                    case SearchMode.NoSeiri:
                        sb.AppendLine(" AND L225T.NO_NOSEIRI LIKE :NO_NOSEIRI");
                        cmd.Add(":NO_NOSEIRI", searchKey);
                        break;
                }
                sb.AppendLine("ORDER BY");
                sb.AppendLine("      L225T.DT_KENTI DESC");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_TAREA_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
                cmd.Add(":KB_VTAB_TAITEN", L3Constant.DB.KB_VTAB.TAITEN_DISP);
                cmd.Add(":DT_SAKUSEI_DAY", DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd")));

                var list = new List<SC9L30342_DTO>();
                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);
                    CommonUtil.SetDTOListValueFromDataTable(list, dt);
                }

                return list;
            }
        }

        #endregion
    }
}
