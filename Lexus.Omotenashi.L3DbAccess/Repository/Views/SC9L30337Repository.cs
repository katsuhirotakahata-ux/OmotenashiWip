using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    /// <summary>
    /// お客様チップ情報取得
    /// </summary>
    public class SC9L30337Repository : L3BaseRepository, ISC9L30337Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30337Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region データクラス
        /// <summary>
        /// お客様検索条件クラス
        /// </summary>
        private class SearchCstmr
        {

            /// <summary>
            /// 会社コード
            /// </summary>
            public string cdKaisya { get; set; }

            /// <summary>
            /// 店舗コード
            /// </summary>
            public string cdTenpo { get; set; }

            /// <summary>
            /// フロアコード
            /// </summary>
            public string cdTFloor { get; set; }

            /// <summary>
            /// エリアコード
            /// </summary>
            public string cdTArea { get; set; }

            /// <summary>
            /// テーブルNo
            /// </summary>
            public string noTable { get; set; }

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public decimal? rttId { get; set; }

            /// <summary>
            /// チップNo
            /// </summary>
            public decimal? chipNo { get; set; }

            /// <summary>
            /// データ取得並び順
            /// </summary>
            public string order { get; set; }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            public SearchCstmr(string aCdKaisya, string aCdTenpo, string aOrder)
            {
                cdKaisya = aCdKaisya;
                cdTenpo = aCdTenpo;
                order = aOrder;
            }
        }
        #endregion

        #region お客様情報取得
        /// <summary>
        /// お客様情報取得(フロア全て)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfoAll(string aCdKaisya, string aCdTenpo, string aOrder = null)
        {
            return GetCustmrListData(new SearchCstmr(aCdKaisya, aCdTenpo, aOrder));
        }

        /// <summary>
        /// お客様情報取得(フロア毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdTFloor"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfoTFloor(string aCdKaisya, string aCdTenpo, string aCdTFloor, string aOrder = null)
        {
            return GetCustmrListData(new SearchCstmr(aCdKaisya, aCdTenpo, aOrder)
            {
                cdTFloor = aCdTFloor
            });
        }

        /// <summary>
        /// お客様情報取得(エリア毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdTFloor"></param>
        /// <param name="tArea"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfoTArea(string aCdKaisya, string aCdTenpo, string aCdTArea, string aOrder = null)
        {
            return GetCustmrListData(new SearchCstmr(aCdKaisya, aCdTenpo, aOrder)
            {
                cdTArea = aCdTArea
            });
        }

        /// <summary>
        /// お客様情報取得(エリアテーブル毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdTFloor"></param>
        /// <param name="tArea"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfoTAreaTable(string aCdKaisya, string aCdTenpo, string aCdTArea, string aNoTable, string aOrder = null)
        {
            return GetCustmrListData(new SearchCstmr(aCdKaisya, aCdTenpo, aOrder)
            {
                cdTArea = aCdTArea,
                noTable = aNoTable
            });
        }

        /// <summary>
        /// お客様情報取得(来店通知毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfoRtt(string aCdKaisya, string aCdTenpo, decimal aRttId, string aOrder = null)
        {
            return GetCustmrListData(new SearchCstmr(aCdKaisya, aCdTenpo, aOrder)
            {
                rttId = aRttId,
            });
        }

        /// <summary>
        /// お客様情報取得(チップ単位) 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfoRttChip(string aCdKaisya, string aCdTenpo, decimal aRttId, decimal aChipNo, string aOrder = null)
        {
            return GetCustmrListData(new SearchCstmr(aCdKaisya, aCdTenpo, aOrder)
            {
                rttId = aRttId,
                chipNo = aChipNo,
            });
        }

        /// <summary>
        /// お客様情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        private List<CSTMR_DTO> GetCustmrListData(SearchCstmr targetInfo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (DataTable dt = new DataTable())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendFormat("-- お客様チップ情報取得(SC9L30337 programId:{0})", ProgramId);
                sql.AppendLine(string.Empty);
                sql.AppendLine("SELECT L240V.CD_RTT      AS CD_RTT                          -- 来店通知ID                       ");
                sql.AppendLine("     , L240V.CD_CSTMR    AS CD_MCSTMR                       -- 来店通知の顧客ID(名義人)         ");
                sql.AppendLine("     , L241V.MJ_SKAOIMG  AS MJ_SKAOIMG                      -- チップの顔画像                   ");
                sql.AppendLine("     , NVL(L240V.KJ_OKYAKUM, L240V.KJ_SIYOM) AS KJ_OKYAKUM  -- お客様名                         ");
                sql.AppendLine("     , L240V.FG_NEW      AS FG_NEW                          -- 新規フラグ                       ");
                sql.AppendLine("     , L240V.FG_TUTIKINSI AS FG_TUTIKINSI                   -- 通知禁止フラグ                   ");
                sql.AppendLine("     , TRIM (L240V.MJ_SYASYU)   AS MJ_SYASYU                -- 車種                             ");
                sql.AppendLine("     , L240V.NO_NOSEIRI  AS NO_NOSEIRI                      -- 登録番号                         ");
                sql.AppendLine("     , L318T_G.SC_CODE  AS CD_OUTAISC                       -- 応対SC社員コード                 ");
                sql.AppendLine("     , L318T_G.SC_NAME AS KJ_SYAINMEI                       -- 応対SC社員コード                 ");
                sql.AppendLine("     , CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2)                        ");
                sql.AppendLine("            WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)                        ");
                sql.AppendLine("            WHEN L240V.KJ_KYAYOBI1 IS NOT NULL                                                  ");
                sql.AppendLine("             AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || '/' || TRIM (L240V.KJ_KYAYOBI2) ");
                sql.AppendLine("       ELSE NULL END NOTE                                   -- 特記事項                         ");
                sql.AppendLine("     , L240V.MJ_MOKUP AS MJ_UMOKUTEKI                       -- 来店目的                         ");
                sql.AppendLine("     , L240V.CD_UMOKUTEKI AS CD_UMOKUTEKI                   -- 来店目的コード                   ");
                sql.AppendLine("     , L240V.DT_UKETSIKE  AS DT_UKETSIKE                    -- 受付時間                         ");
                sql.AppendLine("     , L240V.DT_KENTI  AS DT_KENTI                          -- 検知日時                         ");
                sql.AppendLine("     , L240V.DT_GMODORI                                     -- 外出戻り日時                     ");
                sql.AppendLine("     , CASE WHEN L301M.KB_TAREA = :TENPO_OUT THEN '1' ELSE '0' END AS FL_RETURN -- 外出フラグ   ");
                sql.AppendLine("     , L240V.KB_UMATIGAISYUTU AS KB_UMATIGAISYUTU   -- 受付時待ち外出区分                       ");
                sql.AppendLine("     , L240V.DD_UMODORI  AS DD_UMODORI              -- 戻り日                                   ");
                sql.AppendLine("     , L240V.TM_UMODORI  AS TM_UMODORI              -- 戻り時間                                 ");
                sql.AppendLine("     , L240V.DD_SGYOED   AS DD_SGYOED               -- 作業完了日                               ");
                sql.AppendLine("     , L240V.TM_SGYOED   AS TM_SGYOED               -- 作業完了時間                             ");
                sql.AppendLine("     , L240V.DD_HKYOTEI  AS DD_HKYOTEI              -- 引き渡し予定日                           ");
                sql.AppendLine("     , L240V.TM_HKYOTEI  AS TM_HKYOTEI              -- 引き渡し予定時間                         ");
                sql.AppendLine("     , L315T.DT_WORKCOMP AS DT_WORKCOMP             -- 作業完了予定時間                         ");
                sql.AppendLine("     , CASE WHEN L240V.CD_UMOKUTEKI = '10'                                                      ");
                sql.AppendLine("              OR L240V.CD_UMOKUTEKI = '20' THEN '1' ELSE '0' END AS FL_WORK                     ");
                sql.AppendLine("     , L313T.CD_MAINTSTAT AS CD_MAINTSTAT  -- 整備ステータス                                    ");
                sql.AppendLine("     , L313T.CD_WASHSTAT  AS CD_WASHSTAT   -- 洗車ステータス                                    ");
                sql.AppendLine("     , L313T.CD_WIPESTAT  AS CD_WIPESTAT   -- 拭上ステータス                                    ");
                sql.AppendLine("     , L315T.DT_DISABLED  AS DT_WASHCANCEL -- 洗車キャンセル日時                                ");
                sql.AppendLine("     , L315T.MJ_TAGINFO  AS MJ_TAGINFO -- 洗車RFIDタグ情報                                ");
                sql.AppendLine("     , L315T.DT_RFIDLINK  AS DT_RFIDLINK -- セルフ洗車紐付け日時                                ");
                // 不要 2018-03-22 
                //sql.AppendLine("     , CASE WHEN (L240V.CD_UMOKUTEKI = '10' AND L313T.CD_MAINTSTAT =  '30' AND L313T.CD_WASHSTAT =  '30' AND L313T.CD_WIPESTAT =  '30')    ");
                //sql.AppendLine("              OR (L240V.CD_UMOKUTEKI = '20' AND L313T.CD_WASHSTAT  =  '30' AND L313T.CD_WIPESTAT =  '30') THEN 2             -- 作業完了   ");
                //sql.AppendLine("            WHEN (L240V.CD_UMOKUTEKI = '10' AND L313T.CD_MAINTSTAT <> '01' AND L313T.CD_WASHSTAT <> '01' AND L313T.CD_WIPESTAT <> '01')    ");
                //sql.AppendLine("              OR (L240V.CD_UMOKUTEKI = '20' AND L313T.CD_WASHSTAT  <> '01' AND L313T.CD_WIPESTAT <> '01') THEN 1             -- 作業中     ");
                //sql.AppendLine("            ELSE 0                      -- 待ち                                         ");
                //sql.AppendLine("            END AS WORK_STATUS          -- 作業完了フラグ                               ");

                sql.AppendLine("     , CASE WHEN L240V.FG_RYUUI = '1' OR L240V.FG_TANJYOBI = '1' OR L240V.FG_EKEA = '1' OR  ");
                sql.AppendLine("                 ( L240V.CD_TODOID IS NOT NULL AND L240V.CD_TODOID <> 0) OR             ");
                sql.AppendLine("                 L240V.MJ_SNTAGYME IS NOT NULL THEN '1'                                 ");
                sql.AppendLine("            ELSE '0' END AS CSTMR_COLOR                     -- お客様名色変更フラグ     ");
                sql.AppendLine("     , L240V.CD_TODOID   AS CD_TODOID                       -- 申し送り有無             ");
                sql.AppendLine("     , (                                                                                ");
                sql.AppendLine("        SELECT                                                                          ");
                sql.AppendLine("            LISTAGG(REPLACE (L022T.MJ_VALUE, ',', '&#44;'), ',') WITHIN GROUP (         ");
                sql.AppendLine("              ORDER BY                                                                  ");
                sql.AppendLine("                CASE                                                                    ");
                sql.AppendLine("                  WHEN L022T.CD_MOUSI IS NOT NULL                                       ");
                sql.AppendLine("                    THEN 0                                                              ");
                sql.AppendLine("                  ELSE 1                                                                ");
                sql.AppendLine("                  END                                                                   ");
                sql.AppendLine("                , L022T.DT_KOSIN DESC                                                   ");
                sql.AppendLine("                , L022T.DT_SAKUSEI DESC                                                 ");
                sql.AppendLine("                , L022T.CD_MSOKLIST                                                     ");
                sql.AppendLine("           )                                                                            ");
                sql.AppendLine("          FROM                                                                          ");
                sql.AppendLine("            TVWL022T L022T                                                              ");
                sql.AppendLine("          WHERE                                                                         ");
                sql.AppendLine("            L022T.CD_HANBAITEN = L240V.CD_HANBAITEN                                           ");
                sql.AppendLine("            AND L022T.CD_KAISYA = L240V.CD_KAISYA                                           ");
                sql.AppendLine("            AND L022T.CD_TENPO = L240V.CD_TENPO                                         ");
                sql.AppendLine("            AND L022T.CD_RTT = L240V.CD_RTT                                                   ");
                sql.AppendLine("     ) AS MJ_MOUSI                                          -- 申し送り事項             ");
                sql.AppendLine("     , L240V.CD_VCL      AS CD_VCL                          -- 車両ID                   ");
                sql.AppendLine("     , L310T.CD_CSTMR    AS CD_CCSTMR                       -- お客様チップの顧客ID     ");
                sql.AppendLine("     , L310T.KB_RCHIP    AS KB_RCHIP                        -- チップ区分               ");
                sql.AppendLine("     , L310T.NO_RCHIP    AS NO_RCHIP                        -- チップ番号               ");
                sql.AppendLine("     , L310T.KB_TSIJI    AS KB_TSIJI                        -- 呈茶指示                 ");
                sql.AppendLine("     , L310T.DT_NTEICYA  AS DT_NTEICYA                      -- 次回呈茶時間             ");
                sql.AppendLine("     , L301M.CD_TFLOOR   AS CD_TFLOOR                       -- フロアコード             ");
                sql.AppendLine("     , L310T.CD_TAREA    AS CD_TAREA                        -- エリアコード             ");
                sql.AppendLine("     , L301M.KB_TAREA    AS KB_TAREA                        -- エリア区分               ");
                sql.AppendLine("     , L310T.CD_TABLENO  AS CD_TABLENO                      -- テーブルNo               ");
                sql.AppendLine("     , L301M.KB_TEICYAALERT AS KB_TEICYAALERT               -- 呈茶アラート表示区分     ");
                sql.AppendLine("     , L301M.KB_TEICYAAREA  AS KB_TEICYAAREA                -- 呈茶同一エリア区分       ");
                sql.AppendLine("     , L310T.FL_NTEICYA  AS FL_NTEICYA                      -- 再呈茶アラート表示フラグ ");
                sql.AppendLine("     , L310T.FL_FTEICYA  AS FL_FTEICYA                      -- 初回呈茶指示フラグ       ");
                sql.AppendLine("     , CASE WHEN COMPANION.CNT IS NULL THEN 0                                           ");
                sql.AppendLine("            ELSE COMPANION.CNT END COMPANION_CNT            -- 同伴者人数               ");
                sql.AppendLine("     , CASE WHEN COMPANION.HISSU_SUM IS NULL OR COMPANION.HISSU_SUM > 0 THEN 1          ");
                sql.AppendLine("            ELSE 0 END TEICYA_HUYO                          -- 呈茶フラグ               ");
                sql.AppendLine("     , NVL(L307T.KB_YOTEI ,'0') AS KB_YOTEI                 -- 作業遅れフラグ           ");
                sql.AppendLine("     , NVL(L307T.KB_KANRYO ,'0') AS KB_KANRYO               -- 作業完了報告区分         ");
                sql.AppendLine("     , L310T.FL_TSIJI    AS FL_TSIJI                        -- 再呈茶遅延通知フラグ     ");
                sql.AppendLine("     , L310T.CD_TSIJISC  AS CD_TSIJISC                      -- 再呈茶遅延応対社員コード ");
                sql.AppendLine("     , L307T.FL_WDELAYPH AS FL_WDELAYPH                     -- 作業遅延報告通知フラグ   ");
                sql.AppendLine("     , L307T.CD_WDELAYSC AS CD_WDELAYSC                     -- 作業遅延報告社員コード   ");
                sql.AppendLine("     , L307T.FL_WCOMPPH  AS FL_WCOMPPH                      -- 作業完了報告通知フラグ   ");
                sql.AppendLine("     , L307T.CD_WCOMPSC  AS CD_WCOMPSC                      -- 作業完了報告社員コード   ");
                sql.AppendLine("     , L313T.DT_MAINTED  AS DT_MAINTED                      -- 整備終了実績日時         ");
                sql.AppendLine("     , L313T.DT_WIPEED   AS DT_WIPEED                       -- 拭き上げ終了実績日時     ");
                sql.AppendLine("     , L240V.MJ_RTMEMO   AS MJ_RTMEMO                       -- 呈茶メモ                 ");
                sql.AppendLine("  FROM TVWL240V L240V                                                                   ");
                sql.AppendLine("INNER JOIN TVWL310T L310T                                                               ");
                sql.AppendLine("     ON  L240V.CD_HANBAITEN = L310T.CD_HANBAITEN                                        ");
                sql.AppendLine("     AND L240V.CD_RTT = L310T.CD_RTT                                                    ");
                sql.AppendLine("     AND L310T.KB_DELETE = :KB_DELETE                                                   ");
                sql.AppendLine("     AND L310T.DD_TAITEN IS NULL                                                        ");
                sql.AppendLine("     AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')    ");
                sql.AppendLine("LEFT JOIN TVWL301M L301M                                                                ");
                sql.AppendLine("     ON  L310T.CD_HANBAITEN = L301M.CD_HANBAITEN                                        ");
                sql.AppendLine("     AND L310T.CD_KAISYA = L301M.CD_KAISYA                                              ");
                sql.AppendLine("     AND L310T.CD_TENPO = L301M.CD_TENPO                                                ");
                sql.AppendLine("     AND L310T.CD_TAREA = L301M.CD_TAREA                                                ");
                sql.AppendLine("LEFT JOIN TVWL301T L301T                                                                ");
                sql.AppendLine("     ON  L310T.CD_HANBAITEN = L301T.CD_HANBAITEN                                        ");
                sql.AppendLine("     AND L310T.CD_KAISYA = L301T.CD_KAISYA                                              ");
                sql.AppendLine("     AND L310T.CD_TENPO = L301T.CD_TENPO                                                ");
                sql.AppendLine("     AND L310T.CD_CSTMR = L301T.CD_CSTMR                                                ");
                sql.AppendLine("     AND DD_RAITEN      = :NOW_DATE                                                     ");
                sql.AppendLine("LEFT JOIN TVWL313T L313T                                                                ");
                sql.AppendLine("     ON  L240V.CD_HANBAITEN = L313T.CD_HANBAITEN                                        ");
                sql.AppendLine("     AND L240V.CD_KAISYA = L313T.CD_KAISYA                                              ");
                sql.AppendLine("     AND L240V.CD_VCL = L313T.CD_VCL                                                    ");
                sql.AppendLine("     AND L240V.CD_RTT = L313T.CD_RTT                                                    ");
                sql.AppendLine("LEFT JOIN TVWL315T L315T                                                                ");
                sql.AppendLine("     ON  L315T.CD_HANBAITEN = L313T.CD_HANBAITEN                                        ");
                sql.AppendLine("     AND L315T.CD_KAISYA    = L313T.CD_KAISYA                                           ");
                sql.AppendLine("     AND L315T.CD_TENPO    = L313T.CD_TENPO                                             ");
                sql.AppendLine("     AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN                                          ");
                sql.AppendLine("     AND L315T.NO_WASH     = L313T.NO_WASH                                              ");
                sql.AppendLine("LEFT JOIN TVWL241V L241V                                                                ");
                sql.AppendLine("     ON  L241V.CD_HANBAITEN = L310T.CD_HANBAITEN                                        ");
                sql.AppendLine("     AND L241V.CD_RTT = L310T.CD_RTT                                                    ");
                sql.AppendLine("     AND L241V.CD_CSTMR = L310T.CD_CSTMR                                                ");
                sql.AppendLine("LEFT JOIN TVWL307T L307T                                                                ");
                sql.AppendLine("     ON  L240V.CD_HANBAITEN = L307T.CD_HANBAITEN                                        ");
                sql.AppendLine("     AND L240V.CD_KAISYA = L307T.CD_KAISYA                                              ");
                sql.AppendLine("     AND L240V.CD_TENPO = L307T.CD_TENPO                                                ");
                sql.AppendLine("     AND L240V.CD_RTT = L307T.CD_RTT                                                    ");
                sql.AppendLine("LEFT JOIN ( SELECT L241V.CD_HANBAITEN                                                   ");
                sql.AppendLine("                 , L241V.CD_RTT                                                         ");
                sql.AppendLine("                 , COUNT(1) AS CNT                                                      ");
                sql.AppendLine("                 , SUM( CASE WHEN L301T.KB_THUYO = '0' THEN 1                           ");
                sql.AppendLine("                       ELSE 0 END) AS HISSU_SUM                                         ");
                sql.AppendLine("              FROM TVWL241V L241V                                                       ");
                sql.AppendLine("         LEFT JOIN TVWL301T L301T                                                       ");
                sql.AppendLine("                ON L241V.CD_HANBAITEN = L301T.CD_HANBAITEN                              ");
                sql.AppendLine("                AND L241V.CD_CSTMR = L301T.CD_CSTMR                                     ");
                sql.AppendLine("                AND L241V.CD_TENPO = L301T.CD_TENPO                                     ");
                sql.AppendLine("                AND L241V.CD_KAISYA = L301T.CD_KAISYA                                   ");
                sql.AppendLine("               AND TO_CHAR(L241V.DT_SAKUSEI,'YYYY-MM-DD') = DD_RAITEN                   ");
                sql.AppendLine("               AND TO_CHAR(SYSTIMESTAMP,'YYYY-MM-DD') = DD_RAITEN                       ");
                sql.AppendLine("          GROUP BY L241V.CD_HANBAITEN                                                   ");
                sql.AppendLine("                 , L241V.CD_RTT  ) COMPANION                                            ");
                sql.AppendLine("     ON  L240V.CD_HANBAITEN = COMPANION.CD_HANBAITEN                                    ");
                sql.AppendLine("     AND L240V.CD_RTT = COMPANION.CD_RTT                                                ");
                sql.AppendLine("LEFT JOIN (                                                                             ");
                sql.AppendLine("  SELECT CD_HANBAITEN                                                                   ");
                sql.AppendLine("       , CD_KAISYA                                                                      ");
                sql.AppendLine("       , CD_TENPO                                                                       ");
                sql.AppendLine("       , CD_RTT                                                                         ");
                sql.AppendLine("       , LISTAGG(CD_SYAIN, '/') WITHIN GROUP (order by NO_SEQ) AS SC_CODE               ");
                sql.AppendLine("       , LISTAGG(MJ_SYAINYAKU, '/') WITHIN GROUP (order by NO_SEQ) AS SC_NAME           ");
                sql.AppendLine("    FROM TVWL318T                                                                       ");
                sql.AppendLine("   GROUP BY CD_HANBAITEN                                                                ");
                sql.AppendLine("       , CD_KAISYA , CD_TENPO ,CD_RTT                                                   ");
                sql.AppendLine(" )  L318T_G                                                                             ");
                sql.AppendLine("     ON  L240V.CD_HANBAITEN = L318T_G.CD_HANBAITEN                                      ");
                sql.AppendLine("     AND L240V.CD_RTT = L318T_G.CD_RTT                                                  ");
                sql.AppendLine(" WHERE L240V.CD_HANBAITEN = :CD_HANBAITEN                                               ");
                sql.AppendLine("   AND L240V.CD_KAISYA = :CD_KAISYA                                                     ");
                sql.AppendLine("   AND L240V.CD_TENPO  = :CD_TENPO                                                      ");

                // フロアコード
                if (string.IsNullOrEmpty(targetInfo.cdTFloor) != true)
                {
                    sql.AppendLine(" AND L301M.CD_TFLOOR = :CD_TFLOOR");
                    cmd.Add(":CD_TFLOOR", targetInfo.cdTFloor);
                }

                // エリアコード
                if (string.IsNullOrEmpty(targetInfo.cdTArea) != true)
                {
                    sql.AppendLine(" AND L310T.CD_TAREA = :CD_TAREA");
                    cmd.Add(":CD_TAREA", targetInfo.cdTArea);
                }

                // テーブルNo
                if (string.IsNullOrEmpty(targetInfo.noTable) != true)
                {
                    sql.AppendLine(" AND L310T.CD_TABLENO = :CD_TABLENO");
                    cmd.Add(":CD_TABLENO", targetInfo.noTable);
                }

                // 来店通知ID
                if (targetInfo.rttId != null)
                {
                    sql.AppendLine(" AND L240V.CD_RTT = :CD_RTT");
                    cmd.Add(":CD_RTT", targetInfo.rttId);
                }

                // チップNo
                if (targetInfo.rttId != null && targetInfo.chipNo != null)
                {
                    sql.AppendLine(" AND L310T.NO_RCHIP = :NO_RCHIP");
                    cmd.Add(":NO_RCHIP", targetInfo.chipNo);
                }

                if (string.IsNullOrEmpty(targetInfo.order) != true)
                {
                    sql.AppendLine("  ORDER BY L301M.CD_TFLOOR     ");
                    sql.AppendLine("       , DT_KENTI");
                    sql.AppendLine("       , L310T.NO_RCHIP");
                }

                sql.AppendLine("");
                cmd.CommandText = sql.ToString();

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", targetInfo.cdKaisya);
                cmd.Add(":CD_TENPO", targetInfo.cdTenpo);
                cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

                this.Fill(dt, cmd);

                List<CSTMR_DTO> list = new List<CSTMR_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                return list;
            }
        }

        /// <summary>
        /// 同伴者の写真を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<COMPANION_DTO> GetCompanionList(string cdKaisya, string cdTenpo, decimal rttId)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- 同伴者ステータス取得(SC9L30333-GetCompanionList)
                          SELECT L241V.CD_RTT
                               , L241V.CD_CSTMR
                               , L241V.MJ_SKAOIMG
                            FROM TVWL241V L241V
                           WHERE L241V.CD_HANBAITEN = :hanbaiten
                             AND L241V.CD_KAISYA = :kaisya
                             AND L241V.CD_TENPO  = :tenpo
                             AND L241V.CD_RTT    = :rtt";
                cmd.Add(":hanbaiten", this.HanbaitenCd);
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":rtt", rttId);
                Fill(dt, cmd);

                var result = new List<COMPANION_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }
        #endregion

    }
}
