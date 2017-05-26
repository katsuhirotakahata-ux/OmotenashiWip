using System;
using System.Text;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30332Repository _SC9L30332 = null;
        public ISC9L30332Repository SC9L30332
        {
            get { return _SC9L30332 ?? (_SC9L30332 = new SC9L30332Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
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

        #region お客様情報取得
        /// <summary>
        /// お客様情報取得(フロア全て)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfo(string cdKaisya, string cdTenpo) 
        {
            return GetCustmrListData(cdKaisya, cdTenpo); 
        }

        /// <summary>
        /// お客様情報取得(フロア毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdTFloor"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfo(string cdKaisya, string cdTenpo, string cdTFloor) 
        {
            return GetCustmrListData(cdKaisya, cdTenpo, cdTFloor);
        }

        /// <summary>
        /// お客様情報取得(来店通知毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfo(string cdKaisya, string cdTenpo, decimal rttId) 
        {
            return GetCustmrListData(cdKaisya, cdTenpo, null, rttId);
        }

        /// <summary>
        /// お客様情報取得(チップ単位) 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public List<CSTMR_DTO> GetCustmrInfo(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo) 
        {
            return GetCustmrListData(cdKaisya, cdTenpo, null, rttId, chipNo);
        }

        /// <summary>
        /// お客様情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        private List<CSTMR_DTO> GetCustmrListData(string cdKaisya, string cdTenpo, string cdTFloor = null, decimal? rttId = null, decimal? chipNo = null)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("SELECT L240V.CD_RTT      AS CD_RTT                          -- 来店通知ID               ");
            sql.AppendLine("     , L240V.CD_CSTMR    AS CD_MCSTMR                       -- 来店通知の顧客ID(名義人) ");
            sql.AppendLine("     , L241V.MJ_SKAOIMG  AS MJ_SKAOIMG                      -- チップの顔画像           ");
            sql.AppendLine("     , NVL(L240V.KJ_SIYOM, L240V.KJ_OKYAKUM) AS KJ_OKYAKUM  -- お客様名                 ");
            sql.AppendLine("     , L240V.FG_NEW      AS FG_NEW                          -- 新規フラグ               ");
            sql.AppendLine("     , TRIM (L240V.MJ_SYASYU)   AS MJ_SYASYU                -- 車種                     ");
            sql.AppendLine("     , L240V.NO_NOSEIRI  AS NO_NOSEIRI                      -- 登録番号                 ");
            sql.AppendLine("     , L318T_G.SC_CODE  AS CD_OUTAISC                         -- 応対SC社員コード         ");
            sql.AppendLine("     , L318T_G.SC_NAME AS KJ_SYAINMEI                       -- 応対SC社員コード         ");
            sql.AppendLine("     , CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2)                ");
            sql.AppendLine("            WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)                ");
            sql.AppendLine("            WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || '/' || TRIM (L240V.KJ_KYAYOBI2)");
            sql.AppendLine("       ELSE NULL END NOTE                                   -- 特記事項                 ");
            sql.AppendLine("     , L240V.MJ_MOKUP AS MJ_UMOKUTEKI                       -- 来店目的                 ");
            sql.AppendLine("     , L240V.CD_UMOKUTEKI AS CD_UMOKUTEKI                   -- 来店目的コード           ");
            sql.AppendLine("     , L240V.DT_UKETSIKE  AS DT_UKETSIKE                    -- 受付時間                 ");
            sql.AppendLine("     , CASE WHEN L301M.KB_TAREA = :TENPO_OUT THEN '1' ELSE '0' END AS FL_RETURN       -- 外出フラグ          ");
            sql.AppendLine("     , L240V.DD_UMODORI AS DD_UMODORI  -- 戻り日           ");
            sql.AppendLine("     , L240V.TM_UMODORI AS TM_UMODORI  -- 戻り時間         ");
            sql.AppendLine("     , L240V.DD_HKYOTEI AS DD_HKYOTEI  -- 引き渡し予定日   ");
            sql.AppendLine("     , L240V.TM_HKYOTEI AS TM_HKYOTEI  -- 引き渡し予定時間 ");
            sql.AppendLine("     , CASE WHEN L240V.CD_UMOKUTEKI = '10' or L240V.CD_UMOKUTEKI = '20' THEN '1' ELSE '0' END AS FL_WORK     ");
            sql.AppendLine("     , CASE WHEN L240V.CD_UMOKUTEKI = '10' AND L313T.CD_STTSWORK = '12' THEN '1'      ");
            sql.AppendLine("            WHEN L240V.CD_UMOKUTEKI = '20' AND L313T.CD_STTSWORK = '32' THEN '1'      ");
            sql.AppendLine("            WHEN L240V.CD_UMOKUTEKI = '21' AND L313T.CD_STTSWORK = '32' THEN '1'      ");
            sql.AppendLine("            ELSE '0'                                                                  ");
            sql.AppendLine("       END AS WORK_COMP          -- 作業完了フラグ                                    ");
            sql.AppendLine("     , CASE WHEN L313T.CD_STTSWORK =  '32' THEN 2             -- 作業完了   ");
            sql.AppendLine("            WHEN L313T.CD_STTSWORK <> '01'                 ");
            sql.AppendLine("             AND L313T.CD_STTSWORK <> '10'                 ");
            sql.AppendLine("             AND L313T.CD_STTSWORK IS NOT NULL THEN 1             -- 作業中 ");
            sql.AppendLine("            ELSE 0                                            -- 待ち       ");
            sql.AppendLine("            END AS WORK_STATUS          -- 作業完了フラグ  ");
            sql.AppendLine("     , CASE WHEN L240V.FG_RYUUI = '1' OR L240V.FG_TANJYOBI = '1' OR L240V.FG_EKEA = '1' OR                   ");
            sql.AppendLine("                 ( L240V.CD_TODOID IS NOT NULL AND L240V.CD_TODOID <> 0) OR                                  ");
            sql.AppendLine("                 L240V.MJ_SNTAGYME IS NOT NULL THEN '1' ELSE '0' END AS CSTMR_COLOR   -- お客様名色変更フラグ");
            sql.AppendLine("     , L240V.CD_TODOID   AS CD_TODOID                       -- 申し送り有無             ");
            sql.AppendLine("     , L240V.MJ_MOUSI    AS MJ_MOUSI                        -- 申し送り事項             ");
            sql.AppendLine("     , L240V.CD_VCL      AS CD_VCL                          -- 車両ID                   ");
            sql.AppendLine("     , L310T.CD_CSTMR    AS CD_CCSTMR                       -- お客様チップの顧客ID     ");
            sql.AppendLine("     , L310T.KB_RCHIP    AS KB_RCHIP                        -- チップ区分               ");
            sql.AppendLine("     , L310T.NO_RCHIP    AS NO_RCHIP                        -- チップ番号               ");
            sql.AppendLine("     , L310T.KB_TSIJI    AS KB_TSIJI                        -- 呈茶指示                 ");
            sql.AppendLine("     , L310T.DT_NTEICYA  AS DT_NTEICYA                      -- 次回呈茶時間             ");
            sql.AppendLine("     , L301M.CD_TFLOOR   AS CD_TFLOOR                       -- フロアコード             ");
            sql.AppendLine("     , L310T.CD_TAREA    AS CD_TAREA                        -- エリアコード             ");
            sql.AppendLine("     , L310T.CD_TABLENO  AS CD_TABLENO                      -- テーブルNo               ");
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
            sql.AppendLine("     , L010T.MJ_RTMEMO   AS MJ_RTMEMO                       -- 呈茶メモ                 "); 
            sql.AppendLine("  FROM TVWL240V L240V");
            sql.AppendLine("INNER JOIN TVWL310T L310T                ");
            sql.AppendLine("     ON L240V.CD_RTT = L310T.CD_RTT      ");
            sql.AppendLine("     AND L310T.KB_DELETE = :KB_DELETE    ");
            sql.AppendLine("     AND L310T.DD_TAITEN IS NULL         ");
            sql.AppendLine("     AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')    ");
            sql.AppendLine("LEFT JOIN TVWL301M L301M");
            sql.AppendLine("     ON L310T.CD_KAISYA = L301M.CD_KAISYA");
            sql.AppendLine("     AND L310T.CD_TENPO = L301M.CD_TENPO");
            sql.AppendLine("     AND L310T.CD_TAREA = L301M.CD_TAREA");
            sql.AppendLine("LEFT JOIN TVWL301T L301T");
            sql.AppendLine("     ON L310T.CD_KAISYA = L301T.CD_KAISYA");
            sql.AppendLine("     AND L310T.CD_TENPO = L301T.CD_TENPO");
            sql.AppendLine("     AND L310T.CD_CSTMR = L301T.CD_CSTMR");
            sql.AppendLine("     AND DD_RAITEN      = :NOW_DATE");
            //sql.AppendLine("LEFT JOIN TVWL224V L224V ");
            //sql.AppendLine("     ON L240V.CD_KAISYA = L224V.CD_KAISYA");
            //sql.AppendLine("     AND L240V.CD_TENPO = L224V.CD_TENPO");
            //sql.AppendLine("     AND L240V.CD_OUTAISC = L224V.CD_SYAIN");
            //sql.AppendLine("LEFT JOIN TVWL306T L306T");
            //sql.AppendLine("     ON L240V.CD_KAISYA = L306T.CD_KAISYA ");
            //sql.AppendLine("     AND L240V.CD_VCL = L306T.CD_VCL");
            //sql.AppendLine("     AND L240V.CD_RTT = L306T.CD_RTT");
            sql.AppendLine("LEFT JOIN TVWL313T L313T");
            sql.AppendLine("     ON L240V.CD_KAISYA = L313T.CD_KAISYA ");
            sql.AppendLine("     AND L240V.CD_VCL = L313T.CD_VCL");
            sql.AppendLine("     AND L240V.CD_RTT = L313T.CD_RTT");
            sql.AppendLine("LEFT JOIN TVWL241V L241V");
            sql.AppendLine("     ON L241V.CD_RTT = L310T.CD_RTT");
            sql.AppendLine("     AND L241V.CD_CSTMR = L310T.CD_CSTMR");
            //sql.AppendLine("LEFT JOIN TVWL315T L315T");
            //sql.AppendLine("     ON L240V.CD_RTT = L315T.CD_RTT");
            //sql.AppendLine("     AND L315T.KB_DELETE = :KB_DELETE");
            sql.AppendLine("LEFT JOIN TVWL307T L307T");
            sql.AppendLine("     ON L240V.CD_KAISYA = L307T.CD_KAISYA");
            sql.AppendLine("     AND L240V.CD_TENPO = L307T.CD_TENPO");
            sql.AppendLine("     AND L240V.CD_RTT = L307T.CD_RTT");
            sql.AppendLine("LEFT JOIN ( SELECT L241V.CD_RTT");
            sql.AppendLine("                 , COUNT(1) AS CNT");
            sql.AppendLine("                 , SUM( CASE WHEN L301T.KB_THUYO = '0' THEN 1 ");
            sql.AppendLine("                       ELSE 0 END) AS HISSU_SUM ");
            sql.AppendLine("              FROM TVWL241V L241V");
            sql.AppendLine("         LEFT JOIN TVWL301T L301T");
            sql.AppendLine("                ON L241V.CD_CSTMR = L301T.CD_CSTMR");
            sql.AppendLine("               AND TO_CHAR(L241V.DT_SAKUSEI,'YYYY-MM-DD') = DD_RAITEN");
            sql.AppendLine("               AND TO_CHAR(SYSTIMESTAMP,'YYYY-MM-DD') = DD_RAITEN");
            sql.AppendLine("          GROUP BY L241V.CD_RTT  ) COMPANION");
            sql.AppendLine("     ON L240V.CD_RTT = COMPANION.CD_RTT");
            sql.AppendLine("LEFT JOIN (         ");
            sql.AppendLine("  SELECT CD_KAISYA  ");
            sql.AppendLine("       , CD_TENPO   ");
            sql.AppendLine("       , CD_RTT     ");
            sql.AppendLine("       , LISTAGG(CD_SYAIN, '/') WITHIN GROUP (order by NO_SEQ) AS SC_CODE  ");
            sql.AppendLine("       , LISTAGG(MJ_SYAINYAKU, '/') WITHIN GROUP (order by NO_SEQ) AS SC_NAME  ");
            sql.AppendLine("    FROM TVWL318T                         ");
            sql.AppendLine("   GROUP BY CD_KAISYA , CD_TENPO ,CD_RTT  ");
            sql.AppendLine(" )  L318T_G  ");
            sql.AppendLine("     ON L240V.CD_RTT = L318T_G.CD_RTT");
            sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
            sql.AppendLine("       ON L240V.CD_CSTMR    = L010T.CD_CSTMR");
            sql.AppendLine(" WHERE L240V.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine(" 　AND L240V.CD_TENPO  = :CD_TENPO");

            // フロアコード
            if (cdTFloor != null) 
            {
                sql.AppendLine(" AND L301M.CD_TFLOOR = :CD_TFLOOR");
                cmd.Add(":CD_TFLOOR", cdTFloor);
            }

            // 来店通知ID
            if (rttId != null) 
            {
                sql.AppendLine(" AND L240V.CD_RTT = :CD_RTT");
                cmd.Add(":CD_RTT", rttId);
            }

            // チップNo
            if (rttId != null && chipNo != null) 
            {
                sql.AppendLine(" AND L310T.NO_RCHIP = :NO_RCHIP");
                cmd.Add(":NO_RCHIP", chipNo);
            }

            sql.AppendLine("  ORDER BY L301M.CD_TFLOOR     ");
            sql.AppendLine("       , WORK_STATUS DESC");
            sql.AppendLine("       , DD_HKYOTEI");
            sql.AppendLine("       , TM_HKYOTEI");
            sql.AppendLine("       , L240V.DT_UKETSIKE");
            sql.AppendLine("       , L310T.NO_RCHIP");
            sql.AppendLine("");
            //sql.AppendLine("ORDER BY L301M.CD_TFLOOR");
            //sql.AppendLine("       , L306T.CD_STTSWORK");
            //sql.AppendLine("       , NVL(DD_HKYOTEI,'999999')");
            //sql.AppendLine("       , NVL(TM_HKYOTEI,'9999')");
            //sql.AppendLine("       , L310T.NO_RCHIP");
            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);
            cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));


            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<CSTMR_DTO> list = new List<CSTMR_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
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
                           WHERE L241V.CD_KAISYA = :kaisya
                             AND L241V.CD_TENPO  = :tenpo
                             AND L241V.CD_RTT    = :rtt";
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
