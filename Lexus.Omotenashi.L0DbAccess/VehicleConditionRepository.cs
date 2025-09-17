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
    public class VehicleConditionRepository : BaseRepository, IVehicleConditionRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VehicleConditionRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        public enum ResevCancelDiv
        {
            WashNo,
            cdYoyaku,
            rttId
        }
        #endregion

        #region 来店情報取得
        /// <summary>
        /// 作業進捗予実の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="mokutekiCd"></param>
        /// <returns></returns>
        public WorkSequence_DTO GetWorkSequence(string kaisyaCd, string tenpoCd, decimal rttCd, string mokutekiCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                var sb = new StringBuilder();

                sb.AppendLine("-- 作業進捗予実の取得(AC9L30507)                       ");
                sb.AppendLine(" SELECT                                             ");
                sb.AppendLine("     PRESENT.CD_SMBYOYAKU     P_CD_SMBYOYAKU        ");
                sb.AppendLine("   , PRESENT.CD_UMOKUTEKI     P_CD_UMOKUTEKI        ");
                sb.AppendLine("   , PRESENT.DT_YOYAKU        P_DT_YOYAKU           ");
                sb.AppendLine("   , PRESENT.TM_YOTEI         P_TM_YOTEI            ");
                sb.AppendLine("   , PRESENT.DD_SGYOST        P_DD_SGYOST           ");
                sb.AppendLine("   , PRESENT.TM_SGYOST        P_TM_SGYOST           ");
                sb.AppendLine("   , PRESENT.DD_SGYOED        P_DD_SGYOED           ");
                sb.AppendLine("   , PRESENT.TM_SGYOED        P_TM_SGYOED           ");
                sb.AppendLine("   , PRESENT.DD_HKYOTEI       P_DD_HKYOTEI          ");
                sb.AppendLine("   , PRESENT.TM_HKYOTEI       P_TM_HKYOTEI          ");
                sb.AppendLine("   , PRESENT.DD_UMODORI       P_DD_UMODORI          ");
                sb.AppendLine("   , PRESENT.TM_UMODORI       P_TM_UMODORI          ");
                sb.AppendLine("   , PRESENT.DD_WASHPLAN      P_DD_WASHPLAN         ");
                sb.AppendLine("   , PRESENT.DT_WORKCOMP      P_DT_WORKCOMP         ");
                sb.AppendLine("   , PRESENT.DT_KENTI         P_DT_KENTI            ");
                sb.AppendLine("   , PRESENT.CD_MAINTSTAT     P_CD_MAINTSTAT        ");
                sb.AppendLine("   , PRESENT.DT_MAINTST       P_DT_MAINTST          ");
                sb.AppendLine("   , PRESENT.DT_MAINTED       P_DT_MAINTED          ");
                sb.AppendLine("   , PRESENT.CD_WASHSTAT      P_CD_WASHSTAT         ");
                sb.AppendLine("   , PRESENT.DT_WASHST        P_DT_WASHST           ");
                sb.AppendLine("   , PRESENT.CD_WIPESTAT      P_CD_WIPESTAT         ");
                sb.AppendLine("   , PRESENT.DT_WIPEST        P_DT_WIPEST           ");
                sb.AppendLine("   , PRESENT.DT_WIPEED        P_DT_WIPEED           ");
                sb.AppendLine("   , PRESENT.DT_TAITEN        P_DT_TAITEN           ");
                sb.AppendLine("   , PRESENT.DT_DISABLED      P_DT_DISABLED         ");
                sb.AppendLine("   , PRESENT.KB_LINK          P_KB_LINK             ");
                sb.AppendLine("   , PRESENT.KB_RESERV        P_KB_RESERV           ");
                sb.AppendLine("   , OTHER.CD_SMBYOYAKU       O_CD_SMBYOYAKU        ");
                sb.AppendLine("   , OTHER.CD_UMOKUTEKI       O_CD_UMOKUTEKI        ");
                sb.AppendLine("   , OTHER.DT_YOYAKU          O_DT_YOYAKU           ");
                sb.AppendLine("   , OTHER.TM_YOTEI           O_TM_YOTEI            ");
                sb.AppendLine("   , OTHER.DD_SGYOST          O_DD_SGYOST           ");
                sb.AppendLine("   , OTHER.TM_SGYOST          O_TM_SGYOST           ");
                sb.AppendLine("   , OTHER.DD_SGYOED          O_DD_SGYOED           ");
                sb.AppendLine("   , OTHER.TM_SGYOED          O_TM_SGYOED           ");
                sb.AppendLine("   , OTHER.DD_HKYOTEI         O_DD_HKYOTEI          ");
                sb.AppendLine("   , OTHER.TM_HKYOTEI         O_TM_HKYOTEI          ");
                sb.AppendLine("   , OTHER.DD_UMODORI         O_DD_UMODORI          ");
                sb.AppendLine("   , OTHER.TM_UMODORI         O_TM_UMODORI          ");
                sb.AppendLine("   , OTHER.DD_WASHPLAN        O_DD_WASHPLAN         ");
                sb.AppendLine("   , OTHER.DT_WORKCOMP        O_DT_WORKCOMP         ");
                sb.AppendLine("   , OTHER.DT_KENTI           O_DT_KENTI            ");
                sb.AppendLine("   , OTHER.CD_MAINTSTAT       O_CD_MAINTSTAT        ");
                sb.AppendLine("   , OTHER.DT_MAINTST         O_DT_MAINTST          ");
                sb.AppendLine("   , OTHER.DT_MAINTED         O_DT_MAINTED          ");
                sb.AppendLine("   , OTHER.CD_WASHSTAT        O_CD_WASHSTAT         ");
                sb.AppendLine("   , OTHER.DT_WASHST          O_DT_WASHST           ");
                sb.AppendLine("   , OTHER.CD_WIPESTAT        O_CD_WIPESTAT         ");
                sb.AppendLine("   , OTHER.DT_WIPEST          O_DT_WIPEST           ");
                sb.AppendLine("   , OTHER.DT_WIPEED          O_DT_WIPEED           ");
                sb.AppendLine("   , OTHER.DT_TAITEN          O_DT_TAITEN           ");
                sb.AppendLine("   , OTHER.DT_DISABLED        O_DT_DISABLED         ");
                sb.AppendLine("   , OTHER.KB_LINK            O_KB_LINK             ");
                sb.AppendLine("   , OTHER.KB_RESERV          O_KB_RESERV           ");
                sb.AppendLine(" FROM                                               ");
                sb.AppendLine(" (SELECT                                            ");
                sb.AppendLine("     L101T.CD_SMBYOYAKU                             ");
                sb.AppendLine("   , L240V.CD_UMOKUTEKI                             ");
                sb.AppendLine("   , L240V.DT_YOYAKU                                ");
                sb.AppendLine("   , L240V.TM_YOTEI                                 ");
                sb.AppendLine("   , L101T.DD_SGYOST                                ");
                sb.AppendLine("   , L101T.TM_SGYOST                                ");
                sb.AppendLine("   , L101T.DD_SGYOED                                ");
                sb.AppendLine("   , L101T.TM_SGYOED                                ");
                sb.AppendLine("   , L240V.DD_HKYOTEI                               ");
                sb.AppendLine("   , L240V.TM_HKYOTEI                               ");
                sb.AppendLine("   , L240V.DD_UMODORI                               ");
                sb.AppendLine("   , L240V.TM_UMODORI                               ");
                sb.AppendLine("   , L315T.DD_WASHPLAN                              ");
                sb.AppendLine("   , L315T.DT_WORKCOMP                              ");
                sb.AppendLine("   , L240V.DT_KENTI                                 ");
                sb.AppendLine("   , L313T.CD_MAINTSTAT                             ");
                sb.AppendLine("   , L313T.DT_MAINTST                               ");
                sb.AppendLine("   , L313T.DT_MAINTED                               ");
                sb.AppendLine("   , L313T.CD_WASHSTAT                              ");
                sb.AppendLine("   , L313T.DT_WASHST                                ");
                sb.AppendLine("   , L313T.CD_WIPESTAT                              ");
                sb.AppendLine("   , L313T.DT_WIPEST                                ");
                sb.AppendLine("   , L313T.DT_WIPEED                                ");
                sb.AppendLine("   , L310T.DD_TAITEN AS DT_TAITEN                   ");
                sb.AppendLine("   , L315T.DT_DISABLED                              ");
                sb.AppendLine("   , L315T.KB_LINK                                  ");
                sb.AppendLine("   , L315T.KB_RESERV                                ");
                sb.AppendLine("   FROM   (                             ");
                sb.AppendLine("  SELECT");
                sb.AppendLine("  T25.CD_HANBAITEN,");
                sb.AppendLine("  T25.CD_RTT,");
                sb.AppendLine("  T25.CD_KAISYA,");
                sb.AppendLine("  T25.CD_TENPO,");
                sb.AppendLine("  T25.CD_VCL,");
                sb.AppendLine("  T25.CD_CSTMR,");
                sb.AppendLine("  T25.DT_KENTI,");
                sb.AppendLine("  NVL(T25.CD_YOYAKU, 0) CD_YOYAKU,");
                sb.AppendLine("  T01.DT_YOYAKU,  -- 予約日");
                sb.AppendLine("  T01.TM_YOTEI,   -- 予約時間");
                sb.AppendLine("  NVL(NVL(T101P.DD_HKYOTEI, V107.DD_HKYOTEI), T25.DD_SGYOED) DD_HKYOTEI,  -- 引渡し予定日 予定無ければ作業完了日時");
                sb.AppendLine("  NVL(NVL(T101P.TM_HKYOTEI, V107.TM_HKYOTEI), T25.TM_SGYOED) TM_HKYOTEI,  -- 引渡し予定時 予定無ければ作業完了日時");
                sb.AppendLine("  -- 来店目的");
                sb.AppendLine("  NVL(NVL(T101P.CD_MOKUTEKI, V107.CD_MOKUTEKI), T25.CD_UMOKUTEKI) CD_UMOKUTEKI,  -- 受付時目的コード");
                sb.AppendLine("  ----------------------------------------------------------------------");
                sb.AppendLine("  CASE ");
                sb.AppendLine("    WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.DD_UMODORI");
                sb.AppendLine("    WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.DD_UMODORI");
                sb.AppendLine("    ELSE '' ");
                sb.AppendLine("  END DD_UMODORI,  -- 外出時のみ取得");
                sb.AppendLine("  CASE ");
                sb.AppendLine("    WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.TM_UMODORI");
                sb.AppendLine("    WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.TM_UMODORI");
                sb.AppendLine("    ELSE '' ");
                sb.AppendLine("  END TM_UMODORI  -- 外出時のみ取得");
                sb.AppendLine(" FROM -- 来店通知");
                sb.AppendLine("  TVWL225T T25");
                sb.AppendLine(" LEFT JOIN");
                sb.AppendLine("  TVWL101T T01 -- 予約リスト");
                sb.AppendLine("  ON T25.CD_HANBAITEN = T01.CD_HANBAITEN");
                sb.AppendLine("  AND T25.CD_YOYAKU = T01.CD_YOYAKU");
                sb.AppendLine("  AND T25.CD_KAISYA = T01.CD_KAISYA");
                sb.AppendLine("  AND T25.CD_TENPO = T01.CD_TENPO");
                sb.AppendLine("/****************************************");
                sb.AppendLine("  来店目的 ");
                sb.AppendLine("  受付前後の判定：予定リスト(101T)の来店通知IDは受付後に設定される");
                sb.AppendLine("****************************************/");
                sb.AppendLine(" LEFT JOIN -- 受付後の来店目的");
                sb.AppendLine("  (");
                sb.AppendLine("    SELECT");
                sb.AppendLine("      T101.CD_HANBAITEN,");
                sb.AppendLine("      T101.CD_RTT,");
                sb.AppendLine("      -- 最優先目的の決定");
                sb.AppendLine("      MIN(T101.CD_MOKUTEKI) KEEP (DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI, TO_NUMBER(T101.CD_MOKUTEKI), T101.CD_YOYAKU) CD_MOKUTEKI,");
                sb.AppendLine("      -- 引渡し時間");
                sb.AppendLine("      MAX(T101.DD_HKYOTEI) DD_HKYOTEI,");
                sb.AppendLine("      MAX(T101.TM_HKYOTEI) TM_HKYOTEI");
                sb.AppendLine("    FROM TVWL101T T101");
                sb.AppendLine("    LEFT JOIN TVWL221M M");
                sb.AppendLine("    ON T101.CD_HANBAITEN = M.CD_HANBAITEN");
                sb.AppendLine("    AND T101.CD_KAISYA = M.CD_KAISYA");
                sb.AppendLine("    AND T101.CD_TENPO = M.CD_TENPO");
                sb.AppendLine("    AND T101.CD_MOKUTEKI = M.CD_MOKUTEKI");
                sb.AppendLine("    WHERE");
                sb.AppendLine("      T101.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("      AND T101.CD_STATUS <> '01' -- 来店済み・退店");
                sb.AppendLine("      AND T101.KB_DELETE <> '1' -- 削除されていない");
                sb.AppendLine("      AND T101.CD_RTT > 0");
                sb.AppendLine("    GROUP BY");
                sb.AppendLine("      T101.CD_HANBAITEN");
                sb.AppendLine("      , T101.CD_RTT");
                sb.AppendLine("  ) T101P");
                sb.AppendLine(" ON T25.CD_HANBAITEN = T101P.CD_HANBAITEN");
                sb.AppendLine(" AND T25.CD_RTT = T101P.CD_RTT");
                sb.AppendLine(" LEFT JOIN -- 今日の受付前目的");
                sb.AppendLine("  (");
                sb.AppendLine("    SELECT");
                sb.AppendLine("      V107.CD_HANBAITEN,");
                sb.AppendLine("      V107.CD_KAISYA,");
                sb.AppendLine("      V107.CD_TENPO,");
                sb.AppendLine("      V107.CD_VCL,");
                sb.AppendLine("      V107.CD_CSTMR,");
                sb.AppendLine("      V107.DT_RAITEN,");
                sb.AppendLine("      -- 最優先目的の決定");
                sb.AppendLine("      MIN(V107.CD_MOKUTEKI) KEEP (DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI, TO_NUMBER(V107.CD_MOKUTEKI), V107.CD_YOYAKU) CD_MOKUTEKI,");
                sb.AppendLine("      -- 引渡し時間");
                sb.AppendLine("      MAX(V107.DD_HKYOTEI) DD_HKYOTEI,");
                sb.AppendLine("      MAX(V107.TM_HKYOTEI) TM_HKYOTEI");
                sb.AppendLine("    FROM");
                sb.AppendLine("      (");
                sb.AppendLine("        SELECT");
                sb.AppendLine("          T101.CD_HANBAITEN,");
                sb.AppendLine("          T101.CD_KAISYA,");
                sb.AppendLine("          T101.CD_TENPO,");
                sb.AppendLine("          T101.CD_VCL,");
                sb.AppendLine("          T101.CD_CSTMR,");
                sb.AppendLine("          T101.DT_YOYAKU DT_RAITEN,");
                sb.AppendLine("          T101.CD_YOYAKU,");
                sb.AppendLine("          T101.CD_MOKUTEKI,");
                sb.AppendLine("          T101.MJ_MOKUP,");
                sb.AppendLine("          T101.DD_HKYOTEI,");
                sb.AppendLine("          T101.TM_HKYOTEI");
                sb.AppendLine("        FROM");
                sb.AppendLine("          TVWL101T T101");
                sb.AppendLine("        INNER JOIN -- 当日直近の来店予定に絞り込む");
                sb.AppendLine("          (");
                sb.AppendLine("            SELECT");
                sb.AppendLine("              T101.CD_HANBAITEN,");
                sb.AppendLine("              T101.CD_KAISYA,");
                sb.AppendLine("              T101.CD_TENPO,");
                sb.AppendLine("              T101.CD_VCL,");
                sb.AppendLine("              T101.CD_CSTMR,");
                sb.AppendLine("              T101.DT_YOYAKU DT_RAITEN,");
                sb.AppendLine("              MIN(T101.TM_YOTEI) TM_RAITEN,");
                sb.AppendLine("              MIN(T101.DT_SAKUSEI) DT_SAKUSEI");
                sb.AppendLine("            FROM");
                sb.AppendLine("              TVWL101T T101");
                sb.AppendLine("            WHERE");
                sb.AppendLine("              T101.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("              AND T101.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sb.AppendLine("              AND T101.CD_STATUS = '01'");
                sb.AppendLine("              AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sb.AppendLine("            GROUP BY");
                sb.AppendLine("              T101.CD_HANBAITEN,");
                sb.AppendLine("              T101.CD_KAISYA,");
                sb.AppendLine("              T101.CD_TENPO,");
                sb.AppendLine("              T101.CD_VCL,");
                sb.AppendLine("              T101.CD_CSTMR,");
                sb.AppendLine("              T101.DT_YOYAKU");
                sb.AppendLine("          ) TGT");
                sb.AppendLine("        ON T101.CD_HANBAITEN = TGT.CD_HANBAITEN");
                sb.AppendLine("        AND T101.CD_KAISYA = TGT.CD_KAISYA");
                sb.AppendLine("        AND T101.CD_TENPO = TGT.CD_TENPO");
                sb.AppendLine("        AND T101.CD_VCL = TGT.CD_VCL");
                sb.AppendLine("        AND T101.CD_CSTMR = TGT.CD_CSTMR");
                sb.AppendLine("        AND T101.DT_YOYAKU = TGT.DT_RAITEN");
                sb.AppendLine("        AND T101.TM_YOTEI = TGT.TM_RAITEN");
                sb.AppendLine("  LEFT JOIN TVWL106T TW ON TW.CD_HANBAITEN = T101.CD_HANBAITEN AND TW.CD_YOYAKU = T101.CD_YOYAKU");
                sb.AppendLine("  LEFT JOIN TVWL225T T25 ON ");
                sb.AppendLine("    T25.CD_HANBAITEN = T101.CD_HANBAITEN");
                sb.AppendLine("    AND T25.CD_KAISYA = T101.CD_KAISYA");
                sb.AppendLine("    AND T25.CD_TENPO = T101.CD_TENPO");
                sb.AppendLine("    AND T25.CD_VCL = T101.CD_VCL");
                sb.AppendLine("    AND T25.CD_CSTMR = T101.CD_CSTMR");
                sb.AppendLine("    AND T25.DT_KENTI BETWEEN TRUNC(SYSDATE) AND SYSDATE");
                sb.AppendLine("    AND TGT.DT_SAKUSEI > T25.DT_SAKUSEI");
                sb.AppendLine("    AND T25.CD_UKEST IN ('00', '10', '20')");
                sb.AppendLine("  WHERE ");
                sb.AppendLine("    -- ワークに無いものに絞る");
                sb.AppendLine("    TW.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("    AND TW.CD_YOYAKU IS NULL");
                sb.AppendLine("    AND T25.CD_KAISYA IS NULL");
                sb.AppendLine("    AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sb.AppendLine("    AND T101.CD_STATUS <> '04'");
                sb.AppendLine("  UNION ALL");
                sb.AppendLine("  SELECT");
                sb.AppendLine("    T106.CD_HANBAITEN");
                sb.AppendLine("    , T106.CD_KAISYA");
                sb.AppendLine("    , T106.CD_TENPO");
                sb.AppendLine("    , T106.CD_VCL");
                sb.AppendLine("    , T106.CD_CSTMR");
                sb.AppendLine("    , T106.DT_RAITEN");
                sb.AppendLine("    , T106.CD_YOYAKU");
                sb.AppendLine("    , T106.CD_MOKUTEKI");
                sb.AppendLine("    , T106.MJ_MOKUP");
                sb.AppendLine("    , T106.DD_HKYOTEI");
                sb.AppendLine("    , T106.TM_HKYOTEI");
                sb.AppendLine("  FROM");
                sb.AppendLine("    TVWL106T T106");
                sb.AppendLine("  WHERE");
                sb.AppendLine("    T106.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("    AND T106.DT_RAITEN = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sb.AppendLine("    AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)");
                sb.AppendLine("  ) V107");
                sb.AppendLine("    LEFT JOIN TVWL221M M");
                sb.AppendLine("    ON V107.CD_HANBAITEN = M.CD_HANBAITEN");
                sb.AppendLine("    AND V107.CD_KAISYA = M.CD_KAISYA");
                sb.AppendLine("    AND V107.CD_TENPO = M.CD_TENPO");
                sb.AppendLine("    AND V107.CD_MOKUTEKI = M.CD_MOKUTEKI");
                sb.AppendLine("    GROUP BY");
                sb.AppendLine("      V107.CD_HANBAITEN,");
                sb.AppendLine("      V107.CD_KAISYA,");
                sb.AppendLine("      V107.CD_TENPO,");
                sb.AppendLine("      V107.CD_VCL,");
                sb.AppendLine("      V107.CD_CSTMR,");
                sb.AppendLine("      V107.DT_RAITEN");
                sb.AppendLine("  ) V107");
                sb.AppendLine(" ON T25.CD_HANBAITEN = V107.CD_HANBAITEN");
                sb.AppendLine(" AND T25.CD_KAISYA = V107.CD_KAISYA");
                sb.AppendLine(" AND T25.CD_TENPO = V107.CD_TENPO");
                sb.AppendLine(" AND T25.CD_VCL = V107.CD_VCL");
                sb.AppendLine(" AND T25.CD_CSTMR = V107.CD_CSTMR");
                sb.AppendLine(" AND T25.DT_KENTI BETWEEN TO_DATE(V107.DT_RAITEN,'YYYYMMDD') AND TO_DATE(V107.DT_RAITEN || '235959','YYYYMMDDHH24MISS')");
                sb.AppendLine(" WHERE");
                sb.AppendLine("  -- 当日の来店通知");
                sb.AppendLine("  -- 又は、過去受付完了または退店している来店通知");
                sb.AppendLine("  T25.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND T25.DT_KENTI >= TRUNC(SYSDATE-90)");
                sb.AppendLine("  ) L240V  ");
                sb.AppendLine("    LEFT JOIN TVWL310T L310T                        ");
                sb.AppendLine("           ON L240V.CD_HANBAITEN   = L310T.CD_HANBAITEN   ");
                sb.AppendLine("          AND L240V.CD_KAISYA   = L310T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_TENPO    = L310T.CD_TENPO    ");
                sb.AppendLine("          AND L240V.CD_RTT      = L310T.CD_RTT      ");
                sb.AppendLine("          AND L310T.KB_RCHIP    = :KB_RCHIP_PARENT  ");
                sb.AppendLine("    LEFT JOIN TVWL313T L313T                        ");
                sb.AppendLine("           ON L240V.CD_HANBAITEN   = L313T.CD_HANBAITEN   ");
                sb.AppendLine("          AND L240V.CD_KAISYA   = L313T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_VCL     = L313T.CD_VCL       ");
                sb.AppendLine("          AND (L240V.CD_RTT     = L313T.CD_RTT      ");
                sb.AppendLine("            OR L240V.CD_RTT     = L313T.CD_RTTOLD ) ");
                sb.AppendLine("    LEFT JOIN TVWL315T L315T                        ");
                sb.AppendLine("           ON L313T.CD_HANBAITEN   = L315T.CD_HANBAITEN   ");
                sb.AppendLine("          AND L313T.CD_KAISYA   = L315T.CD_KAISYA   ");
                sb.AppendLine("          AND L313T.CD_TENPO    = L315T.CD_TENPO    ");
                sb.AppendLine("          AND L313T.DD_WASHPLAN = L315T.DD_WASHPLAN ");
                sb.AppendLine("          AND L313T.NO_WASH     = L315T.NO_WASH     ");
                sb.AppendLine("          AND L315T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("    LEFT JOIN TVWL101T L101T                        ");
                sb.AppendLine("           ON L240V.CD_HANBAITEN   = L101T.CD_HANBAITEN   ");
                sb.AppendLine("          AND L240V.CD_YOYAKU   = L101T.CD_YOYAKU   ");
                sb.AppendLine("          AND L101T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("  WHERE L240V.CD_HANBAITEN    = :CD_HANBAITEN             ");
                sb.AppendLine("    AND L240V.CD_KAISYA    = :CD_KAISYA             ");
                sb.AppendLine("    AND L240V.CD_TENPO     = :CD_TENPO              ");
                sb.AppendLine("    AND L240V.CD_RTT       = :CD_RTT                ");
                sb.AppendLine("    AND L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI          ");
                sb.AppendLine("    ) PRESENT                                       ");
                sb.AppendLine(" LEFT JOIN                                          ");
                sb.AppendLine(" (SELECT                                            ");
                sb.AppendLine("     L101T.CD_HANBAITEN                             ");
                sb.AppendLine("   , L101T.CD_SMBYOYAKU                             ");
                sb.AppendLine("   , L240V.CD_UMOKUTEKI                             ");
                sb.AppendLine("   , L240V.DT_YOYAKU                                ");
                sb.AppendLine("   , L240V.TM_YOTEI                                 ");
                sb.AppendLine("   , L101T.DD_SGYOST                                ");
                sb.AppendLine("   , L101T.TM_SGYOST                                ");
                sb.AppendLine("   , L101T.DD_SGYOED                                ");
                sb.AppendLine("   , L101T.TM_SGYOED                                ");
                sb.AppendLine("   , L240V.DD_HKYOTEI                               ");
                sb.AppendLine("   , L240V.TM_HKYOTEI                               ");
                sb.AppendLine("   , L240V.DD_UMODORI                               ");
                sb.AppendLine("   , L240V.TM_UMODORI                               ");
                sb.AppendLine("   , L315T.DD_WASHPLAN                              ");
                sb.AppendLine("   , L315T.DT_WORKCOMP                              ");
                sb.AppendLine("   , L240V.DT_KENTI                                 ");
                sb.AppendLine("   , L313T.CD_MAINTSTAT                             ");
                sb.AppendLine("   , L313T.DT_MAINTST                               ");
                sb.AppendLine("   , L313T.DT_MAINTED                               ");
                sb.AppendLine("   , L313T.CD_WASHSTAT                              ");
                sb.AppendLine("   , L313T.DT_WASHST                                ");
                sb.AppendLine("   , L313T.CD_WIPESTAT                              ");
                sb.AppendLine("   , L313T.DT_WIPEST                                ");
                sb.AppendLine("   , L313T.DT_WIPEED                                ");
                sb.AppendLine("   , L310T.DD_TAITEN AS DT_TAITEN                   ");
                sb.AppendLine("   , L315T.DT_DISABLED                              ");
                sb.AppendLine("   , L315T.KB_LINK                                  ");
                sb.AppendLine("   , L315T.KB_RESERV                                ");
                sb.AppendLine("   FROM  (                             ");
                sb.AppendLine("  SELECT");
                sb.AppendLine("    T25.CD_HANBAITEN,");
                sb.AppendLine("    T25.CD_RTT,");
                sb.AppendLine("    T25.CD_KAISYA,");
                sb.AppendLine("    T25.CD_TENPO,");
                sb.AppendLine("    T25.CD_VCL,");
                sb.AppendLine("    T25.CD_CSTMR,");
                sb.AppendLine("    T25.DT_KENTI,");
                sb.AppendLine("    NVL(T25.CD_YOYAKU,0) CD_YOYAKU,");
                sb.AppendLine("    T01.DT_YOYAKU,  --予約日");
                sb.AppendLine("    T01.TM_YOTEI,   --予約時間");
                sb.AppendLine("    NVL(NVL(T101P.DD_HKYOTEI,V107.DD_HKYOTEI),T25.DD_SGYOED) DD_HKYOTEI,  --引渡し予定日　予定無ければ作業完了日時");
                sb.AppendLine("    NVL(NVL(T101P.TM_HKYOTEI,V107.TM_HKYOTEI),T25.TM_SGYOED) TM_HKYOTEI,  --引渡し予定時　予定無ければ作業完了日時");
                sb.AppendLine("    --来店目的");
                sb.AppendLine("    NVL(NVL(T101P.CD_MOKUTEKI ,V107.CD_MOKUTEKI),T25.CD_UMOKUTEKI) CD_UMOKUTEKI,  --受付時目的コード");
                sb.AppendLine("  ----------------------------------------------------------------------");
                sb.AppendLine("    CASE WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.DD_UMODORI");
                sb.AppendLine("         WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.DD_UMODORI");
                sb.AppendLine("    ELSE '' END DD_UMODORI,   --外出時のみ取得");
                sb.AppendLine("    CASE WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.TM_UMODORI");
                sb.AppendLine("         WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.TM_UMODORI");
                sb.AppendLine("    ELSE '' END TM_UMODORI   --外出時のみ取得");
                sb.AppendLine("  ----------------------------------------------------------------------");
                sb.AppendLine("  FROM        --来店通知");
                sb.AppendLine("    TVWL225T T25");
                sb.AppendLine("  LEFT JOIN");
                sb.AppendLine("    TVWL101T T01 --予約リスト");
                sb.AppendLine("  ON T25.CD_HANBAITEN = T01.CD_HANBAITEN");
                sb.AppendLine("  AND T25.CD_YOYAKU = T01.CD_YOYAKU");
                sb.AppendLine("  AND T25.CD_KAISYA = T01.CD_KAISYA");
                sb.AppendLine("  AND T25.CD_TENPO = T01.CD_TENPO");
                sb.AppendLine("  /****************************************");
                sb.AppendLine("  　来店目的");
                sb.AppendLine("    受付前後の判定：予定リスト(101T)の来店通知IDは受付後に設定される");
                sb.AppendLine("  *****************************************/");
                sb.AppendLine("  LEFT JOIN --受付後の来店目的");
                sb.AppendLine("    (");
                sb.AppendLine("        SELECT");
                sb.AppendLine("            T101.CD_HANBAITEN,");
                sb.AppendLine("            T101.CD_RTT,");
                sb.AppendLine("            --最優先目的の決定");
                sb.AppendLine("            MIN( T101.CD_MOKUTEKI ) KEEP ( DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI , TO_NUMBER(T101.CD_MOKUTEKI),T101.CD_YOYAKU ) CD_MOKUTEKI,");
                sb.AppendLine("            --引渡し時間");
                sb.AppendLine("            MAX( T101.DD_HKYOTEI ) DD_HKYOTEI,");
                sb.AppendLine("            MAX( T101.TM_HKYOTEI ) TM_HKYOTEI");
                sb.AppendLine("        FROM    TVWL101T T101");
                sb.AppendLine("            LEFT JOIN");
                sb.AppendLine("                TVWL221M M");
                sb.AppendLine("            ON      T101.CD_HANBAITEN = M.CD_HANBAITEN ");
                sb.AppendLine("            AND     T101.CD_KAISYA      = M.CD_KAISYA ");
                sb.AppendLine("            AND     T101.CD_TENPO       = M.CD_TENPO");
                sb.AppendLine("            AND     T101.CD_MOKUTEKI    = M.CD_MOKUTEKI");
                sb.AppendLine("        WHERE   T101.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("        AND   T101.CD_STATUS      <> '01' --来店済み・退店");
                sb.AppendLine("        AND     T101.KB_DELETE      <> '1'  --削除されていない");
                sb.AppendLine("        AND     T101.CD_RTT         > 0");
                sb.AppendLine("        GROUP BY ");
                sb.AppendLine("            T101.CD_HANBAITEN");
                sb.AppendLine("            , T101.CD_RTT");
                sb.AppendLine("    ) T101P");
                sb.AppendLine("  ON T25.CD_HANBAITEN = T101P.CD_HANBAITEN");
                sb.AppendLine("  AND T25.CD_RTT = T101P.CD_RTT");
                sb.AppendLine("  LEFT JOIN --今日の受付前目的");
                sb.AppendLine("    (");
                sb.AppendLine("        SELECT");
                sb.AppendLine("            V107.CD_HANBAITEN,");
                sb.AppendLine("            V107.CD_KAISYA,");
                sb.AppendLine("            V107.CD_TENPO,");
                sb.AppendLine("            V107.CD_VCL,");
                sb.AppendLine("            V107.CD_CSTMR,");
                sb.AppendLine("            V107.DT_RAITEN,");
                sb.AppendLine("            --最優先目的の決定");
                sb.AppendLine("            MIN( V107.CD_MOKUTEKI ) KEEP ( DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI, TO_NUMBER(V107.CD_MOKUTEKI) ,V107.CD_YOYAKU) CD_MOKUTEKI,");
                sb.AppendLine("            --引渡し時間");
                sb.AppendLine("            MAX( V107.DD_HKYOTEI ) DD_HKYOTEI,");
                sb.AppendLine("            MAX( V107.TM_HKYOTEI ) TM_HKYOTEI");
                sb.AppendLine("        FROM");
                sb.AppendLine("          (");
                sb.AppendLine("            SELECT");
                sb.AppendLine("                T101.CD_HANBAITEN,");
                sb.AppendLine("                T101.CD_KAISYA,");
                sb.AppendLine("                T101.CD_TENPO,");
                sb.AppendLine("                T101.CD_VCL,");
                sb.AppendLine("                T101.CD_CSTMR,");
                sb.AppendLine("                T101.DT_YOYAKU  DT_RAITEN,");
                sb.AppendLine("                T101.CD_YOYAKU,");
                sb.AppendLine("                T101.CD_MOKUTEKI,");
                sb.AppendLine("                T101.MJ_MOKUP,");
                sb.AppendLine("                T101.DD_HKYOTEI,");
                sb.AppendLine("                T101.TM_HKYOTEI");
                sb.AppendLine("            FROM");
                sb.AppendLine("                TVWL101T T101");
                sb.AppendLine("            INNER JOIN  --当日直近の来店予定に絞り込む");
                sb.AppendLine("            (");
                sb.AppendLine("                SELECT");
                sb.AppendLine("                    T101.CD_HANBAITEN,");
                sb.AppendLine("                    T101.CD_KAISYA,");
                sb.AppendLine("                    T101.CD_TENPO,");
                sb.AppendLine("                    T101.CD_VCL,");
                sb.AppendLine("                    T101.CD_CSTMR,");
                sb.AppendLine("                    T101.DT_YOYAKU  DT_RAITEN,");
                sb.AppendLine("                    MIN(T101.TM_YOTEI)  TM_RAITEN,");
                sb.AppendLine("                    MIN(T101.DT_SAKUSEI ) DT_SAKUSEI");
                sb.AppendLine("                FROM");
                sb.AppendLine("                    TVWL101T T101");
                sb.AppendLine("                WHERE");
                sb.AppendLine("                    T101.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("                AND T101.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sb.AppendLine("                AND T101.CD_STATUS = '01'");
                sb.AppendLine("                AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sb.AppendLine("                GROUP BY");
                sb.AppendLine("                    T101.CD_HANBAITEN,");
                sb.AppendLine("                    T101.CD_KAISYA,");
                sb.AppendLine("                    T101.CD_TENPO,");
                sb.AppendLine("                    T101.CD_VCL,");
                sb.AppendLine("                    T101.CD_CSTMR,");
                sb.AppendLine("                    T101.DT_YOYAKU");
                sb.AppendLine("            ) TGT");
                sb.AppendLine("        ON  T101.CD_HANBAITEN      = TGT.CD_HANBAITEN");
                sb.AppendLine("        AND T101.CD_KAISYA      = TGT.CD_KAISYA");
                sb.AppendLine("        AND T101.CD_TENPO       = TGT.CD_TENPO");
                sb.AppendLine("        AND T101.CD_VCL         = TGT.CD_VCL");
                sb.AppendLine("        AND T101.CD_CSTMR       = TGT.CD_CSTMR");
                sb.AppendLine("        AND T101.DT_YOYAKU      = TGT.DT_RAITEN");
                sb.AppendLine("        AND T101.TM_YOTEI       = TGT.TM_RAITEN");
                sb.AppendLine("    LEFT JOIN TVWL106T TW ON TW.CD_HANBAITEN = T101.CD_HANBAITEN AND TW.CD_YOYAKU = T101.CD_YOYAKU");
                sb.AppendLine("    LEFT JOIN TVWL225T T25 ON ");
                sb.AppendLine("        T25.CD_HANBAITEN = T101.CD_HANBAITEN");
                sb.AppendLine("        AND T25.CD_KAISYA = T101.CD_KAISYA");
                sb.AppendLine("        AND T25.CD_TENPO = T101.CD_TENPO");
                sb.AppendLine("        AND T25.CD_VCL = T101.CD_VCL");
                sb.AppendLine("        AND T25.CD_CSTMR = T101.CD_CSTMR");
                sb.AppendLine("        AND T25.DT_KENTI BETWEEN TRUNC(SYSDATE) AND SYSDATE");
                sb.AppendLine("        AND TGT.DT_SAKUSEI > T25.DT_SAKUSEI");
                sb.AppendLine("        AND T25.CD_UKEST IN ('00', '10', '20')");
                sb.AppendLine("    WHERE");
                sb.AppendLine("        -- ワークに無いものに絞る");
                sb.AppendLine("        TW.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("        AND TW.CD_YOYAKU IS NULL");
                sb.AppendLine("        AND T25.CD_KAISYA IS NULL");
                sb.AppendLine("        AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sb.AppendLine("        AND T101.CD_STATUS <> '04'");
                sb.AppendLine("    UNION ALL");
                sb.AppendLine("    SELECT");
                sb.AppendLine("        T106.CD_HANBAITEN,");
                sb.AppendLine("        T106.CD_KAISYA,");
                sb.AppendLine("        T106.CD_TENPO,");
                sb.AppendLine("        T106.CD_VCL,");
                sb.AppendLine("        T106.CD_CSTMR,");
                sb.AppendLine("        T106.DT_RAITEN,");
                sb.AppendLine("        T106.CD_YOYAKU,");
                sb.AppendLine("        T106.CD_MOKUTEKI,");
                sb.AppendLine("        T106.MJ_MOKUP,");
                sb.AppendLine("        T106.DD_HKYOTEI,");
                sb.AppendLine("        T106.TM_HKYOTEI");
                sb.AppendLine("    FROM");
                sb.AppendLine("        TVWL106T T106");
                sb.AppendLine("    WHERE");
                sb.AppendLine("        T106.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("    AND T106.DT_RAITEN = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sb.AppendLine("    AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)");
                sb.AppendLine("    ) V107");
                sb.AppendLine("    LEFT JOIN");
                sb.AppendLine("        TVWL221M M");
                sb.AppendLine("    ON      V107.CD_HANBAITEN      = M.CD_HANBAITEN ");
                sb.AppendLine("    AND     V107.CD_KAISYA      = M.CD_KAISYA ");
                sb.AppendLine("    AND     V107.CD_TENPO       = M.CD_TENPO");
                sb.AppendLine("    AND     V107.CD_MOKUTEKI    = M.CD_MOKUTEKI");
                sb.AppendLine("    GROUP BY");
                sb.AppendLine("        V107.CD_HANBAITEN,");
                sb.AppendLine("        V107.CD_KAISYA,");
                sb.AppendLine("        V107.CD_TENPO,");
                sb.AppendLine("        V107.CD_VCL,");
                sb.AppendLine("        V107.CD_CSTMR,");
                sb.AppendLine("        V107.DT_RAITEN");
                sb.AppendLine(" )  V107");
                sb.AppendLine(" ON  T25.CD_HANBAITEN   = V107.CD_HANBAITEN");
                sb.AppendLine(" AND T25.CD_KAISYA   = V107.CD_KAISYA");
                sb.AppendLine(" AND T25.CD_TENPO    = V107.CD_TENPO");
                sb.AppendLine(" AND T25.CD_VCL      = V107.CD_VCL");
                sb.AppendLine(" AND T25.CD_CSTMR    = V107.CD_CSTMR");
                sb.AppendLine(" AND T25.DT_KENTI    BETWEEN TO_DATE(V107.DT_RAITEN,'YYYYMMDD') AND TO_DATE(V107.DT_RAITEN || '235959','YYYYMMDDHH24MISS')");
                sb.AppendLine(" WHERE");
                sb.AppendLine("    --当日の来店通知");
                sb.AppendLine("    --又は、過去受付完了または退店している来店通知");
                sb.AppendLine("    T25.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("    AND T25.DT_KENTI >=  TRUNC(SYSDATE-90)");
                sb.AppendLine(" ) L240V");
                sb.AppendLine("    LEFT JOIN TVWL310T L310T                        ");
                sb.AppendLine("           ON L240V.CD_HANBAITEN   = L310T.CD_HANBAITEN   ");
                sb.AppendLine("          AND L240V.CD_KAISYA   = L310T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_TENPO    = L310T.CD_TENPO    ");
                sb.AppendLine("          AND L240V.CD_RTT      = L310T.CD_RTT      ");
                sb.AppendLine("          AND L310T.KB_RCHIP    = :KB_RCHIP_PARENT  ");
                sb.AppendLine("    LEFT JOIN TVWL313T L313T                        ");
                sb.AppendLine("           ON L240V.CD_HANBAITEN   = L313T.CD_HANBAITEN   ");
                sb.AppendLine("          AND L240V.CD_KAISYA   = L313T.CD_KAISYA   ");
                sb.AppendLine("          AND L240V.CD_VCL     = L313T.CD_VCL       ");
                sb.AppendLine("          AND L240V.CD_RTT     = L313T.CD_RTTOLD    ");
                sb.AppendLine("    LEFT JOIN TVWL315T L315T                        ");
                sb.AppendLine("           ON L313T.CD_HANBAITEN   = L315T.CD_HANBAITEN   ");
                sb.AppendLine("          AND L313T.CD_KAISYA   = L315T.CD_KAISYA   ");
                sb.AppendLine("          AND L313T.CD_TENPO    = L315T.CD_TENPO    ");
                sb.AppendLine("          AND L313T.DD_WASHPLAN = L315T.DD_WASHPLAN ");
                sb.AppendLine("          AND L313T.NO_WASH     = L315T.NO_WASH     ");
                sb.AppendLine("          AND L315T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("    LEFT JOIN TVWL101T L101T                        ");
                sb.AppendLine("           ON L240V.CD_HANBAITEN   = L101T.CD_HANBAITEN   ");
                sb.AppendLine("          AND L240V.CD_YOYAKU   = L101T.CD_YOYAKU   ");
                sb.AppendLine("          AND L101T.KB_DELETE   = :KB_DELETE        ");
                sb.AppendLine("  WHERE L240V.CD_HANBAITEN    = :CD_HANBAITEN             ");
                sb.AppendLine("    AND L240V.CD_KAISYA    = :CD_KAISYA             ");
                sb.AppendLine("    AND L240V.CD_TENPO     = :CD_TENPO              ");
                sb.AppendLine("    AND L101T.CD_SMBYOYAKU IS NOT NULL              ");
                sb.AppendLine("    AND L240V.CD_UMOKUTEKI = :CD_UMOKUTEKI          ");
                sb.AppendLine("    ) OTHER                                         ");
                sb.AppendLine("    ON DECODE(SUBSTR(PRESENT.CD_SMBYOYAKU,1,1),'9','0','9')||SUBSTR(PRESENT.CD_SMBYOYAKU,2,9) = OTHER.CD_SMBYOYAKU");


                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":CD_UMOKUTEKI", mokutekiCd);
                cmd.Add(":KB_RCHIP_PARENT", L3Constant.DB.KB_RCHIP.PARENT);
                Fill(dt, cmd);

                WorkSequence_DTO dto = new WorkSequence_DTO();
                //CommonUtil.SetDTOValueFromDataTable(dto, dt);
                // 作業進捗を作成する（dt.Rows.Countはあれば1件）
                foreach (DataRow row in dt.Rows)
                {
                    //現在のSMB予約があり頭１桁が"0"もしくはSMB予約がない(無料洗車)場合、現在の予約の作業進捗の値を使う
                    if ((row["P_CD_SMBYOYAKU"] != DBNull.Value && row["P_CD_SMBYOYAKU"].ToString().Substring(0, 1) == "0") || (row["P_CD_SMBYOYAKU"] == DBNull.Value))
                    {
                        dto.DtYoyaku = row["P_DT_YOYAKU"].ToString();
                        dto.TmYotei = row["P_TM_YOTEI"].ToString();
                        dto.dtKenti = (row["P_DT_KENTI"] != DBNull.Value ? (DateTime?)row["P_DT_KENTI"] : null);
                        dto.cdUmokuteki = row["P_CD_UMOKUTEKI"].ToString();
                        dto.DdSgyost = row["P_DD_SGYOST"].ToString();
                        dto.TmSgyost = row["P_TM_SGYOST"].ToString();
                        dto.DdSgyoed = row["P_DD_SGYOED"].ToString();
                        dto.TmSgyoed = row["P_TM_SGYOED"].ToString();
                        dto.DdWashPlan = row["P_DD_WASHPLAN"].ToString();
                        if (row["P_DT_WORKCOMP"] != DBNull.Value)
                        {
                            dto.DtWorkComp = (DateTime)row["P_DT_WORKCOMP"];
                        }
                        //頭１桁が"9"のSMB予約がある場合、そちらの引き渡し予実の値を使う
                        if (row["O_CD_SMBYOYAKU"] != DBNull.Value && row["O_CD_SMBYOYAKU"].ToString().Substring(0, 1) == "9")
                        {
                            dto.ddHikiYotei = row["O_DD_HKYOTEI"].ToString();
                            dto.tmHikiYotei = row["O_TM_HKYOTEI"].ToString();
                            dto.ddUModori   = row["O_DD_UMODORI"].ToString();
                            dto.tmUModori   = row["O_TM_UMODORI"].ToString();
                        }
                        //それ以外の場合、現在の引き渡し予実の値を使う
                        else
                        {
                            dto.ddHikiYotei = row["P_DD_HKYOTEI"].ToString();
                            dto.tmHikiYotei = row["P_TM_HKYOTEI"].ToString();
                            dto.ddUModori   = row["P_DD_UMODORI"].ToString();
                            dto.tmUModori   = row["P_TM_UMODORI"].ToString();
                        }
                    }
                    //現在のSMB予約があり頭１桁が"9"の場合
                    else if (row["P_CD_SMBYOYAKU"] != DBNull.Value && row["P_CD_SMBYOYAKU"].ToString().Substring(0, 1) == "9")
                    {
                        dto.cdUmokuteki = row["O_CD_UMOKUTEKI"].ToString();
                        dto.DtYoyaku = row["O_DT_YOYAKU"].ToString();
                        dto.TmYotei = row["O_TM_YOTEI"].ToString();
                        //SMB予約の頭１桁が"0"の作業進捗がある場合そちらの値を使う
                        if (row["O_CD_SMBYOYAKU"] != DBNull.Value && row["O_CD_SMBYOYAKU"].ToString().Substring(0, 1) == "0")
                        {
                            dto.DdSgyost = row["O_DD_SGYOST"].ToString();
                            dto.TmSgyost = row["O_TM_SGYOST"].ToString();
                            dto.DdSgyoed = row["O_DD_SGYOED"].ToString();
                            dto.TmSgyoed = row["O_TM_SGYOED"].ToString();
                            dto.DdWashPlan = row["O_DD_WASHPLAN"].ToString();
                            if (row["O_DT_WORKCOMP"] != DBNull.Value)
                            {
                                dto.DtWorkComp = (DateTime)row["O_DT_WORKCOMP"];
                            }
                        }
                        //SMB予約の頭１桁が"0"の作業進捗がない場合、現在の予約作業進捗の値を使う
                        else
                        {
                            dto.DdSgyost = row["P_DD_SGYOST"].ToString();
                            dto.TmSgyost = row["P_TM_SGYOST"].ToString();
                            dto.DdSgyoed = row["P_DD_SGYOED"].ToString();
                            dto.TmSgyoed = row["P_TM_SGYOED"].ToString();
                            dto.DdWashPlan = row["P_DD_WASHPLAN"].ToString();
                            dto.CdMaintStatus = row["P_CD_MAINTSTAT"].ToString();
                            if (row["P_DT_WORKCOMP"] != DBNull.Value)
                            {
                                dto.DtWorkComp = (DateTime)row["P_DT_WORKCOMP"];
                            }
                        }
                        
                        dto.dtKenti = (row["O_DT_KENTI"] != DBNull.Value ? (DateTime?)row["O_DT_KENTI"] : null);

                        dto.ddHikiYotei = row["P_DD_HKYOTEI"].ToString();
                        dto.tmHikiYotei = row["P_TM_HKYOTEI"].ToString();
                        dto.ddUModori   = row["P_DD_UMODORI"].ToString();
                        dto.tmUModori   = row["P_TM_UMODORI"].ToString();
                    }

                    // 整備情報
                    dto.CdMaintStatus = row["P_CD_MAINTSTAT"].ToString();
                    dto.DtMaintStart = (row["P_DT_MAINTST"] != DBNull.Value ? (DateTime?)row["P_DT_MAINTST"] : null);
                    dto.DtMaintEnd = (row["P_DT_MAINTED"] != DBNull.Value ? (DateTime?)row["P_DT_MAINTED"] : null);

                    // 洗車情報
                    dto.CdWashStatus = row["P_CD_WASHSTAT"].ToString();
                    dto.DtWashStart = (row["P_DT_WASHST"] != DBNull.Value ? (DateTime?)row["P_DT_WASHST"] : null);

                    // 拭上情報
                    dto.CdWipeStatus = row["P_CD_WIPESTAT"].ToString();
                    dto.DtWipeStart = (row["P_DT_WIPEST"] != DBNull.Value ? (DateTime?)row["P_DT_WIPEST"] : null);
                    dto.DtWipeEnd = (row["P_DT_WIPEED"] != DBNull.Value ? (DateTime?)row["P_DT_WIPEED"] : null);

                    dto.DtTaiten = (row["P_DT_TAITEN"] != DBNull.Value ? (DateTime?)row["P_DT_TAITEN"] : null);
                    dto.DtDisabled = (row["P_DT_DISABLED"] != DBNull.Value ? (DateTime?)row["P_DT_DISABLED"] : null);
                    dto.kbLink = (row["P_KB_LINK"] != DBNull.Value ? row["P_KB_LINK"].ToString() : null);
                    dto.kbReserv = (row["P_KB_RESERV"] != DBNull.Value ? row["P_KB_RESERV"].ToString() : null);

                    break;
                }

                return dto;
            }
        }
        #endregion

    }
}
