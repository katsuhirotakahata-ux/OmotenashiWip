using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// SC9L20115_来店表示(管理モニター)のデータアクセスクラス
    /// </summary>
    class SC9L20115Repository : BaseRepository, ISC9L20115Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20115Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// ゲートカメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ゲートカメラ情報</returns>
        public DataTable GetGkameraInfoList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT TRIM(CD_GETO) AS CD_GCAMERA ");
                sql.AppendLine("     , MJ_GCAMERANM ");
                sql.AppendLine("     , MIN(NO_DISPODR) AS NO_DISPODR ");
                sql.AppendLine("  FROM TVWL201M ");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine(" GROUP BY CD_GETO ");
                sql.AppendLine("        , MJ_GCAMERANM ");
                sql.AppendLine(" ORDER BY NO_DISPODR "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 顔カメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ゲートカメラ情報</returns>
        public DataTable GetFaceCameraInfoList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("  CD_KAISYA");
                sql.AppendLine("  , CD_TENPO");
                sql.AppendLine("  , TRIM(CD_KCAMERA) as CD_GCAMERA");
                sql.AppendLine("  , MJ_KCAMERANM as MJ_GCAMERANM");
                sql.AppendLine("  , NO_DISPODR");
                sql.AppendLine("  , DT_SAKUSEI");
                sql.AppendLine("  , DT_KOSIN");
                sql.AppendLine("  , CD_SKSISYA");
                sql.AppendLine("  , CD_KSNSYA");
                sql.AppendLine("  , CD_SKSIKINO");
                sql.AppendLine("  , CD_KSNKINO");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL230M");
                sql.AppendLine("WHERE");
                sql.AppendLine("  CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  and CD_TENPO = :CD_TENPO");
                sql.AppendLine("ORDER BY");
                sql.AppendLine("  NO_DISPODR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="type">取得区分(00:来店, 10:削除)</param>
        /// <param name="excludedCameraList">除外カメラコードリスト</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetVisitNoticeList(string kaisyaCd, string tenpoCd, string type, string[] excludedCameraList = null)
        {
            DataTable dt = new DataTable();
            
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" WITH ");
                sql.AppendLine("     RAITEN AS ( ");
                sql.AppendLine("         SELECT * ");
                sql.AppendLine("           FROM TVWL225V T1 ");
                sql.AppendLine("          WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("            AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("            AND T1.KB_RTT = '0' ");
                sql.AppendLine("            AND T1.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");

                // 受付ステータス
                switch (type)
                {
                    case "00":
                        // 来店
                        sql.AppendLine("            AND T1.CD_UKEST IN('" + L2Constant.TVWL225TConst.CD_UKEST.Untreated + "', '" + L2Constant.TVWL225TConst.CD_UKEST.Welcome + "', '" + L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete + "') ");
                        break;

                    case "10":
                        // 削除
                        sql.AppendLine("            AND T1.CD_UKEST IN('" + L2Constant.TVWL225TConst.CD_UKEST.Delete + "') ");
                        break;

                    case "20":
                        // 来店～退店
                        sql.AppendLine("            AND T1.CD_UKEST IN('" + L2Constant.TVWL225TConst.CD_UKEST.Leaving + "', '" + L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete + "', '" + L2Constant.TVWL225TConst.CD_UKEST.Untreated + "', '" + L2Constant.TVWL225TConst.CD_UKEST.Welcome + "', '" + L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete + "', '" + L2Constant.TVWL225TConst.CD_UKEST.Delete + "') ");
                        break;
                }

                // 取得除外カメラコード
                sql.AppendLine(CreateConditionsGateCamera(excludedCameraList, "T1"));

                sql.AppendLine("     ) ");
                sql.AppendLine(" SELECT T1.CD_RTT ");
                sql.AppendLine("      , T1.CD_CSTMR ");
                sql.AppendLine("      , T1.CD_VCL ");
                sql.AppendLine("      , T1.CD_YOYAKU ");
                sql.AppendLine("      , T1.DT_KENTI ");
                sql.AppendLine("      , T1.CD_GCAMERA ");
                sql.AppendLine("      , T2.MJ_GCAMERANM ");
                sql.AppendLine("      , T1.FG_TOHO ");
                sql.AppendLine("      , T1.MJ_VCLPICNM ");
                sql.AppendLine("      , T1.CD_UKEST ");
                sql.AppendLine("      , T1.MJ_WELST ");
                sql.AppendLine("      , T1.FG_NEW ");
                sql.AppendLine("      , T1.KB_ONAJI ");
                sql.AppendLine("      , T1.KN_OKYAKUSE ");
                sql.AppendLine("      , T1.KN_OKYAKUME ");
                sql.AppendLine("      , T1.KJ_OKYAKUM ");
                sql.AppendLine("      , T1.KN_SIYOSEI ");
                sql.AppendLine("      , T1.KN_SIYOMEI ");
                sql.AppendLine("      , T1.KJ_SIYOM ");
                sql.AppendLine("      , T1.KJ_RIKUSIM ");
                sql.AppendLine("      , T1.KB_NOSYASYU ");
                sql.AppendLine("      , T1.CD_NOGYOTAI ");
                sql.AppendLine("      , T1.NO_NOSEIRI ");
                sql.AppendLine("      , T1.MJ_SYASYU ");
                sql.AppendLine("      , T1.MJ_COLOR ");
                sql.AppendLine("      , T1.FG_YOTEI ");
                sql.AppendLine("      , T1.CD_MOKUTEKI  ");
                sql.AppendLine("      , T1.MJ_MOKUP AS KJ_MOKUTEKI ");
                sql.AppendLine("      , T1.MJ_RTMOKUTEKI ");
                sql.AppendLine("      , T5.MJ_NYUSYUKKO AS MJ_KATUDO ");
                sql.AppendLine("      , T1.MJ_DAISYAME ");
                sql.AppendLine("      , T1.KJ_TANSCMEI ");
                sql.AppendLine("      , T1.KJ_TANSCPMEI ");
                sql.AppendLine("      , T1.KJ_MEKA ");
                sql.AppendLine("      , T1.DD_HKYOTEI ");
                sql.AppendLine("      , T1.TM_HKYOTEI ");
                sql.AppendLine("      , T1.DT_UKETSIKE ");
                sql.AppendLine("      , T1.CD_UKESYA ");
                sql.AppendLine("      , T3.KJ_SYAINMEI AS KJ_UKESYA ");
                sql.AppendLine("      , T1.FG_RYUUI AS RYUUI_FLG ");
                sql.AppendLine("      , CASE WHEN T1.CD_TODOID IS NULL THEN '0' ");
                sql.AppendLine("             WHEN T1.CD_TODOID = 0     THEN '0' ");
                sql.AppendLine("             ELSE '1' ");
                sql.AppendLine("        END AS MOUSHI_FLG ");
                sql.AppendLine("      , T1.FG_EKEA AS ECARE_FLG ");
                sql.AppendLine("      , CASE WHEN T1.MJ_SNTAGYME IS NULL THEN '0' ");
                sql.AppendLine("             ELSE '1' ");
                sql.AppendLine("        END AS GOYOMEI_FLG ");
                sql.AppendLine("      , T1.FG_TANJYOBI AS BDAY_FLG ");
                sql.AppendLine("      , CASE WHEN T1.NO_DNOSEIRI IS NULL THEN '0' ");
                sql.AppendLine("             ELSE '1' ");
                sql.AppendLine("        END AS DAISYAME_FLG ");
                sql.AppendLine("      , T1.CD_UMOKUTEKI AS CD_UMOKUTEKI ");
                sql.AppendLine("      , T1.CD_UMOKUTEKI_ALL AS CD_UMOKUTEKI_ALL ");
                sql.AppendLine("      , T1.MJ_UMOKUTEKI AS MJ_UMOKUTEKI ");
                sql.AppendLine("      , T1.KB_UMATIGAISYUTU");
                sql.AppendLine("      , T1.FG_KYUKEIGAISYUTU");
                sql.AppendLine("      , T1.DD_UMODORI ");
                sql.AppendLine("      , T1.TM_UMODORI ");
                sql.AppendLine("      , T1.FG_SRAITEN ");
                sql.AppendLine("      , T1.DT_ZRAITEN ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.NO_KYAKU ");
                sql.AppendLine("      , T1.KJ_KYAYOBI1 ");
                sql.AppendLine("      , T1.KJ_KYAYOBI2 ");
                sql.AppendLine("      , CASE WHEN T1.CD_UMOKUTEKI IS NULL THEN '0' ");
                sql.AppendLine("             WHEN T1.CD_UMOKUTEKI = :CD_UMOKUTEKI_RN  THEN '0' ");
                sql.AppendLine("             WHEN T1.CD_UMOKUTEKI = :CD_UMOKUTEKI_CW  THEN '1' ");
                sql.AppendLine("             ELSE '2' ");
                sql.AppendLine("        END AS KB_CTL ");
                sql.AppendLine("      , T1.MJ_WTANTO ");
                sql.AppendLine("      , T1.CD_TFLOOR ");
                sql.AppendLine("      , T1.CD_TAREA ");
                sql.AppendLine("      , T1.MJ_SNTAGYME ");
                sql.AppendLine("      , T1.KJ_DRIKUSIM ");
                sql.AppendLine("      , T1.KB_DNOSYASYU ");
                sql.AppendLine("      , T1.CD_DNOGYOTAI ");
                sql.AppendLine("      , T1.CD_DNOGYOTAID ");
                sql.AppendLine("      , T1.NO_DNOSEIRI ");
                sql.AppendLine("      , T1.MJ_DAISYAME ");
                sql.AppendLine("      , T1.KB_DAISYA ");
                sql.AppendLine("      , T1.DD_MIRAIYOTEI ");
                sql.AppendLine("      , T1.TM_MIRAIYOTEI ");
                sql.AppendLine("      , T1.MJ_MIRAIYOTEI ");
                sql.AppendLine("      , T1.DT_SYUKOYT ");
                sql.AppendLine("      , T1.CD_NYUSYUKKO ");
                sql.AppendLine("      , T1.KB_TOROKMOT ");
                sql.AppendLine("   FROM RAITEN T1 ");
                sql.AppendLine("   LEFT JOIN (  ");
                sql.AppendLine("        SELECT T4.CD_GETO ");
                sql.AppendLine("             , MIN(T4.MJ_GCAMERANM) AS MJ_GCAMERANM ");
                sql.AppendLine("          FROM TVWL201M T4 ");
                sql.AppendLine("         WHERE T4.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("           AND T4.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("         GROUP BY ");
                sql.AppendLine("               T4.CD_GETO ");
                sql.AppendLine("   ) T2 ");
                sql.AppendLine("     ON T1.CD_GCAMERA = T2.CD_GETO ");
                sql.AppendLine("   LEFT JOIN TVWL224V T3 ");
                sql.AppendLine("     ON T3.CD_KAISYA = T1.CD_KAISYA ");
                sql.AppendLine("    AND T3.CD_TENPO = T1.CD_TENPO ");
                sql.AppendLine("    AND T3.CD_SYAIN = T1.CD_UKESYA ");
                sql.AppendLine("   LEFT JOIN TVWL105M T5 ");
                sql.AppendLine("     ON T1.CD_KAISYA = T5.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T5.CD_TENPO ");
                sql.AppendLine("    AND T1.CD_NYUSYUKKO = T5.CD_NYUSYUKKO ");

                // ソート順
                switch (type)
                {
                    case "00":
                        // 来店
                        sql.AppendLine("  ORDER BY T1.DT_KENTI DESC ");
                        sql.AppendLine("         , T1.CD_RTT "); 
                        break;

                    case "10":
                        // 削除
                        sql.AppendLine("  ORDER BY T1.DT_UKETSIKE DESC ");
                        sql.AppendLine("         , T1.CD_RTT "); 
                        break;

                    case "20":
                        // 来店～退店
                        sql.AppendLine("  ORDER BY T1.DT_KENTI DESC ");
                        sql.AppendLine("         , T1.CD_RTT ");
                        break;
                }

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":CD_UMOKUTEKI_RN", L2Constant.TVWL221MConst.CD_MOKUTEKI.VisitPurposeNotSet);
                command.Add(":CD_UMOKUTEKI_CW", L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit);
                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 来店通知と紐づく仮予約件数を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="type">取得区分(00:来店, 10:削除)</param>
        /// <param name="excludedCameraList">除外カメラコードリスト</param>
        /// <returns>来店通知情報</returns>
        public int GetYoyakuKohoCount(string cdKaisya,string cdTenpo,string dtYoyaku,string NoNoseiri)
        {
            int count = -1;
            string Noseiri = NoNoseiri.PadLeft(4, '0');

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.Append("SELECT ");
                sb.Append("    COUNT(1) ");
                sb.Append("FROM ");
                sb.Append("    ( ");
                sb.Append("        SELECT DISTINCT ");
                sb.Append("            CD_CSTMR ");
                sb.Append("            , CD_VCL ");
                sb.Append("        FROM ");
                sb.Append("            TVWL101T ");
                sb.Append("        WHERE ");
                sb.Append("            CD_KAISYA = :CD_KAISYA ");
                sb.Append("            AND CD_TENPO = :CD_TENPO ");
                sb.Append("            AND DT_YOYAKU = :DT_YOYAKU ");
                sb.Append("            AND NO_NOSEIRI = :NO_NOSEIRI ");
                sb.Append("            AND MJ_MOKUP IS NOT NULL ");
                sb.Append("            AND KB_DELETE <> 1 ");
                sb.Append("            AND KB_TEMP = :KB_TEMP ");
                //来店目的Viewに存在していることを条件とする。
                sb.Append("            AND EXISTS ( ");
                sb.Append("                SELECT ");
                sb.Append("                    1 ");
                sb.Append("                FROM ");
                sb.Append("                    TVWL107V V ");
                sb.Append("                WHERE ");
                sb.Append("                    V.CD_YOYAKU = TVWL101T.CD_YOYAKU ");
                sb.Append("            ) ");
                sb.Append("    ) TEMP ");

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":DT_YOYAKU", dtYoyaku);
                command.Add(":NO_NOSEIRI", Noseiri);
                command.Add(":KB_TEMP", L0Constant.TVWL101TConst.KB_TEMP.TEMP);

                // 実行
                count = Convert.ToInt32(this.ExecuteScalar(command));
            }
            return count;
        }

        /// <summary>
        /// 来店通知と紐づく仮予約件数を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="type">取得区分(00:来店, 10:削除)</param>
        /// <param name="excludedCameraList">除外カメラコードリスト</param>
        /// <returns>来店通知情報</returns>
        public TVWL101TDTO CheckKbTempTVWL101T(decimal CdYoyaku)
        {
            DataTable dt = new DataTable();
            TVWL101TDTO ret = new TVWL101TDTO();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine(" KB_TEMP");
                sb.AppendLine("FROM");
                sb.AppendLine(" TVWL101T");
                sb.AppendLine("WHERE");
                sb.AppendLine(" CD_YOYAKU = :CD_YOYAKU");
                command.CommandText = sb.ToString();

                command.Add(":CD_YOYAKU", CdYoyaku);

                // 実行
                this.Fill(dt, command);

                CommonUtil.SetDTOValueFromDataTable(ret,dt);
            }

            return ret;
        }

        /// <summary>
        /// 来店目的情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的情報</returns>
        public DataTable GetRaitenmokutekiList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_KAISYA");
                sql.AppendLine("     , CD_TENPO");
                sql.AppendLine("     , CD_MOKUTEKI");
                sql.AppendLine("     , KB_MOKUTEKI");
                sql.AppendLine("     , MJ_MOKUTEKI");
                sql.AppendLine("  FROM TVWL221M");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND MJ_RSIYO = :MJ_RSIYO");
                sql.AppendLine("   AND MJ_SIYO = :MJ_SIYO");
                sql.AppendLine(" ORDER BY CD_MOKUTEKI");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":MJ_RSIYO", L2Constant.TVWL221MConst.MJ_RSIYO.Use);
                command.Add(":MJ_SIYO", L2Constant.TVWL221MConst.MJ_SIYO.Use);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }



        /// <summary>
        /// アンドン情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>アンドン情報</returns>
        public DataTable GetAndonInfo(string kaisyaCd, string tenpoCd) {

            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT COUNT(*) AS NO_CNTVIS");
                sql.AppendLine("      , SUM(T3.NO_CNTSVC) AS NO_CNTSVC ");
                sql.AppendLine("      , SUM(T3.NO_CNTCW) AS NO_CNTCW ");
                sql.AppendLine("      , SUM(T3.NO_CNTNEW) AS NO_CNTNEW ");
                sql.AppendLine("      , SUM(T3.NO_CNTOTH) + SUM(T3.NO_CNTOTH2) AS NO_CNTOTH ");
                sql.AppendLine("   FROM ( ");
                sql.AppendLine("     SELECT T1.CD_RTT ");
                sql.AppendLine("          , MAX(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_1 THEN 1 ELSE 0 END) AS NO_CNTSVC ");
                sql.AppendLine("          , MAX(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_2 THEN 1 ELSE 0 END) AS NO_CNTCW ");
                sql.AppendLine("          , MAX(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_3 THEN 1 ELSE 0 END) AS NO_CNTNEW ");
                sql.AppendLine("          , SUM(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_4 THEN 1 ELSE 0 END) AS NO_CNTOTH ");
                sql.AppendLine("          , MAX(CASE WHEN T2.CD_YOYAKU IS NULL AND T1.CD_UMOKUTEKI = '98' THEN 1 ELSE 0 END) AS NO_CNTOTH2 ");
                sql.AppendLine("       FROM TVWL225T T1 ");
                sql.AppendLine("      LEFT JOIN TVWL101T T2 ");
                sql.AppendLine("         ON T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("        AND (T2.KB_DELETE IS NULL OR T2.KB_DELETE = :KB_DELETE) ");
                sql.AppendLine("      LEFT JOIN TVWL221M T3 ");
                sql.AppendLine("         ON T2.CD_KAISYA = T3.CD_KAISYA ");
                sql.AppendLine("        AND T2.CD_TENPO = T3.CD_TENPO ");
                sql.AppendLine("        AND T2.CD_MOKUTEKI = T3.CD_MOKUTEKI ");
                sql.AppendLine("      WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("        AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("        AND T1.KB_RTT = :KB_RTT ");
                sql.AppendLine("        AND T1.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("        AND T1.DT_UKETSIKE IS NOT NULL ");
                sql.AppendLine("        AND T1.CD_UKEST IN (:CD_UKEST_30, :CD_UKEST_60) ");
                sql.AppendLine("      GROUP BY ");
                sql.AppendLine("            T1.CD_RTT ");
                sql.AppendLine("   ) T3 "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":KB_RTT", L2Constant.TVWL225TConst.KB_RTT.NotificationTarget);
                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                command.Add(":CD_UKEST_60", L2Constant.TVWL225TConst.CD_UKEST.Leaving);
                command.Add(":KB_MOKUTEKI_1", L2Constant.TVWL221MConst.KB_MOKUTEKI.Service);
                command.Add(":KB_MOKUTEKI_2", L2Constant.TVWL221MConst.KB_MOKUTEKI.CarWash);
                command.Add(":KB_MOKUTEKI_3", L2Constant.TVWL221MConst.KB_MOKUTEKI.Negotiation);
                command.Add(":KB_MOKUTEKI_4", L2Constant.TVWL221MConst.KB_MOKUTEKI.Other);
                command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.UnDelete);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新結果</returns>
        public int DeleteVisitChip(decimal RaitenTutiId)
        {
            //　受付ステータス更新
            int ret = UpdateUketukeStatus(RaitenTutiId, L2Constant.TVWL225TConst.CD_UKEST.Delete);

            return ret;
        }

        /// <summary>
        /// 複製先来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="userId">ユーザID</param>
        /// <returns>更新結果</returns>
        public int DeleteCopyVisitChip(decimal RaitenTutiId, string userId)
        {
            //　受付ステータス更新
            int ret = DeleteCopyVisitChip(RaitenTutiId, L2Constant.TVWL225TConst.CD_UKEST.Delete, userId);

            return ret;
        }


        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="UketukeStatus">受付ｽﾃｰﾀｽ</param>
        /// <returns>更新結果</returns>
        public int DeleteCancelVisitChip(decimal RaitenTutiId, string UketukeStatus)
        {
            //　受付ステータス更新
            return UpdateUketukeStatus(RaitenTutiId, UketukeStatus);
        }



        /// <summary>
        /// 入庫来店予約情報取得(来店通知IDから来店予約が紐づけられるとき)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtRaiten">来店日</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>入庫来店予約情報</returns>
        public DataTable GetNyuukoRaitenYoyakuFromRaitenTuuti(string cdKaisya, string cdTenpo, string dtRaiten, decimal RaitenTutiId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("    T101.CD_RTT");
                sql.AppendLine("    , T101.CD_YOYAKU");
                sql.AppendLine("    , T101.DT_YOYAKU");
                sql.AppendLine("    , T101.TM_YOTEI");
                sql.AppendLine("FROM TVWL101T T101");
                sql.AppendLine("WHERE");
                sql.AppendLine("    CD_SMBYOYAKU IN ");
                sql.AppendLine("        (");
                sql.AppendLine("            SELECT ");
                sql.AppendLine("                '0' || substr(CD_SMBYOYAKU, 2)");
                sql.AppendLine("            FROM TVWL101T");
                sql.AppendLine("            WHERE");
                sql.AppendLine("                CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("                AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("                AND CD_RTT =  :CD_RTT");
                sql.AppendLine("                AND CD_NYUSYUKKO IN ('" + L3Constant.DB_L1.CD_NYUSYUKKO.HIKITORINOSYA + "', '"
                                                                              + L3Constant.DB_L1.CD_NYUSYUKKO.NOSYA + "', '"
                                                                              + L3Constant.DB_L1.CD_NYUSYUKKO.HIKIWATASHI_HIKITORI + "', '"
                                                                              + L3Constant.DB_L1.CD_NYUSYUKKO.HIKIWATASHI_AZUKARI + "')");
                sql.AppendLine("                AND CD_STATUS = '" + L1Constant.TVWL101TConst.CD_STATUS.ComingStore + "'");
                sql.AppendLine("        )");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("    AND DT_YOYAKU <> :DT_RAITEN ");
                // 当日以外

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":DT_RAITEN", dtRaiten);
                command.Add(":CD_RTT", RaitenTutiId);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }




        /// <summary>
        /// 入庫来店予約情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <returns>入庫来店予約情報</returns>
        public DataTable GetNyuukoRaitenYoyaku(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("          T101.CD_RTT");
                sql.AppendLine("          , T101.CD_YOYAKU");
                sql.AppendLine("          , T101.DT_YOYAKU");
                sql.AppendLine("          , T101.TM_YOTEI");
                sql.AppendLine("FROM TVWL101T T101");
                sql.AppendLine("WHERE");
                sql.AppendLine("          CD_SMBYOYAKU IN ");
                sql.AppendLine("            (");
                sql.AppendLine("                SELECT '0' || substr(CD_SMBYOYAKU, 2)");
                sql.AppendLine("                FROM");
                sql.AppendLine("                 (");
                sql.AppendLine("                    SELECT ");
                sql.AppendLine("                        CD_SMBYOYAKU");
                sql.AppendLine("                        , RANK() over(order by TM_YOTEI) RANK");
                sql.AppendLine("                    FROM TVWL101T");
                sql.AppendLine("                    WHERE");
                sql.AppendLine("                          CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("                      AND CD_TENPO = :CD_TENPO  ");
                sql.AppendLine("                      AND CD_VCL = :CD_VCL  ");
                sql.AppendLine("                      AND CD_CSTMR = :CD_CSTMR  ");
                sql.AppendLine("                      AND DT_YOYAKU = :DT_RAITEN ");
                sql.AppendLine("                      AND CD_NYUSYUKKO IN ('" + L3Constant.DB_L1.CD_NYUSYUKKO.HIKITORINOSYA + "', '"
                                                                                + L3Constant.DB_L1.CD_NYUSYUKKO.NOSYA + "', '"
                                                                                + L3Constant.DB_L1.CD_NYUSYUKKO.HIKIWATASHI_HIKITORI + "', '"
                                                                                + L3Constant.DB_L1.CD_NYUSYUKKO.HIKIWATASHI_AZUKARI + "')");
                sql.AppendLine("                      AND CD_STATUS = '" + L1Constant.TVWL101TConst.CD_STATUS.ComingStore + "'");
                sql.AppendLine("                 )");
                sql.AppendLine("               WHERE RANK = 1");
                sql.AppendLine("            )");
                sql.AppendLine("          AND CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("          AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("          AND DT_YOYAKU <> :DT_RAITEN "); // 当日以外


                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":DT_RAITEN", dtRaiten);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }



        /// <summary>
        /// 来店通知ID更新
        /// </summary>
        /// <param name="Yoyakuid">予約ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新件数</returns>
        public int UpdateRaitenTutiId(decimal Yoyakuid, decimal RaitenTutiId) {

            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("update TVWL101T");
                sql.AppendLine("set CD_RTT = :CD_RTT");
                sql.AppendLine("    , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("    , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("    , DT_KOSIN = SYSDATE ");
                sql.AppendLine("where CD_YOYAKU = :CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", RaitenTutiId);
                command.Add(":CD_YOYAKU", Yoyakuid);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;

        }

        /// <summary>
        /// 来店通知を作成
        /// </summary>
        /// <param name="dto">設定情報</param>
        /// <param name="RaitenTutiId">出庫来店通知ID</param>
        /// <returns>作成件数</returns>
        public int InsertRaitenTuuti(TVWL225TDTO dto, decimal RaitenTutiId)
        {
            DbCommand command = this.Connection.CreateCommand();


            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" INSERT");
            sql.AppendLine("            INTO TVWL225T(");
            sql.AppendLine("                CD_RTT");
            sql.AppendLine("              , CD_KAISYA");
            sql.AppendLine("              , CD_TENPO");
            sql.AppendLine("              , DT_KENTI");
            sql.AppendLine("              , DT_UKETSIKE");
            sql.AppendLine("              , KJ_RIKUSIM");
            sql.AppendLine("              , KB_NOSYASYU");
            sql.AppendLine("              , CD_NOGYOTAI");
            sql.AppendLine("              , NO_NOSEIRI");
            sql.AppendLine("              , CD_GCAMERA");
            sql.AppendLine("              , KB_SYASYU");
            sql.AppendLine("              , KB_INOUT");
            sql.AppendLine("              , MJ_VCLPICNM");
            sql.AppendLine("              , KB_RTT");
            sql.AppendLine("              , CD_CSTMR");
            sql.AppendLine("              , KB_ONAJI");
            sql.AppendLine("              , KN_OKYAKUSE");
            sql.AppendLine("              , KN_OKYAKUME");
            sql.AppendLine("              , KJ_OKYAKUM");
            sql.AppendLine("              , KN_SIYOSEI");
            sql.AppendLine("              , KN_SIYOMEI");
            sql.AppendLine("              , KJ_SIYOM");
            sql.AppendLine("              , KJ_TANSCMEI");
            sql.AppendLine("              , KJ_TANSCPMEI");
            sql.AppendLine("              , KJ_KYYOBIT1");
            sql.AppendLine("              , KJ_KYAYOBI1");
            sql.AppendLine("              , KJ_KYYOBIT2");
            sql.AppendLine("              , KJ_KYAYOBI2");
            sql.AppendLine("              , CD_VCL");
            sql.AppendLine("              , MJ_SYASYU");
            sql.AppendLine("              , MJ_COLOR");
            sql.AppendLine("              , DT_SHODO");
            sql.AppendLine("              , MJ_KONYUTENPO");
            sql.AppendLine("              , FG_NEW");
            sql.AppendLine("              , FG_YOTEI");
            sql.AppendLine("              , FG_TOHO");
            sql.AppendLine("              , CD_YOYAKU");
            sql.AppendLine("              , FG_YOYAKU");
            sql.AppendLine("              , MJ_RTMOKUTEKI");
            sql.AppendLine("              , CD_TODOID");
            sql.AppendLine("              , FG_RYUUI");
            sql.AppendLine("              , FG_TOKUBETU");
            sql.AppendLine("              , FG_TANJYOBI");
            sql.AppendLine("              , FG_EKEA");
            sql.AppendLine("              , CD_UKEST");
            sql.AppendLine("              , MJ_SNTAGYME");
            sql.AppendLine("              , FG_SRAITEN");
            sql.AppendLine("              , DT_ZRAITEN");
            sql.AppendLine("              , FG_RUIJIYOYAKU");
            sql.AppendLine("              , DT_SAKUSEI");
            sql.AppendLine("              , DT_KOSIN");
            sql.AppendLine("              , CD_SKSISYA");
            sql.AppendLine("              , CD_KSNSYA");
            sql.AppendLine("              , CD_SKSIKINO");
            sql.AppendLine("              , CD_KSNKINO");
            sql.AppendLine("              , CD_UMOKUTEKI");
            sql.AppendLine("              , MJ_UMOKUTEKI");
            sql.AppendLine("              , KB_UMATIGAISYUTU");
            sql.AppendLine("              , DD_UMODORI");
            sql.AppendLine("              , TM_UMODORI");
            sql.AppendLine("              , DD_SGYOED");
            sql.AppendLine("              , TM_SGYOED");
            sql.AppendLine("              , NO_WASH");
            sql.AppendLine("              , KB_WASHMOTO");
            sql.AppendLine("              , MJ_MEM");
            sql.AppendLine("              , DD_MIRAIYOTEI");
            sql.AppendLine("              , TM_MIRAIYOTEI");
            sql.AppendLine("              , MJ_MIRAIYOTEI");
            sql.AppendLine("              , FG_KYUKEIGAISYUTU");
            sql.AppendLine("              , CD_UKESYA");
            sql.AppendLine("              , DT_TAITEN");
            sql.AppendLine("            )");
            sql.AppendLine("            ");
            sql.AppendLine("                SELECT");
            sql.AppendLine("                  :NEW_CD_RTT");
            sql.AppendLine("                  , CD_KAISYA");
            sql.AppendLine("                  , CD_TENPO");
            sql.AppendLine("                  , :DT_KENTI");
            sql.AppendLine("                  , :DT_UKETSIKE");
            sql.AppendLine("                  , KJ_RIKUSIM");
            sql.AppendLine("                  , KB_NOSYASYU");
            sql.AppendLine("                  , CD_NOGYOTAI");
            sql.AppendLine("                  , NO_NOSEIRI");
            sql.AppendLine("                  , CD_GCAMERA");
            sql.AppendLine("                  , KB_SYASYU");
            sql.AppendLine("                  , :KB_INOUT");
            sql.AppendLine("                  , MJ_VCLPICNM");
            sql.AppendLine("                  , KB_RTT");
            sql.AppendLine("                  , CD_CSTMR");
            sql.AppendLine("                  , KB_ONAJI");
            sql.AppendLine("                  , KN_OKYAKUSE");
            sql.AppendLine("                  , KN_OKYAKUME");
            sql.AppendLine("                  , KJ_OKYAKUM");
            sql.AppendLine("                  , KN_SIYOSEI");
            sql.AppendLine("                  , KN_SIYOMEI");
            sql.AppendLine("                  , KJ_SIYOM");
            sql.AppendLine("                  , KJ_TANSCMEI");
            sql.AppendLine("                  , KJ_TANSCPMEI");
            sql.AppendLine("                  , KJ_KYYOBIT1");
            sql.AppendLine("                  , KJ_KYAYOBI1");
            sql.AppendLine("                  , KJ_KYYOBIT2");
            sql.AppendLine("                  , KJ_KYAYOBI2");
            sql.AppendLine("                  , CD_VCL");
            sql.AppendLine("                  , MJ_SYASYU");
            sql.AppendLine("                  , MJ_COLOR");
            sql.AppendLine("                  , DT_SHODO");
            sql.AppendLine("                  , MJ_KONYUTENPO");
            sql.AppendLine("                  , FG_NEW");
            sql.AppendLine("                  , FG_YOTEI");
            sql.AppendLine("                  , FG_TOHO");
            sql.AppendLine("                  , :CD_YOYAKU");
            sql.AppendLine("                  , FG_YOYAKU");
            sql.AppendLine("                  , MJ_RTMOKUTEKI");
            sql.AppendLine("                  , CD_TODOID");
            sql.AppendLine("                  , FG_RYUUI");
            sql.AppendLine("                  , FG_TOKUBETU");
            sql.AppendLine("                  , FG_TANJYOBI");
            sql.AppendLine("                  , FG_EKEA");
            sql.AppendLine("                  , :CD_UKEST");
            sql.AppendLine("                  , MJ_SNTAGYME");
            sql.AppendLine("                  , FG_SRAITEN");
            sql.AppendLine("                  , DT_ZRAITEN");
            sql.AppendLine("                  , FG_RUIJIYOYAKU");
            sql.AppendLine("                  , SYSDATE");
            sql.AppendLine("                  , SYSDATE");
            sql.AppendLine("                  , :CD_SKSISYA");
            sql.AppendLine("                  , :CD_KSNSYA");
            sql.AppendLine("                  , :CD_SKSIKINO");
            sql.AppendLine("                  , :CD_KSNKINO");
            sql.AppendLine("                  , CD_UMOKUTEKI");
            sql.AppendLine("                  , MJ_UMOKUTEKI");
            sql.AppendLine("                  , KB_UMATIGAISYUTU");
            sql.AppendLine("                  , DD_UMODORI");
            sql.AppendLine("                  , TM_UMODORI");
            sql.AppendLine("                  , DD_SGYOED");
            sql.AppendLine("                  , TM_SGYOED");
            sql.AppendLine("                  , NO_WASH");
            sql.AppendLine("                  , KB_WASHMOTO");
            sql.AppendLine("                  , MJ_MEM");
            sql.AppendLine("                  , DD_MIRAIYOTEI");
            sql.AppendLine("                  , TM_MIRAIYOTEI");
            sql.AppendLine("                  , MJ_MIRAIYOTEI");
            sql.AppendLine("                  , FG_KYUKEIGAISYUTU");
            sql.AppendLine("                  , :CD_UKESYA");
            sql.AppendLine("                  , :DT_TAITEN");
            sql.AppendLine("                FROM");
            sql.AppendLine("                    TVWL225T");
            sql.AppendLine("                WHERE");
            sql.AppendLine("                    CD_RTT = :CD_RTT");


            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":NEW_CD_RTT", ChangeNulltoDBNull(dto.CdRtt));// 来店通知ID
            command.Add(":DT_KENTI", ChangeNulltoDBNull(dto.DtKenti));// 検知日時
            command.Add(":DT_UKETSIKE", ChangeNulltoDBNull(dto.DtUketsike));// 受付日時
            command.Add(":KB_INOUT", ChangeNulltoDBNull(dto.KbInout));// 入出区分
            command.Add(":CD_YOYAKU", ChangeNulltoDBNull(dto.CdYoyaku));// 予約ID
            command.Add(":CD_UKEST", ChangeNulltoDBNull(dto.CdUkest));// 受付ステータス
            command.Add(":CD_UKESYA", ChangeNulltoDBNull(dto.CdUkesya));// 受付ユーザーID
            command.Add(":DT_TAITEN", ChangeNulltoDBNull(dto.DtTaiten));// 退店日時
            command.Add(":CD_SKSISYA", this.ProgramId);// データ作成ユーザーID
            command.Add(":CD_KSNSYA", this.UserId);// データ更新ユーザーID
            command.Add(":CD_SKSIKINO", this.ProgramId);// データ作成アプリＩＤ
            command.Add(":CD_KSNKINO", this.ProgramId);// データ更新アプリＩＤ
            command.Add(":CD_RTT", RaitenTutiId);// 出庫予約の来店通知ID
            return this.ExecuteNonQuery(command);
        }


        #endregion

        #region 非公開関数

        /// <summary>
        /// 来店通知の受付ステータスを更新
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="ukStatus">受付ステータス</param>
        /// <returns></returns>
        private int UpdateUketukeStatus(decimal RaitenTutiId, string ukStatus)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" UPDATE TVWL225T ");
                sql.AppendLine("    SET CD_UKEST = :CD_UKEST ");

                if (L2Constant.TVWL225TConst.CD_UKEST.Delete.Equals(ukStatus))
                {
                    // 削除の場合は以下も更新
                    sql.AppendLine("      , DT_UKETSIKE = SYSDATE ");
                    sql.AppendLine("      , CD_UKESYA = :CD_UKESYA ");
                    command.Add(":CD_UKESYA", this.UserId.Split('@')[0]);
                }

                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE CD_RTT = :CD_RTT "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_UKEST", ukStatus);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店通知の受付ステータスを更新
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="ukStatus">受付ステータス</param>
        /// <param name="userId">ユーザID</param>
        /// <returns></returns>
        private int DeleteCopyVisitChip(decimal RaitenTutiId, string ukStatus, string userId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" UPDATE TVWL225T ");
                sql.AppendLine("    SET CD_UKEST = :CD_UKEST ");
                sql.AppendLine("      , DT_UKETSIKE = SYSDATE ");
                sql.AppendLine("      , CD_UKESYA = :CD_UKESYA ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");


                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_UKEST", ukStatus);
                command.Add(":CD_UKESYA", userId.Split('@')[0]);
                command.Add(":CD_KSNSYA", userId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", RaitenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }


        /// <summary>
        /// 非通知車両の削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="ukStatus">受付ステータス</param>
        /// <returns></returns>
        private int DeleteHitutiSyaryo(decimal HtSyaryoId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE FROM TVWL228T ");
                sql.AppendLine("  WHERE CD_HTSYARYO = :CD_HTSYARYO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HTSYARYO", HtSyaryoId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店_客リストの存在有無を判定
        /// </summary>
        /// <param name="RaitenTutiId"></param>
        /// <returns></returns>
        private bool ExistVisitFaceInfo(DbTransaction tx,decimal RaitenTutiId) {

            bool ret = false;
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT CD_RTT ");
                sql.AppendLine("   FROM TVWL227T ");
                sql.AppendLine("  WHERE CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_RTT", RaitenTutiId);

                // 実行
                this.Fill(dt, command);

                if (dt.Rows.Count > 0) 
                {
                    ret = true;
                }
            }

            return ret;
        }

        /// <summary>
        /// 来店通知情報取得時のゲートカメラの取得条件を生成します。
        /// </summary>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <param name="tablePreFix">来店通知テーブルのSQL上のテーブル名</param>
        /// <returns>ゲートカメラの取得条件を</returns>
        private string CreateConditionsGateCamera(string[] cameraCdList, string tablePreFix)
        {
            StringBuilder con = new StringBuilder();

            // 取得除外カメラコード
            if (cameraCdList != null && cameraCdList.Count() != 0)
            {
                con.Append("   AND (" + tablePreFix + ".CD_GCAMERA NOT IN (");
                for (int i = 0; i < cameraCdList.Length; i++)
                {
                    if (string.IsNullOrEmpty(cameraCdList[i]))
                    {
                        continue;
                    }

                    if (i == 0)
                    {
                        con.Append("'" + cameraCdList[i] + "'");
                    }
                    else
                    {
                        con.Append(", '" + cameraCdList[i] + "'");
                    }
                }

                con.Append(")");

                // ゲートカメラ未指定時の取得条件追加　
                con.AppendLine(" OR T1.CD_GCAMERA IS NULL)");
            }

            return con.ToString();
        }

        /// <summary>
        /// 来店通知情報取得時の顔カメラの取得条件を生成します。
        /// </summary>
        /// <param name="cameraCdList">取得除外顔カメラコード</param>
        /// <param name="tablePreFix">来店通知テーブルのSQL上のテーブル名</param>
        /// <returns>顔カメラの取得条件を</returns>
        private string CreateConditionsFaceCamera(string[] cameraCdList, string tablePreFix)
        {
            StringBuilder con = new StringBuilder();

            // 取得除外カメラコード
            if (cameraCdList != null && cameraCdList.Count() != 0)
            {
                con.Append("   AND " + tablePreFix + ".CD_KCAMERA NOT IN (");
                for (int i = 0; i < cameraCdList.Length; i++)
                {
                    if (string.IsNullOrEmpty(cameraCdList[i]))
                    {
                        continue;
                    }

                    if (i == 0)
                    {
                        con.Append("'" + cameraCdList[i] + "'");
                    }
                    else
                    {
                        con.Append(", '" + cameraCdList[i] + "'");
                    }
                }
                con.AppendLine(")");
            }

            return con.ToString();
        }

        /// <summary>
        /// 来店通知情報取得時のナンバー・氏名の取得条件を生成します。
        /// </summary>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="tablePreFix">来店通知テーブルのSQL上のテーブル名</param>
        /// <param name="command">DbCommand</param>
        /// <returns></returns>
        private string CreateConditionsSearchParam(string searchType, string searchValue, string tablePreFix, DbCommand command)
        {
            StringBuilder con = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(searchType) && !string.IsNullOrWhiteSpace(searchValue))
            {
                if (searchType.Equals("1"))
                {
                    // 検索タイプが「ナンバー」の場合
                    con.AppendLine("    AND " + tablePreFix + ".NO_NOSEIRI = :NO_NOSEIRI");

                    // 登録NO整理番号(左0埋め)
                    string keyNoSeiriNo = Microsoft.VisualBasic.Strings.StrConv(searchValue, Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
                    command.Add(":NO_NOSEIRI", keyNoSeiriNo.PadLeft(4, '0'));
                }
                else if (searchType.Equals("2"))
                {
                    // 検索タイプが「顧客氏名」
                    con.AppendLine("    AND (   " + tablePreFix + ".KN_OKYAKUSE LIKE '%' || :KN_MEI || '%'");
                    con.AppendLine("         OR " + tablePreFix + ".KN_OKYAKUME LIKE '%' || :KN_MEI || '%'");
                    con.AppendLine("         OR " + tablePreFix + ".KJ_OKYAKUM LIKE '%' || :KJ_MEI || '%'");
                    con.AppendLine("         OR " + tablePreFix + ".KN_SIYOSEI LIKE '%' || :KN_MEI || '%'");
                    con.AppendLine("         OR " + tablePreFix + ".KN_SIYOMEI LIKE '%' || :KN_MEI || '%'");
                    con.AppendLine("         OR " + tablePreFix + ".KJ_SIYOM LIKE '%' || :KJ_MEI || '%'");
                    con.AppendLine("        )");

                    // 半角カナ変換
                    string searchValueKana = Microsoft.VisualBasic.Strings.StrConv(searchValue,
                                Microsoft.VisualBasic.VbStrConv.Katakana |
                                Microsoft.VisualBasic.VbStrConv.Narrow,
                                0x411);
                    command.Add(":KN_MEI", searchValueKana);
                    command.Add(":KJ_MEI", searchValue);
                }
            }

            return con.ToString();
        }



        /// <summary>
        /// nullをDBNullに変換して返す
        /// </summary>
        /// <param name="value">object</param>
        /// <returns>object</returns>
        private object ChangeNulltoDBNull(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }
            return value;
        }
        #endregion
    }
}
