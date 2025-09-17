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
            sb.AppendLine(" -- お客様検索結果リスト(SC9L30342) --");
            sb.AppendLine(" SELECT                               ");
            sb.AppendLine("        L310T.CD_RTT                  ");
            sb.AppendLine("      , L310T.NO_RCHIP                ");
            sb.AppendLine("      , L240V.KJ_OKYAKUM                ");
            sb.AppendLine("      , L240V.MJ_UMOKUTEKI            ");
            sb.AppendLine("      , L316M.CD_TFLOOR               ");
            sb.AppendLine("      , L310T.CD_TAREA                ");
            sb.AppendLine("      , L310T.CD_TABLENO              ");
            sb.AppendLine("      , CASE WHEN L310T.DD_TAITEN IS NOT NULL THEN '退店'                     ");
            sb.AppendLine("             WHEN L301M.KB_TAREA IN ('03', '05', '06') THEN L316M.MJ_TFLOORP  ");
            sb.AppendLine("             ELSE L316M.MJ_TFLOORP || ' ' || L301M.MJ_TANAME || ' ' || L302M.MJ_TABLENO ");
            sb.AppendLine("             END NOW_AREA_NAME        ");
            sb.AppendLine("      , TRIM (TRIM (L240V.KJ_RIKUSIM) || ' ' || L240V.KB_NOSYASYU || ' ' || L240V.CD_NOGYOTAI || ' ' || L240V.NO_NOSEIRI) AS VE_NUMBER ");
            sb.AppendLine("      , CASE WHEN  L310T.DD_TAITEN IS NOT NULL THEN L315M_T.MJ_VTABURL        ");
            sb.AppendLine("            ELSE L315M.MJ_VTABURL END LINK_URL ");
            sb.AppendLine("      , L312M.CD_VLAYOUT ");
            sb.AppendLine("   FROM TVWL310T L310T                ");
            sb.AppendLine("  INNER JOIN  (          ");
            sb.AppendLine("  SELECT");
            sb.AppendLine("    T25.CD_HANBAITEN");
            sb.AppendLine("  , T25.CD_RTT");
            sb.AppendLine("  , T25.DT_KENTI");
            sb.AppendLine("  , T25.KJ_RIKUSIM");
            sb.AppendLine("  , T25.KB_NOSYASYU");
            sb.AppendLine("  , T25.CD_NOGYOTAI");
            sb.AppendLine("  , T25.NO_NOSEIRI");
            sb.AppendLine("  , T25.KN_OKYAKUSE       --お客様名カナ姓");
            sb.AppendLine("  , T25.KN_OKYAKUME       --お客様名カナ名");
            sb.AppendLine("  , CASE  WHEN T25.FG_NEW = '1' THEN");
            sb.AppendLine("        CASE WHEN T25.CD_YOYAKU = 0 THEN '新規お客様' ELSE '予約お客様' END");
            sb.AppendLine("      ELSE T25.KJ_OKYAKUM END KJ_OKYAKUM --お客様名漢字");
            sb.AppendLine("  , NVL(NVL(T101P.MJ_MOKUP,V107.MJ_MOKUP),T25.MJ_UMOKUTEKI) MJ_UMOKUTEKI              --PC用目的名称★複数来店対応");
            sb.AppendLine("  FROM        --来店通知");
            sb.AppendLine("    TVWL225T T25");
            sb.AppendLine("  LEFT JOIN --受付後の来店目的");
            sb.AppendLine("    (");
            sb.AppendLine("      SELECT");
            sb.AppendLine("        T101.CD_HANBAITEN");
            sb.AppendLine("      , T101.CD_RTT");
            sb.AppendLine("      --目的名称の結合");
            sb.AppendLine("      , LISTAGG(T101.MJ_MOKUP,'/') WITHIN GROUP( order by M.KB_MOKUTEKI , TO_NUMBER(T101.CD_MOKUTEKI),T101.CD_YOYAKU )           MJ_MOKUP");
            sb.AppendLine("      FROM    TVWL101T T101");
            sb.AppendLine("        LEFT JOIN");
            sb.AppendLine("          TVWL221M M");
            sb.AppendLine("        ON      M.CD_HANBAITEN = T101.CD_HANBAITEN");
            sb.AppendLine("        AND     M.CD_KAISYA = T101.CD_KAISYA");
            sb.AppendLine("        AND     M.CD_TENPO  = T101.CD_TENPO");
            sb.AppendLine("        AND     M.CD_MOKUTEKI=T101.CD_MOKUTEKI");
            sb.AppendLine("      WHERE   T101.CD_STATUS      <> '01' --来店済み・退店");
            sb.AppendLine("      AND     T101.KB_DELETE      <> '1'  --削除されていない");
            sb.AppendLine("      AND     T101.CD_RTT         > 0");
            sb.AppendLine("      GROUP BY");
            sb.AppendLine("        T101.CD_HANBAITEN");
            sb.AppendLine("      , T101.CD_RTT");
            sb.AppendLine("    ) T101P");
            sb.AppendLine("  ON  T25.CD_HANBAITEN = T101P.CD_HANBAITEN");
            sb.AppendLine("  AND T25.CD_RTT = T101P.CD_RTT");
            sb.AppendLine("  LEFT JOIN --今日の受付前目的");
            sb.AppendLine("    (");
            sb.AppendLine("      SELECT");
            sb.AppendLine("          V107.CD_HANBAITEN");
            sb.AppendLine("      ,   V107.CD_KAISYA");
            sb.AppendLine("      ,   V107.CD_TENPO");
            sb.AppendLine("      ,   V107.CD_VCL");
            sb.AppendLine("      ,   V107.CD_CSTMR");
            sb.AppendLine("      ,   V107.DT_RAITEN");
            sb.AppendLine("      --目的名称の結合");
            sb.AppendLine("      ,   LISTAGG(V107.MJ_MOKUP,'/') WITHIN GROUP( order by M.KB_MOKUTEKI, TO_NUMBER(V107.CD_MOKUTEKI) ,V107.CD_YOYAKU) MJ_MOKUP");
            sb.AppendLine("      FROM (");
            sb.AppendLine("        SELECT");
            sb.AppendLine("            T101.CD_HANBAITEN");
            sb.AppendLine("        ,   T101.CD_KAISYA");
            sb.AppendLine("        ,   T101.CD_TENPO");
            sb.AppendLine("        ,   T101.CD_VCL");
            sb.AppendLine("        ,   T101.CD_CSTMR");
            sb.AppendLine("        ,   T101.DT_YOYAKU  DT_RAITEN");
            sb.AppendLine("      --  ,   T101.TM_YOTEI   TM_RAITEN");
            sb.AppendLine("        ,   T101.CD_YOYAKU");
            sb.AppendLine("        ,   T101.CD_MOKUTEKI");
            sb.AppendLine("        ,   T101.MJ_MOKUP");
            sb.AppendLine("      FROM");
            sb.AppendLine("        TVWL101T T101");
            sb.AppendLine("      INNER JOIN  --当日直近の来店予定に絞り込む");
            sb.AppendLine("    (");
            sb.AppendLine("      SELECT");
            sb.AppendLine("          T101.CD_HANBAITEN");
            sb.AppendLine("      ,   T101.CD_KAISYA");
            sb.AppendLine("      ,   T101.CD_TENPO");
            sb.AppendLine("      ,   T101.CD_VCL");
            sb.AppendLine("      ,   T101.CD_CSTMR");
            sb.AppendLine("      ,   T101.DT_YOYAKU  DT_RAITEN");
            sb.AppendLine("      ,   MIN(T101.TM_YOTEI)  TM_RAITEN");
            sb.AppendLine("      ,   MIN(T101.DT_SAKUSEI ) DT_SAKUSEI");
            sb.AppendLine("      FROM");
            sb.AppendLine("        TVWL101T T101");
            sb.AppendLine("      WHERE");
            sb.AppendLine("        T101.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD')");
            sb.AppendLine("      AND T101.CD_STATUS = '01'");
            sb.AppendLine("      AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
            sb.AppendLine("      GROUP BY");
            sb.AppendLine("          T101.CD_HANBAITEN");
            sb.AppendLine("      ,   T101.CD_KAISYA");
            sb.AppendLine("      ,   T101.CD_TENPO");
            sb.AppendLine("      ,   T101.CD_VCL");
            sb.AppendLine("      ,   T101.CD_CSTMR");
            sb.AppendLine("      ,   T101.DT_YOYAKU");
            sb.AppendLine("    ) TGT");
            sb.AppendLine("  ON  T101.CD_HANBAITEN   = TGT.CD_HANBAITEN");
            sb.AppendLine("  AND T101.CD_KAISYA      = TGT.CD_KAISYA");
            sb.AppendLine("  AND T101.CD_TENPO       = TGT.CD_TENPO");
            sb.AppendLine("  AND T101.CD_VCL         = TGT.CD_VCL");
            sb.AppendLine("  AND T101.CD_CSTMR       = TGT.CD_CSTMR");
            sb.AppendLine("  AND T101.DT_YOYAKU      = TGT.DT_RAITEN");
            sb.AppendLine("  AND T101.TM_YOTEI       = TGT.TM_RAITEN");
            sb.AppendLine("  WHERE   --ワークに無いものに絞る");
            sb.AppendLine("    NOT EXISTS(");
            sb.AppendLine("      SELECT 1 FROM TVWL106T TW");
            sb.AppendLine("      WHERE TW.CD_HANBAITEN = T101.CD_HANBAITEN");
            sb.AppendLine("       AND  TW.CD_YOYAKU = T101.CD_YOYAKU)");
            sb.AppendLine("  AND NOT EXISTS(");
            sb.AppendLine("        SELECT 1 FROM TVWL225T T25");
            sb.AppendLine("        WHERE   T25.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("         AND    T25.CD_KAISYA   = :CD_KAISYA");
            sb.AppendLine("         AND    T25.CD_TENPO    =:CD_TENPO");
            sb.AppendLine("         AND    T25.CD_CSTMR    = T101.CD_CSTMR");
            sb.AppendLine("         AND    T25.CD_VCL      = T101.CD_VCL");
            sb.AppendLine("         AND    T25.DT_KENTI    BETWEEN TRUNC(SYSDATE) AND SYSDATE");
            sb.AppendLine("         AND    TGT.DT_SAKUSEI > T25.DT_SAKUSEI");
            sb.AppendLine("         AND    T25.CD_UKEST    IN( '00','10','20')");
            sb.AppendLine("    )");
            sb.AppendLine("  AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
            sb.AppendLine("  AND T101.CD_STATUS <> '04'");
            sb.AppendLine("  UNION ALL");
            sb.AppendLine("  SELECT");
            sb.AppendLine("      T106.CD_HANBAITEN");
            sb.AppendLine("  ,   T106.CD_KAISYA");
            sb.AppendLine("  ,   T106.CD_TENPO");
            sb.AppendLine("  ,   T106.CD_VCL");
            sb.AppendLine("  ,   T106.CD_CSTMR");
            sb.AppendLine("  ,   T106.DT_RAITEN");
            sb.AppendLine("  --  ,   T106.TM_RAITEN");
            sb.AppendLine("  ,   T106.CD_YOYAKU");
            sb.AppendLine("  ,   T106.CD_MOKUTEKI");
            sb.AppendLine("  ,   T106.MJ_MOKUP");
            sb.AppendLine("  FROM");
            sb.AppendLine("    TVWL106T T106");
            sb.AppendLine("  WHERE");
            sb.AppendLine("    T106.DT_RAITEN = TO_CHAR(SYSDATE,'YYYYMMDD')");
            sb.AppendLine("  AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)");
            sb.AppendLine("  )V107");
            sb.AppendLine("  LEFT JOIN");
            sb.AppendLine("    TVWL221M M");
            sb.AppendLine("  ON     M.CD_HANBAITEN = V107.CD_HANBAITEN");
            sb.AppendLine("  AND    M.CD_KAISYA = V107.CD_KAISYA");
            sb.AppendLine("  AND    M.CD_TENPO= V107.CD_TENPO");
            sb.AppendLine("  AND    M.CD_MOKUTEKI= V107.CD_MOKUTEKI");
            sb.AppendLine("  GROUP BY");
            sb.AppendLine("      V107.CD_HANBAITEN");
            sb.AppendLine("  ,   V107.CD_KAISYA");
            sb.AppendLine("  ,   V107.CD_TENPO");
            sb.AppendLine("  ,   V107.CD_VCL");
            sb.AppendLine("  ,   V107.CD_CSTMR");
            sb.AppendLine("  ,   V107.DT_RAITEN");
            sb.AppendLine(")  V107");
            sb.AppendLine("  ON  T25.CD_HANBAITEN = V107.CD_HANBAITEN");
            sb.AppendLine("  AND T25.CD_KAISYA   = V107.CD_KAISYA");
            sb.AppendLine("  AND T25.CD_TENPO    = V107.CD_TENPO");
            sb.AppendLine("  AND T25.CD_VCL      = V107.CD_VCL");
            sb.AppendLine("  AND T25.CD_CSTMR    = V107.CD_CSTMR");
            sb.AppendLine("  AND T25.DT_KENTI    BETWEEN TO_DATE(V107.DT_RAITEN,'YYYYMMDD') AND TO_DATE(V107.DT_RAITEN || '235959','YYYYMMDDHH24MISS')");
            sb.AppendLine("  WHERE");
            sb.AppendLine("    --当日の来店通知");
            sb.AppendLine("    --又は、過去受付完了または退店している来店通知");
            sb.AppendLine("    T25.DT_KENTI >=  TRUNC(SYSDATE-90)");
            sb.AppendLine(")L240V");
            sb.AppendLine("     ON L310T.CD_HANBAITEN = L240V.CD_HANBAITEN ");
            sb.AppendLine("    AND L310T.CD_RTT = L240V.CD_RTT   ");
            sb.AppendLine("  LEFT JOIN TVWL301M L301M   -- 店内エリアマスタ    ");
            sb.AppendLine("     ON L310T.CD_HANBAITEN = L301M.CD_HANBAITEN     ");
            sb.AppendLine("    AND L310T.CD_KAISYA = L301M.CD_KAISYA           ");
            sb.AppendLine("    AND L310T.CD_TENPO  = L301M.CD_TENPO            ");
            sb.AppendLine("    AND L310T.CD_TAREA  = L301M.CD_TAREA            ");
            sb.AppendLine("  LEFT JOIN TVWL302M L302M   -- 店内テーブルマスタ  ");
            sb.AppendLine("     ON L310T.CD_HANBAITEN = L302M.CD_HANBAITEN     ");
            sb.AppendLine("    AND L310T.CD_KAISYA = L302M.CD_KAISYA           ");
            sb.AppendLine("    AND L310T.CD_TENPO  = L302M.CD_TENPO            ");
            sb.AppendLine("    AND L310T.CD_TAREA  = L302M.CD_TAREA            ");
            sb.AppendLine("    AND L310T.CD_TABLENO  = L302M.CD_TABLENO        ");
            sb.AppendLine("  LEFT JOIN TVWL316M L316M   -- 店内フロアマスタ    ");
            sb.AppendLine("     ON L301M.CD_HANBAITEN = L316M.CD_HANBAITEN     ");
            sb.AppendLine("    AND L301M.CD_KAISYA = L316M.CD_KAISYA           ");
            sb.AppendLine("    AND L301M.CD_TENPO  = L316M.CD_TENPO            ");
            sb.AppendLine("    AND L301M.CD_TFLOOR = L316M.CD_TFLOOR           ");
            sb.AppendLine("  LEFT JOIN TVWL315M L315M   -- タブ                ");
            sb.AppendLine("     ON L316M.CD_HANBAITEN = L315M.CD_HANBAITEN     ");
            sb.AppendLine("    AND L316M.CD_KAISYA = L315M.CD_KAISYA           ");
            sb.AppendLine("    AND L316M.CD_TENPO  = L315M.CD_TENPO            ");
            sb.AppendLine("    AND L316M.CD_VTAB = L315M.CD_VTAB               ");
            sb.AppendLine("  LEFT JOIN TVWL315M L315M_T   -- タブ(退店)        ");
            sb.AppendLine("     ON L316M.CD_HANBAITEN = L315M_T.CD_HANBAITEN   ");
            sb.AppendLine("    AND L316M.CD_KAISYA = L315M_T.CD_KAISYA         ");
            sb.AppendLine("    AND L316M.CD_TENPO  = L315M_T.CD_TENPO          ");
            sb.AppendLine("    AND L315M_T.KB_VTAB = :KB_VTAB_TAITEN           ");
            sb.AppendLine("  LEFT JOIN                                         ");
            sb.AppendLine("  (                                                 ");
            sb.AppendLine("      SELECT TVWL312M.CD_HANBAITEN                  ");
            sb.AppendLine("           , TVWL312M.CD_KAISYA                     ");
            sb.AppendLine("           , TVWL312M.CD_TENPO                      ");
            sb.AppendLine("           , TVWL312M.CD_TFLOOR                     ");
            sb.AppendLine("           , TVWL312M.CD_TAREA                      ");
            sb.AppendLine("           , TVWL312M.CD_VLAYOUT                    ");
            sb.AppendLine("        FROM TVWL312M                               ");
            sb.AppendLine("    GROUP BY TVWL312M.CD_HANBAITEN                  ");
            sb.AppendLine("           , TVWL312M.CD_KAISYA                     ");
            sb.AppendLine("           , TVWL312M.CD_TENPO                      ");
            sb.AppendLine("           , TVWL312M.CD_TFLOOR                     ");
            sb.AppendLine("           , TVWL312M.CD_TAREA                      ");
            sb.AppendLine("           , TVWL312M.CD_VLAYOUT                    ");
            sb.AppendLine("  ) L312M                                           ");
            sb.AppendLine("     ON L312M.CD_HANBAITEN = L310T.CD_HANBAITEN ");
            sb.AppendLine("    AND L312M.CD_KAISYA = L310T.CD_KAISYA ");
            sb.AppendLine("    AND L312M.CD_TENPO  = L310T.CD_TENPO  ");
            sb.AppendLine("    AND L312M.CD_TFLOOR = L301M.CD_TFLOOR ");
            sb.AppendLine("    AND L312M.CD_TAREA  = L310T.CD_TAREA  ");
            sb.AppendLine("  WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("    AND L310T.CD_KAISYA = :CD_KAISYA      ");
            sb.AppendLine("    AND L310T.CD_TENPO  = :CD_TENPO       ");
            sb.AppendLine("    AND L310T.KB_RCHIP  = :KB_RCHIP       ");
            sb.AppendLine("    AND L310T.KB_DELETE = :KB_DELETE      ");
            sb.AppendLine("    AND (L310T.DT_SAKUSEI >= :DT_SAKUSEI_DAY ");
            sb.AppendLine("         OR ( L310T.DD_TAITEN IS NULL AND L301M.KB_TAREA = :KB_TAREA_OUT)           ");
            sb.AppendLine("         OR ( L310T.DD_TAITEN IS NOT NULL AND L310T.DD_TAITEN >= :DT_SAKUSEI_DAY))           ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                switch (mode)
                {
                    case SearchMode.CstmrName:
                        if (isKanji == true)
                        {
                            sb.AppendLine("   AND L240V.KJ_OKYAKUM   LIKE :KJ_OKYAKUM   ");
                        }
                        else
                        {
                            sb.AppendLine("   AND (L240V.KN_OKYAKUSE   LIKE :KJ_OKYAKUM ");
                            sb.AppendLine("   OR L240V.KN_OKYAKUME   LIKE :KJ_OKYAKUM ) ");
                        }
                        cmd.Add(":KJ_OKYAKUM",  searchKey + "%");
                        break;

                    case SearchMode.NoSeiri:
                        sb.AppendLine("   AND L240V.NO_NOSEIRI LIKE :NO_NOSEIRI ");
                        cmd.Add(":NO_NOSEIRI",  searchKey);
                        break;
                }
                sb.AppendLine("ORDER BY L240V.DT_KENTI DESC");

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
