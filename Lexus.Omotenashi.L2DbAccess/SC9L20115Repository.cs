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
using Lexus.Omotenashi.L0DbAccess.DTO;
using TVWL101TDTO = Lexus.Omotenashi.L2DbAccess.DTO.TVWL101TDTO;
using TVWL225TDTO = Lexus.Omotenashi.L2DbAccess.DTO.TVWL225TDTO;
using static Lexus.Omotenashi.Common.Constant.L0Constant;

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
        #region 公開定数
        /// <summary>
        /// 共通コード
        /// </summary>
        public class CommonCode
        {
            /// <summary>
            /// 会社コード(全会社共通)
            /// </summary>
            public const string KaisyaCode = "  ";

            /// <summary>
            /// 店舗コード(全店舗共通)
            /// </summary>
            public const string TenpoCode = "   ";

        }

        /// <summary>
        /// 告知対象判定
        /// </summary>
        private const int IS_NOTICE_REDIPIENTS = 1;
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
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine(" GROUP BY CD_HANBAITEN ");
                sql.AppendLine("        , CD_GETO ");
                sql.AppendLine("        , MJ_GCAMERANM ");
                sql.AppendLine(" ORDER BY NO_DISPODR ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  and CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  and CD_TENPO = :CD_TENPO");
                sql.AppendLine("ORDER BY");
                sql.AppendLine("  NO_DISPODR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("          WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("            AND T1.CD_KAISYA = :CD_KAISYA ");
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
                sql.AppendLine("        SELECT T4.CD_HANBAITEN ");
                sql.AppendLine("             , T4.CD_GETO ");
                sql.AppendLine("             , MIN(T4.MJ_GCAMERANM) AS MJ_GCAMERANM ");
                sql.AppendLine("          FROM TVWL201M T4 ");
                sql.AppendLine("         WHERE T4.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("           AND T4.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("           AND T4.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("         GROUP BY ");
                sql.AppendLine("               CD_HANBAITEN, T4.CD_GETO ");
                sql.AppendLine("   ) T2 ");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_GCAMERA = T2.CD_GETO ");
                sql.AppendLine("   LEFT JOIN TVWL224V T3 ");
                sql.AppendLine("     ON T3.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("    AND T3.CD_KAISYA = T1.CD_KAISYA ");
                sql.AppendLine("    AND T3.CD_TENPO = T1.CD_TENPO ");
                sql.AppendLine("    AND T3.CD_SYAIN = T1.CD_UKESYA ");
                sql.AppendLine("   LEFT JOIN TVWL105M T5 ");
                sql.AppendLine("     ON T1.CD_HANBAITEN = T5.CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = T5.CD_KAISYA ");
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
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
        public int GetYoyakuKohoCount(string cdKaisya, string cdTenpo, string dtYoyaku, string NoNoseiri)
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
                sb.Append("            CD_HANBAITEN = :CD_HANBAITEN ");
                sb.Append("            AND CD_KAISYA = :CD_KAISYA ");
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
                sb.Append("                    V.CD_HANBAITEN = TVWL101T.CD_HANBAITEN ");
                sb.Append("                    AND V.CD_YOYAKU = TVWL101T.CD_YOYAKU ");
                sb.Append("            ) ");
                sb.Append("    ) TEMP ");

                command.CommandText = sb.ToString();
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_YOYAKU = :CD_YOYAKU");
                command.CommandText = sb.ToString();

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", CdYoyaku);

                // 実行
                this.Fill(dt, command);

                CommonUtil.SetDTOValueFromDataTable(ret, dt);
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
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND MJ_RSIYO = :MJ_RSIYO");
                sql.AppendLine("   AND MJ_SIYO = :MJ_SIYO");
                sql.AppendLine(" ORDER BY TO_NUMBER(CD_MOKUTEKI)");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
        public DataTable GetAndonInfo(string kaisyaCd, string tenpoCd)
        {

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
                sql.AppendLine("         ON T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("        AND T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("        AND (T2.KB_DELETE IS NULL OR T2.KB_DELETE = :KB_DELETE) ");
                sql.AppendLine("      LEFT JOIN TVWL221M T3 ");
                sql.AppendLine("         ON T2.CD_HANBAITEN = T3.CD_HANBAITEN ");
                sql.AppendLine("        AND T2.CD_KAISYA = T3.CD_KAISYA ");
                sql.AppendLine("        AND T2.CD_TENPO = T3.CD_TENPO ");
                sql.AppendLine("        AND T2.CD_MOKUTEKI = T3.CD_MOKUTEKI ");
                sql.AppendLine("      WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("        AND T1.CD_KAISYA = :CD_KAISYA ");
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
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_SMBYOYAKU IN ");
                sql.AppendLine("        (");
                sql.AppendLine("            SELECT ");
                sql.AppendLine("                '0' || substr(CD_SMBYOYAKU, 2)");
                sql.AppendLine("            FROM TVWL101T");
                sql.AppendLine("            WHERE");
                sql.AppendLine("                CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("                AND CD_KAISYA = :CD_KAISYA");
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
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("          CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("          AND CD_SMBYOYAKU IN ");
                sql.AppendLine("            (");
                sql.AppendLine("                SELECT '0' || substr(CD_SMBYOYAKU, 2)");
                sql.AppendLine("                FROM");
                sql.AppendLine("                 (");
                sql.AppendLine("                    SELECT ");
                sql.AppendLine("                        CD_SMBYOYAKU");
                sql.AppendLine("                        , RANK() over(order by TM_YOTEI) RANK");
                sql.AppendLine("                    FROM TVWL101T");
                sql.AppendLine("                    WHERE");
                sql.AppendLine("                          CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("                      AND CD_KAISYA = :CD_KAISYA  ");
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
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
        public int UpdateRaitenTutiId(decimal Yoyakuid, decimal RaitenTutiId)
        {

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
                sql.AppendLine("where CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  and CD_YOYAKU = :CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
            sql.AppendLine("                CD_HANBAITEN");
            sql.AppendLine("              , CD_RTT");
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
            sql.AppendLine("                  CD_HANBAITEN");
            sql.AppendLine("                  ,:NEW_CD_RTT");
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
            sql.AppendLine("                      CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("                  AND CD_RTT = :CD_RTT");


            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);// 販売店コード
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

        /// <summary>
        /// 顧客基本取得
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>顧客基本</returns>
        public L0DbAccess.DTO.TVWL010TDTO GetKokyakuKihon(decimal kokyakuId)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_DCSTMR");
                sb.AppendLine(" ,KN_OKYAKUSE");
                sb.AppendLine(" ,KN_OKYAKUME");
                sb.AppendLine(" ,KJ_OKYAKUM");
                sb.AppendLine(" ,CD_KAOTOROKU");
                sb.AppendLine("FROM");
                sb.AppendLine(" TVWL010T");
                sb.AppendLine("WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_CSTMR = :CD_CSTMR");
                command.CommandText = sb.ToString();

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_CSTMR", kokyakuId);

                // 実行
                this.Fill(dt, command);
            }
            var dto = new L0DbAccess.DTO.TVWL010TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 顧客関連顔情報取得
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>顧客関連顔情報</returns>
        public DataTable GetKokyakuKanrenKao(decimal kokyakuId)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  KB_ZOKUGARA");
                sb.AppendLine(", CD_KAOTOROKU");
                sb.AppendLine("FROM");
                sb.AppendLine(" TVWL246T");
                sb.AppendLine("WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_CSTMR = :CD_CSTMR");
                command.CommandText = sb.ToString();

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_CSTMR", kokyakuId);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 顧客関連性の追加
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="syaryoId">車両ID</param>
        public int RegisterKokyakuKanrensei(decimal kokyakuId, decimal syaryoId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("INSERT INTO TVWL013T (");
                sql.AppendLine("    CD_HANBAITEN");
                sql.AppendLine("  , CD_VCL");
                sql.AppendLine("  , CD_CSTMR");
                sql.AppendLine("  , CD_KANRENCSTMR");
                sql.AppendLine("  , KB_ZOKUGARA");
                sql.AppendLine("  , DT_SAKUSEI");
                sql.AppendLine("  , DT_KOSIN");
                sql.AppendLine("  , CD_SKSISYA");
                sql.AppendLine("  , CD_KSNSYA");
                sql.AppendLine("  , CD_SKSIKINO");
                sql.AppendLine("  , CD_KSNKINO");
                sql.AppendLine(")");
                sql.AppendLine("VALUES (");
                sql.AppendLine("    :CD_HANBAITEN ");
                sql.AppendLine("  , :CD_VCL");
                sql.AppendLine("  , :CD_CSTMR");
                sql.AppendLine("  , :CD_CSTMR");
                sql.AppendLine("  , :KB_ZOKUGARA");
                sql.AppendLine("  , SYSDATE");
                sql.AppendLine("  , SYSDATE");
                sql.AppendLine("  , :CD_SKSISYA");
                sql.AppendLine("  , :CD_SKSISYA");
                sql.AppendLine("  , :CD_SKSIKINO");
                sql.AppendLine("  , :CD_SKSIKINO");
                sql.AppendLine(")");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", syaryoId);
                command.Add(":CD_CSTMR", kokyakuId);
                command.Add(":KB_ZOKUGARA", TVWL013TConst.KB_ZOKUGARA.Principal);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 車両基本のマージ追加
        /// </summary>
        /// <param name="newSyaryoId">車両ID</param>
        /// <param name="dragKokyakuId">ドラッグ元顧客ID</param>
        /// <param name="dropSyaryoId">ドロップ先車両ID</param>
        public int RegisterNewVcl(decimal newSyaryoId, decimal dragKokyakuId, decimal dropSyaryoId)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("MERGE");
                sql.AppendLine("INTO TVWL011T T011");
                sql.AppendLine("    USING (");
                sql.AppendLine("        SELECT");
                sql.AppendLine("            *");
                sql.AppendLine("        FROM");
                sql.AppendLine("            TVWL011T");
                sql.AppendLine("        WHERE");
                sql.AppendLine("            CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("            AND CD_VCL = :CD_DROP_VCL");
                sql.AppendLine("    ) ORIG");
                sql.AppendLine("        ON (");
                sql.AppendLine("            T011.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("            AND T011.CD_VCL = :CD_DRAG_VCL");
                sql.AppendLine("        )");
                sql.AppendLine("WHEN MATCHED THEN");
                sql.AppendLine("UPDATE");
                sql.AppendLine("SET");
                sql.AppendLine("    T011.DT_KOSIN = SYSDATE");
                sql.AppendLine("    , T011.CD_KSNSYA = :CD_KSNSYA");
                sql.AppendLine("    , T011.CD_KSNKINO = :CD_KSNKINO");
                sql.AppendLine("WHEN NOT MATCHED THEN");
                sql.AppendLine("INSERT (");
                sql.AppendLine("    CD_HANBAITEN");
                sql.AppendLine("    , CD_VCL");
                sql.AppendLine("    , CD_CSTMR");
                sql.AppendLine("    , CD_KAISYA");
                sql.AppendLine("    , CD_NORIKUSI");
                sql.AppendLine("    , KJ_RIKUSIM");
                sql.AppendLine("    , KB_NOSYASYU");
                sql.AppendLine("    , CD_NOGYOTAI");
                sql.AppendLine("    , CD_NOGYOTAID");
                sql.AppendLine("    , NO_NOSEIRI");
                sql.AppendLine("    , MJ_SYAMEI");
                sql.AppendLine("    , MJ_COLOR");
                sql.AppendLine("    , DD_SYOTORO");
                sql.AppendLine("    , CD_HANKAISY");
                sql.AppendLine("    , CD_HANTENPO");
                sql.AppendLine("    , MJ_FRAMEKAT");
                sql.AppendLine("    , NO_FRAME");
                sql.AppendLine("    , DT_SAKUSEI");
                sql.AppendLine("    , DT_KOSIN");
                sql.AppendLine("    , CD_SKSISYA");
                sql.AppendLine("    , CD_KSNSYA");
                sql.AppendLine("    , CD_SKSIKINO");
                sql.AppendLine("    , CD_KSNKINO");
                sql.AppendLine("    , KB_SYUTOKU");
                sql.AppendLine("    , KB_SYRYSKBT");
                sql.AppendLine("    , KB_TEMP");
                sql.AppendLine(")");
                sql.AppendLine("VALUES (");
                sql.AppendLine("    ORIG.CD_HANBAITEN ");
                sql.AppendLine("    , :CD_DRAG_VCL");
                sql.AppendLine("    , :CD_DRAG_KOKYAKU");
                sql.AppendLine("    , ORIG.CD_KAISYA");
                sql.AppendLine("    , ORIG.CD_NORIKUSI");
                sql.AppendLine("    , ORIG.KJ_RIKUSIM");
                sql.AppendLine("    , ORIG.KB_NOSYASYU");
                sql.AppendLine("    , ORIG.CD_NOGYOTAI");
                sql.AppendLine("    , ORIG.CD_NOGYOTAID");
                sql.AppendLine("    , ORIG.NO_NOSEIRI");
                sql.AppendLine("    , ORIG.MJ_SYAMEI");
                sql.AppendLine("    , ORIG.MJ_COLOR");
                sql.AppendLine("    , ORIG.DD_SYOTORO");
                sql.AppendLine("    , ORIG.CD_HANKAISY");
                sql.AppendLine("    , ORIG.CD_HANTENPO");
                sql.AppendLine("    , ORIG.MJ_FRAMEKAT");
                sql.AppendLine("    , ORIG.NO_FRAME");
                sql.AppendLine("    , SYSDATE");
                sql.AppendLine("    , SYSDATE");
                sql.AppendLine("    , :CD_SKSISYA");
                sql.AppendLine("    , :CD_KSNSYA");
                sql.AppendLine("    , :CD_SKSIKINO");
                sql.AppendLine("    , :CD_KSNKINO");
                sql.AppendLine("    , ORIG.KB_SYUTOKU");
                sql.AppendLine("    , ORIG.KB_SYRYSKBT");
                sql.AppendLine("    , ORIG.KB_TEMP");
                sql.AppendLine(")");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_DRAG_VCL", newSyaryoId);
                command.Add(":CD_DROP_VCL", dropSyaryoId);
                command.Add(":CD_DRAG_KOKYAKU", dragKokyakuId);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);


                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }

        /// <summary>
        /// 来店通知の車両情報マージ
        /// </summary>
        /// <param name="dropRaitenTutiId">ドロップ先来店通知ID</param>
        /// <param name="dragRaitenTutiId">ドラッグ元来店通知ID</param>
        public int MargeRaitenTutiCarInfo(decimal dropRaitenTutiId, decimal dragRaitenTutiId)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("MERGE");
                sql.AppendLine("INTO TVWL225T T225");
                sql.AppendLine("    USING (");
                sql.AppendLine("        SELECT");
                sql.AppendLine("            *");
                sql.AppendLine("        FROM");
                sql.AppendLine("            TVWL225T");
                sql.AppendLine("        WHERE");
                sql.AppendLine("            CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("            AND CD_RTT = :CD_DROP_RTT");
                sql.AppendLine("    ) ORIG");
                sql.AppendLine("        ON (");
                sql.AppendLine("            T225.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("            AND T225.CD_RTT = :CD_DRAG_RTT");
                sql.AppendLine("        )");
                sql.AppendLine("WHEN MATCHED THEN");
                sql.AppendLine("UPDATE");
                sql.AppendLine("SET");
                sql.AppendLine("    T225.KJ_RIKUSIM = ORIG.KJ_RIKUSIM");
                sql.AppendLine("    , T225.KB_NOSYASYU = ORIG.KB_NOSYASYU");
                sql.AppendLine("    , T225.CD_NOGYOTAI = ORIG.CD_NOGYOTAI");
                sql.AppendLine("    , T225.NO_NOSEIRI = ORIG.NO_NOSEIRI");
                sql.AppendLine("    , T225.CD_GCAMERA = ORIG.CD_GCAMERA");
                sql.AppendLine("    , T225.KB_SYASYU = ORIG.KB_SYASYU");
                sql.AppendLine("    , T225.KB_INOUT = ORIG.KB_INOUT");
                sql.AppendLine("    , T225.MJ_VCLPICNM = ORIG.MJ_VCLPICNM");
                sql.AppendLine("    , T225.MJ_SYASYU = ORIG.MJ_SYASYU");
                sql.AppendLine("    , T225.MJ_COLOR = ORIG.MJ_COLOR");
                sql.AppendLine("    , T225.DT_SHODO = ORIG.DT_SHODO");
                sql.AppendLine("    , T225.FG_TOHO = ORIG.FG_TOHO");
                sql.AppendLine("    , T225.DT_KOSIN = SYSDATE");
                sql.AppendLine("    , T225.CD_KSNSYA = :CD_KSNSYA");
                sql.AppendLine("    , T225.CD_KSNKINO = :CD_KSNKINO");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_DRAG_RTT", dragRaitenTutiId);
                command.Add(":CD_DROP_RTT", dropRaitenTutiId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);

                if (ret == 0)
                {
                    throw new ApplicationException("TVWL225T Merge Error");
                }
            }
            return ret;
        }

        /// <summary>
        /// 来店客リストマージ
        /// </summary>
        /// <param name="dropRaitenTutiId">ドロップ先来店通知ID</param>
        /// <param name="dragRaitenTutiId">ドラッグ元来店通知ID</param>
        /// <param name="kokyakuId">顧客ID</param>
        public int MargeRaitenKyakuList(decimal dropRaitenTutiId, decimal dragRaitenTutiId, decimal kokyakuId)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("MERGE");
                    sb.AppendLine("INTO TVWL227T T227");
                    sb.AppendLine("    USING (");
                    sb.AppendLine("     SELECT ");
                    sb.AppendLine("         CD_HANBAITEN ");
                    sb.AppendLine("       , CD_KAOTUTI ");
                    sb.AppendLine("       , CD_CSTMR ");
                    sb.AppendLine("       , KN_OKYAKUSE ");
                    sb.AppendLine("       , KN_OKYAKUME ");
                    sb.AppendLine("       , KJ_OKYAKUM ");
                    sb.AppendLine("       , KB_ZOKUGARA ");
                    sb.AppendLine("     FROM TVWL227T ");
                    sb.AppendLine("     WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sb.AppendLine("     AND   CD_RTT = :CD_DRAG_RTT ");
                    sb.AppendLine("     AND   CD_CSTMR = :CD_CSTMR ");
                    sb.AppendLine("    ) ORIG");
                    sb.AppendLine("        ON (");
                    sb.AppendLine("            T227.CD_HANBAITEN = :CD_HANBAITEN");
                    sb.AppendLine("        AND T227.CD_RTT = :CD_DROP_RTT");
                    sb.AppendLine("        AND T227.CD_CSTMR = :CD_CSTMR");
                    sb.AppendLine("        )");
                    sb.AppendLine("WHEN MATCHED THEN");
                    sb.AppendLine("UPDATE");
                    sb.AppendLine("SET");
                    sb.AppendLine("    CD_KAOTUTI = ORIG.CD_KAOTUTI");
                    sb.AppendLine("    , DT_KOSIN = SYSDATE");
                    sb.AppendLine("    , CD_KSNSYA = :CD_KSNSYA");
                    sb.AppendLine("    , CD_KSNKINO = :CD_KSNKINO");
                    sb.AppendLine("WHEN NOT MATCHED THEN");
                    sb.AppendLine("INSERT (");
                    sb.AppendLine("      CD_HANBAITEN ");
                    sb.AppendLine("      , CD_RTT ");
                    sb.AppendLine("      , CD_KAOTUTI ");
                    sb.AppendLine("      , CD_CSTMR ");
                    sb.AppendLine("      , KN_OKYAKUSE ");
                    sb.AppendLine("      , KN_OKYAKUME ");
                    sb.AppendLine("      , KJ_OKYAKUM ");
                    sb.AppendLine("      , KB_ZOKUGARA ");
                    sb.AppendLine("      , DT_SAKUSEI ");
                    sb.AppendLine("      , DT_KOSIN ");
                    sb.AppendLine("      , CD_SKSISYA ");
                    sb.AppendLine("      , CD_KSNSYA ");
                    sb.AppendLine("      , CD_SKSIKINO ");
                    sb.AppendLine("      , CD_KSNKINO ");
                    sb.AppendLine(")");
                    sb.AppendLine("VALUES (");
                    sb.AppendLine("        ORIG.CD_HANBAITEN ");
                    sb.AppendLine("      , :CD_DROP_RTT ");
                    sb.AppendLine("      , ORIG.CD_KAOTUTI ");
                    sb.AppendLine("      , ORIG.CD_CSTMR ");
                    sb.AppendLine("      , ORIG.KN_OKYAKUSE ");
                    sb.AppendLine("      , ORIG.KN_OKYAKUME ");
                    sb.AppendLine("      , ORIG.KJ_OKYAKUM ");
                    sb.AppendLine("      , ORIG.KB_ZOKUGARA ");
                    sb.AppendLine("      , SYSDATE ");
                    sb.AppendLine("      , SYSDATE ");
                    sb.AppendLine("      , :CD_SKSISYA ");
                    sb.AppendLine("      , :CD_KSNSYA ");
                    sb.AppendLine("      , :CD_SKSIKINO ");
                    sb.AppendLine("      , :CD_KSNKINO ");
                    sb.AppendLine(")");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_DROP_RTT", dropRaitenTutiId);
                    command.Add(":CD_DRAG_RTT", dragRaitenTutiId);
                    command.Add(":CD_CSTMR", kokyakuId);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL227T Merge Error", ex);
            }
        }

        /// <summary>
        /// 来店予約ステータスの更新
        /// </summary>
        /// <param name="yoyakuId">予約ID</param>
        /// <param name="aftStatusCd">変更後ステータス</param>
        public int UpdateYoyakuStatus(decimal yoyakuId, string aftStatusCd)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL101T T1");
                sql.AppendLine("   SET T1.CD_STATUS = :CD_STATUS_AFT");
                sql.AppendLine("     , T1.DT_KOSIN = SYSDATE");
                sql.AppendLine("     , T1.CD_KSNSYA = :CD_KSNSYA");
                sql.AppendLine("     , T1.CD_KSNKINO = :CD_KSNKINO");
                sql.AppendLine("WHERE T1.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND T1.CD_YOYAKU = :CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_STATUS_AFT", aftStatusCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_YOYAKU", yoyakuId);

                // 実行
                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店客リスト削除
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        public int DeleteRaitenkyakuList(decimal raitenTutiId)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE FROM TVWL227T");
                sql.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND CD_RTT = :CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_RTT", raitenTutiId);

                // 実行
                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顧客基本の顔更新
        /// </summary>
        /// <param name="kaotorokuId">顔登録ID</param>
        /// <param name="kokyakuId">顧客ID</param>
        public int UpdateKokyakuKihonKao(decimal kaotorokuId, decimal kokyakuId)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL010T");
                sql.AppendLine("   SET CD_KAOTOROKU = :CD_KAOTOROKU");
                sql.AppendLine("     , DT_KOSIN = SYSDATE");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO");
                sql.AppendLine("WHERE  CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND  CD_CSTMR = :CD_CSTMR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAOTOROKU", kaotorokuId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_CSTMR", kokyakuId);

                // 実行
                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 新着のお知らせの告知対象か判定した値を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        public bool GetIsNoticeRecipients(string cdKaisya, string cdSyain)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT ");
                sql.AppendLine("     CASE  ");
                sql.AppendLine("         WHEN EXISTS (  ");
                sql.AppendLine("             WITH WITH701T AS (  ");
                sql.AppendLine("                 SELECT ");
                sql.AppendLine("                     CD_TUTI ");
                sql.AppendLine("                     , TAISHOHANBAITEN  ");
                sql.AppendLine("                 FROM ");
                sql.AppendLine("                     (  ");
                sql.AppendLine("                         SELECT ");
                sql.AppendLine("                             T.CD_TUTI ");
                sql.AppendLine("                             , TRIM(  ");
                sql.AppendLine("                                 REGEXP_SUBSTR(T.MJ_TAISHOHANBAITEN, '[^,]+', 1, LEVEL) ");
                sql.AppendLine("                             ) AS TAISHOHANBAITEN  ");
                sql.AppendLine("                         FROM ");
                sql.AppendLine("                             TVWL701T T  ");
                sql.AppendLine("                         WHERE ");
                sql.AppendLine("                             T.DD_TUTIFROM <= SYSDATE  ");
                sql.AppendLine("                             AND T.DD_TUTITO >= SYSDATE  ");
                sql.AppendLine("                             AND T.MJ_DELFLG = '0'  ");
                sql.AppendLine("                         CONNECT BY ");
                sql.AppendLine("                             REGEXP_SUBSTR(T.MJ_TAISHOHANBAITEN, '[^,]+', 1, LEVEL) IS NOT NULL  ");
                sql.AppendLine("                             AND PRIOR T.CD_TUTI = T.CD_TUTI  ");
                sql.AppendLine("                             AND PRIOR SYS_GUID() IS NOT NULL ");
                sql.AppendLine("                     )  ");
                sql.AppendLine("                 WHERE ");
                sql.AppendLine("                     TAISHOHANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("             )  ");
                sql.AppendLine("             , MIDOKU AS (  ");
                sql.AppendLine("                 SELECT ");
                sql.AppendLine("                     T1.CD_TUTI  ");
                sql.AppendLine("                 FROM ");
                sql.AppendLine("                     TVWL704T T1  ");
                sql.AppendLine("                     INNER JOIN WITH701T T2  ");
                sql.AppendLine("                         ON T2.CD_TUTI = T1.CD_TUTI  ");
                sql.AppendLine("                         AND T2.TAISHOHANBAITEN = T1.CD_HANBAITEN  ");
                sql.AppendLine("                 WHERE ");
                sql.AppendLine("                     CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("                     AND CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("                     AND CD_SYAIN = :CD_SYAIN ");
                sql.AppendLine("             )  ");
                sql.AppendLine("             SELECT ");
                sql.AppendLine("                 T1.CD_TUTI  ");
                sql.AppendLine("             FROM ");
                sql.AppendLine("                 WITH701T T1  ");
                sql.AppendLine("             WHERE ");
                sql.AppendLine("                 NOT EXISTS (  ");
                sql.AppendLine("                     SELECT ");
                sql.AppendLine("                         1  ");
                sql.AppendLine("                     FROM ");
                sql.AppendLine("                         TVWL704T T2  ");
                sql.AppendLine("                     WHERE ");
                sql.AppendLine("                         CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("                         AND CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("                         AND CD_SYAIN = :CD_SYAIN ");
                sql.AppendLine("                         AND T2.CD_TUTI = T1.CD_TUTI ");
                sql.AppendLine("                 ) ");
                sql.AppendLine("         )  ");
                sql.AppendLine("             THEN 1  ");
                sql.AppendLine("         ELSE 0  ");
                sql.AppendLine("         END AS is_true  ");
                sql.AppendLine(" FROM ");
                sql.AppendLine("     DUAL ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYAIN", cdSyain);

                // 実行
                this.Fill(dt, command);
            }
            object val = dt.Rows[0]["is_true"];

            if (val == null || val == DBNull.Value)
            {
                return false;
            }

            return Convert.ToInt32(val) > 0;
        }

        /// <summary>
        /// システムURLマスタよりポータルサイトURLを取得
        /// </summary>
        public string GetPortalURL()
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T1.MJ_URL ");
                sql.AppendLine("FROM TVWL037M T1 ");
                sql.AppendLine("WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("  AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("  AND T1.MJ_URL IS NOT NULL ");
                sql.AppendLine("  AND T1.KB_URL = :KB_URL ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", CommonCode.KaisyaCode);
                command.Add(":CD_TENPO", CommonCode.TenpoCode);
                command.Add(":KB_URL", L0Constant.TVWL037MConst.KB_URL.PortalUrl);

                // 実行
                this.Fill(dt, command);
            }

            if (dt.Rows.Count < 1)
            {
                // リストが空の場合nullを返却
                return null;
            }

            // データの領域確保
            return dt.Rows[0]["MJ_URL"].ToString();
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
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");


                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_HTSYARYO = :CD_HTSYARYO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
        private bool ExistVisitFaceInfo(DbTransaction tx, decimal RaitenTutiId)
        {

            bool ret = false;
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT CD_RTT ");
                sql.AppendLine("   FROM TVWL227T ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
