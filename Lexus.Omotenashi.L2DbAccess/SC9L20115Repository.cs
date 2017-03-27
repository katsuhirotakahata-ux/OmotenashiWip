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
                sql.AppendLine("           FROM TVWL240V T1 ");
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
                sql.AppendLine("      , CASE WHEN T1.MJ_DAISYAME IS NULL THEN '0' ");
                sql.AppendLine("             ELSE '1' ");
                sql.AppendLine("        END AS DAISYAME_FLG ");
                sql.AppendLine("      , T1.CD_UMOKUTEKI AS CD_UMOKUTEKI ");
                sql.AppendLine("      , T1.MJ_UMOKUTEKI AS MJ_UMOKUTEKI ");
                sql.AppendLine("      , T1.KB_UMATIGAISYUTU AS KB_UMATIAZUKARI ");
                sql.AppendLine("      , T1.DD_UMODORI ");
                sql.AppendLine("      , T1.TM_UMODORI ");
                sql.AppendLine("      , T1.FG_SRAITEN ");
                sql.AppendLine("      , T1.DT_ZRAITEN ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.NO_KYAKU ");
                sql.AppendLine("      , T1.KJ_KYAYOBI1 ");
                sql.AppendLine("      , T1.KJ_KYAYOBI2 ");
                sql.AppendLine("      , CASE WHEN T1.CD_UMOKUTEKI IS NULL THEN '0' ");
                sql.AppendLine("             WHEN T1.CD_UMOKUTEKI = :CD_UMOKUTEKI  THEN '1' ");
                sql.AppendLine("             ELSE '2' ");
                sql.AppendLine("        END AS KB_CTL ");
                sql.AppendLine("      , CASE WHEN T1.CD_UKEST = '30' THEN T1.DT_UKETSIKE ");
                sql.AppendLine("             WHEN T1.CD_UKEST = '60' THEN T1.DT_TAITEN ");
                sql.AppendLine("             ELSE T1.DT_KENTI ");
                sql.AppendLine("        END AS DT_SORT ");
                sql.AppendLine("   FROM RAITEN T1 ");
                sql.AppendLine("   LEFT JOIN TVWL201M T2 ");
                sql.AppendLine("     ON T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("    AND T1.CD_GCAMERA = T2.CD_GCAMERA ");
                sql.AppendLine("   LEFT JOIN TVWL224V T3 ");
                sql.AppendLine("     ON T3.CD_KAISYA = T1.CD_KAISYA ");
                sql.AppendLine("    AND T3.CD_TENPO = T1.CD_TENPO ");
                sql.AppendLine("    AND T3.CD_SYAIN = T1.CD_UKESYA ");
                sql.AppendLine("   LEFT JOIN TVWL105M T5 ");
                sql.AppendLine("     ON T1.CD_KAISYA = T5.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T5.CD_TENPO ");
                sql.AppendLine("    AND T1.CD_NYUSYUKKO = T5.CD_NYUSYUKKO ");
                sql.AppendLine("  ORDER BY DT_SORT ");
                sql.AppendLine("         , T1.CD_RTT "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":CD_UMOKUTEKI", L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit);
                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));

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
        /// <param name="areaType">エリアタイプ</param>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetRaitenInfoList(string kaisyaCd, string tenpoCd, string areaType, string searchType, string searchValue, string[] cameraCdList = null)
        {
            DataTable dt = new DataTable();
            
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" WITH ");
                sql.AppendLine("     RAITEN AS ( ");
                sql.AppendLine("         SELECT T1.CD_RTT ");
                sql.AppendLine("              , T1.CD_KAISYA ");
                sql.AppendLine("              , T1.CD_TENPO ");
                sql.AppendLine("              , T1.DT_KENTI ");
                sql.AppendLine("              , T1.DT_UKETSIKE ");
                sql.AppendLine("              , T1.KJ_RIKUSIM ");
                sql.AppendLine("              , T1.KB_NOSYASYU ");
                sql.AppendLine("              , T1.CD_NOGYOTAI ");
                sql.AppendLine("              , T1.NO_NOSEIRI ");
                sql.AppendLine("              , T1.CD_GCAMERA ");
                sql.AppendLine("              , T1.MJ_VCLPICNM ");
                sql.AppendLine("              , T1.CD_CSTMR ");
                sql.AppendLine("              , T1.KB_ONAJI ");
                sql.AppendLine("              , T1.KN_OKYAKUSE ");
                sql.AppendLine("              , T1.KN_OKYAKUME ");
                sql.AppendLine("              , T1.KJ_OKYAKUM ");
                sql.AppendLine("              , T1.KN_SIYOSEI ");
                sql.AppendLine("              , T1.KN_SIYOMEI ");
                sql.AppendLine("              , T1.KJ_SIYOM ");
                sql.AppendLine("              , T1.KJ_TANSCMEI ");
                sql.AppendLine("              , T1.KJ_TANSCPMEI ");
                sql.AppendLine("              , T1.CD_VCL ");
                sql.AppendLine("              , T1.MJ_SYASYU ");
                sql.AppendLine("              , T1.MJ_COLOR ");
                sql.AppendLine("              , T1.MJ_KONYUTENPO ");
                sql.AppendLine("              , T1.FG_NEW ");
                sql.AppendLine("              , T1.FG_YOTEI ");
                sql.AppendLine("              , T1.FG_TOHO ");
                sql.AppendLine("              , T1.CD_YOYAKU ");
                sql.AppendLine("              , T1.MJ_RTMOKUTEKI ");
                sql.AppendLine("              , T1.CD_TODOID ");
                sql.AppendLine("              , T1.FG_RYUUI ");
                sql.AppendLine("              , T1.FG_TOKUBETU ");
                sql.AppendLine("              , T1.FG_TANJYOBI ");
                sql.AppendLine("              , T1.FG_EKEA ");
                sql.AppendLine("              , T1.CD_UKEST ");
                sql.AppendLine("              , T1.MJ_WELST ");
                sql.AppendLine("              , T1.CD_UKESYA ");
                sql.AppendLine("              , T1.CD_UMOKUTEKI ");
                sql.AppendLine("              , T1.MJ_UMOKUTEKI ");
                sql.AppendLine("              , T1.KB_UMATIGAISYUTU ");
                sql.AppendLine("              , T1.DD_UMODORI ");
                sql.AppendLine("              , T1.TM_UMODORI ");
                sql.AppendLine("              , T1.FG_SRAITEN ");
                sql.AppendLine("              , T1.DT_ZRAITEN ");
                sql.AppendLine("              , T1.NO_WASH ");
                sql.AppendLine("              , T1.FG_RUIJIYOYAKU ");
                sql.AppendLine("           FROM TVWL225T T1 ");
                sql.AppendLine("          WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("            AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("            AND T1.KB_RTT = '0' ");
                sql.AppendLine("            AND T1.DT_KENTI BETWEEN TO_TIMESTAMP(TO_CHAR(SYSDATE,'yyyymmdd') || '000000000', 'YYYYMMDDHH24MISSFF') AND TO_TIMESTAMP(TO_CHAR(SYSDATE,'yyyymmdd') || '235959999', 'YYYYMMDDHH24MISSFF')");

                // 受付ステータス
                switch (areaType)
                {
                    case "1":
                        // 来店
                        sql.AppendLine("            AND T1.CD_UKEST IN('" + L2Constant.TVWL225TConst.CD_UKEST.Untreated + "', '" + L2Constant.TVWL225TConst.CD_UKEST.Welcome + "', '" + L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete + "') ");
                        break;

                    case "2":
                        // 店内
                        sql.AppendLine("            AND T1.CD_UKEST IN('" + L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete + "') ");
                        break;

                    case "3":
                        // 退店
                        sql.AppendLine("            AND T1.CD_UKEST IN('" + L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete + "') ");
                        break;

                    case "4":
                        // 削除/非通知
                        sql.AppendLine("            AND T1.CD_UKEST IN('" + L2Constant.TVWL225TConst.CD_UKEST.Delete + "', '" + L2Constant.TVWL225TConst.CD_UKEST.NonNotification + "') ");
                        break;

                    default:
                        break;
                }

                // 取得除外カメラコード
                sql.AppendLine(CreateConditionsGateCamera(cameraCdList, "T1"));

                // 検索条件
                sql.AppendLine(CreateConditionsSearchParam(searchType, searchValue, "T1", command));

                sql.AppendLine("     ), ");
                sql.AppendLine("     TAITENINFO AS ( ");
                sql.AppendLine("         SELECT T1.CD_RTT ");
                sql.AppendLine("              , T2.DD_TAITEN ");
                sql.AppendLine("              , MIN(CASE WHEN T2.DD_TAITEN IS NULL THEN 0 ELSE 1 END) AS FG_ALLTAITEN  ");
                sql.AppendLine("           FROM RAITEN T1 ");
                sql.AppendLine("          LEFT JOIN TVWL310T T2 ");
                sql.AppendLine("            ON T2.CD_KAISYA = T1.CD_KAISYA ");
                sql.AppendLine("           AND T2.CD_TENPO = T1.CD_TENPO ");
                sql.AppendLine("           AND T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("           AND T2.KB_RCHIP = '1' ");
                sql.AppendLine("         GROUP BY T1.CD_RTT ");
                sql.AppendLine("                , T2.DD_TAITEN ");
                sql.AppendLine("     ) ");
                sql.AppendLine(" SELECT T1.CD_RTT ");
                sql.AppendLine("      , T1.CD_CSTMR ");
                sql.AppendLine("      , T1.CD_VCL ");
                sql.AppendLine("      , T1.CD_YOYAKU ");
                sql.AppendLine("      , T6.CD_HTSYARYO ");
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
                sql.AppendLine("      , T4.CD_MOKUTEKI  ");
                sql.AppendLine("      , T4.MJ_MOKUP AS KJ_MOKUTEKI ");
                sql.AppendLine("      , T1.MJ_RTMOKUTEKI ");
                sql.AppendLine("      , T5.MJ_NYUSYUKKO AS MJ_KATUDO ");
                sql.AppendLine("      , T4.MJ_DAISYAME ");
                sql.AppendLine("      , T1.MJ_KONYUTENPO ");
                sql.AppendLine("      , T1.KJ_TANSCMEI ");
                sql.AppendLine("      , T1.KJ_TANSCPMEI ");
                sql.AppendLine("      , T4.KJ_MEKA ");
                sql.AppendLine("      , T4.DD_HKYOTEI ");
                sql.AppendLine("      , T4.TM_HKYOTEI ");
                sql.AppendLine("      , T1.DT_UKETSIKE ");
                sql.AppendLine("      , T1.CD_UKESYA ");
                sql.AppendLine("      , T3.KJ_SYAINMEI AS KJ_UKESYA ");
                sql.AppendLine("      , T1.FG_RYUUI AS RYUUI_FLG ");
                sql.AppendLine("      , T1.FG_TOKUBETU AS VIP_FLG ");
                sql.AppendLine("      , T1.FG_EKEA AS ECARE_FLG ");
                sql.AppendLine("      , CASE WHEN T1.CD_TODOID IS NULL THEN '0' ");
                sql.AppendLine("             WHEN T1.CD_TODOID = 0     THEN '0' ");
                sql.AppendLine("             ELSE '1' ");
                sql.AppendLine("        END AS TODO_FLG ");
                sql.AppendLine("      , T1.FG_TANJYOBI AS BDAY_FLG ");
                sql.AppendLine("      , T1.CD_UMOKUTEKI AS CD_UMOKUTEKI ");
                sql.AppendLine("      , T1.MJ_UMOKUTEKI AS MJ_UMOKUTEKI ");
                sql.AppendLine("      , T1.KB_UMATIGAISYUTU AS KB_UMATIGAISYUTU ");
                sql.AppendLine("      , T1.DD_UMODORI ");
                sql.AppendLine("      , T1.TM_UMODORI ");
                sql.AppendLine("      , T1.FG_SRAITEN ");
                sql.AppendLine("      , T1.DT_ZRAITEN ");
                sql.AppendLine("      , T7.MJ_HTNM ");
                sql.AppendLine("      , T6.MJ_HTMEMO ");
                sql.AppendLine("      , T6.DT_HTTR ");
                sql.AppendLine("      , T6.KJ_HTTRMEI ");
                sql.AppendLine("      , T1.FG_RUIJIYOYAKU ");
                sql.AppendLine("      , CASE WHEN T1.CD_UKEST = '40' THEN T1.DT_UKETSIKE ");
                sql.AppendLine("             WHEN T1.CD_UKEST = '50' THEN T6.DT_HTTR ");
                sql.AppendLine("             WHEN T1.CD_UKEST = '30' AND T8.FG_ALLTAITEN = '0' THEN T1.DT_UKETSIKE ");
                sql.AppendLine("             WHEN T1.CD_UKEST = '30' AND T8.FG_ALLTAITEN = '1' THEN T8.DD_TAITEN ");
                sql.AppendLine("             ELSE T1.DT_KENTI ");
                sql.AppendLine("        END AS DT_SORT ");
                sql.AppendLine("      , T1.NO_WASH ");
                sql.AppendLine("   FROM RAITEN T1 ");
                sql.AppendLine("   LEFT JOIN TVWL201M T2 ");
                sql.AppendLine("     ON T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("    AND T1.CD_GCAMERA = T2.CD_GCAMERA ");
                sql.AppendLine("   LEFT JOIN TVWL224V T3 ");
                sql.AppendLine("     ON T3.CD_KAISYA = T1.CD_KAISYA ");
                sql.AppendLine("    AND T3.CD_SYAIN = T1.CD_UKESYA ");
                sql.AppendLine("   LEFT JOIN TVWL101T T4 ");
                sql.AppendLine("     ON T1.CD_YOYAKU = T4.CD_YOYAKU  ");
                sql.AppendLine("   LEFT JOIN TVWL105M T5 ");
                sql.AppendLine("     ON T1.CD_KAISYA = T5.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T5.CD_TENPO ");
                sql.AppendLine("    AND T4.CD_NYUSYUKKO = T5.CD_NYUSYUKKO ");
                sql.AppendLine("   LEFT JOIN TVWL228T T6 ");
                sql.AppendLine("     ON T6.CD_KAISYA = T1.CD_KAISYA ");
                sql.AppendLine("    AND T6.CD_TENPO = T1.CD_TENPO ");
                sql.AppendLine("    AND NVL(T6.KJ_RIKUSIM, 'N') = NVL(T1.KJ_RIKUSIM, 'N') ");
                sql.AppendLine("    AND NVL(T6.KB_NOSYASYU, 'N') = NVL(T1.KB_NOSYASYU, 'N') ");
                sql.AppendLine("    AND NVL(T6.CD_NOGYOTAI, 'N') = NVL(T1.CD_NOGYOTAI, 'N') ");
                sql.AppendLine("    AND T6.NO_NOSEIRI = T1.NO_NOSEIRI ");
                sql.AppendLine("   LEFT JOIN TVWL202M T7 ");
                sql.AppendLine("     ON T6.CD_KAISYA = T7.CD_KAISYA ");
                sql.AppendLine("    AND T6.CD_TENPO = T7.CD_TENPO ");
                sql.AppendLine("    AND T6.CD_HTSYUBETU = T7.CD_HTSYUBETU ");
                sql.AppendLine("  INNER JOIN TAITENINFO T8 ");
                sql.AppendLine("     ON T1.CD_RTT = T8.CD_RTT ");

                // エリア毎の個別
                switch (areaType)
                {
                    case "2":
                        // 店内
                        sql.AppendLine("            WHERE T8.FG_ALLTAITEN = '0' ");
                        break;

                    case "3":
                        // 退店
                        sql.AppendLine("            WHERE T8.FG_ALLTAITEN = '1' ");
                        break;

                    default:
                        break;
                }

                sql.AppendLine("  ORDER BY DT_SORT DESC ");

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
        /// 未紐づけ顔情報リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="stData">開始日時</param>
        /// <param name="edDate">終了日時</param>
        /// <param name="cameraList">取得除外顔カメラコード</param>
        /// <returns>未紐づけ顔情報リスト</returns>
        public DataTable GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd, DateTime stData, DateTime edDate, string[] cameraList)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T5.* ");
                sql.AppendLine("   FROM ( ");
                sql.AppendLine(" SELECT T1.CD_KAOTUTI ");
                sql.AppendLine("      , T1.CD_KAOTOROKU ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.KB_ZYOUTAI ");
                sql.AppendLine("      , T1.DT_KAOTUTI ");
                sql.AppendLine("      , T1.CD_KCAMERA ");
                sql.AppendLine("      , T2.MJ_KCAMERANM ");
                sql.AppendLine("      , T1.CD_GROUP ");
                sql.AppendLine("      , 0 AS CD_CSTMR ");
                sql.AppendLine("      , NULL AS KN_SISEI ");
                sql.AppendLine("      , NULL AS KN_SIMEI ");
                sql.AppendLine("      , NULL AS KN_SSISEI ");
                sql.AppendLine("      , NULL AS KN_SSIMEI ");
                sql.AppendLine("      , NULL AS KB_ZOKUGARA ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("   LEFT JOIN TVWL230M T2 ");
                sql.AppendLine("   ON T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("   AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("   AND TRIM(T1.CD_KCAMERA) = TRIM(T2.CD_KCAMERA) ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.KB_ZYOUTAI = :KB_ZYOUTAI_1 ");
                sql.AppendLine("    AND T1.DT_KAOTUTI BETWEEN :DT_KAOTUTI_ST AND :DT_KAOTUTI_ED ");
                sql.AppendLine("    AND T1.KB_SAKUJYO = :KB_SAKUJYO ");
                sql.AppendLine(" UNION ALL ");
                sql.AppendLine(" SELECT T1.CD_KAOTUTI ");
                sql.AppendLine("      , T1.CD_KAOTOROKU ");
                sql.AppendLine("      , T1.MJ_SKAOIMG ");
                sql.AppendLine("      , T1.KB_ZYOUTAI ");
                sql.AppendLine("      , T1.DT_KAOTUTI ");
                sql.AppendLine("      , T1.CD_KCAMERA ");
                sql.AppendLine("      , T5.MJ_KCAMERANM ");
                sql.AppendLine("      , T1.CD_GROUP ");
                sql.AppendLine("      , T2.CD_CSTMR AS CD_CSTMR ");
                sql.AppendLine("      , T2.KN_OKYAKUSE AS KN_SISEI ");
                sql.AppendLine("      , T2.KN_OKYAKUME AS KN_SIMEI ");
                sql.AppendLine("      , T4.KN_OKYAKUSE AS KN_SSISEI ");
                sql.AppendLine("      , T4.KN_OKYAKUME AS KN_SSIMEI ");
                sql.AppendLine("      , T3.KB_ZOKUGARA AS KB_ZOKUGARA ");
                sql.AppendLine("   FROM TVWL226T T1 ");
                sql.AppendLine("   LEFT JOIN TVWL010T T2 ");
                sql.AppendLine("     ON T1.CD_KAOTOROKU = T2.CD_KAOTOROKU ");
                sql.AppendLine("   LEFT JOIN ( ");
                sql.AppendLine("         SELECT CD_VCL ");
                sql.AppendLine("              , CD_CSTMR ");
                sql.AppendLine("              , CD_KANRENCSTMR ");
                sql.AppendLine("              , KB_ZOKUGARA ");
                sql.AppendLine("              , DT_KOSIN ");
                sql.AppendLine("              , RANK() OVER(PARTITION BY CD_KANRENCSTMR ORDER BY DT_KOSIN) AS YUNSEN ");
                sql.AppendLine("           FROM TVWL013T) T3 ");
                sql.AppendLine("     ON T3.CD_KANRENCSTMR = T2.CD_CSTMR ");
                sql.AppendLine("    AND T3.YUNSEN= 1 "); 
                sql.AppendLine("   LEFT JOIN TVWL010T T4 ");
                sql.AppendLine("     ON T3.CD_CSTMR = T4.CD_CSTMR ");
                sql.AppendLine("   LEFT JOIN TVWL230M T5 ");
                sql.AppendLine("   ON T1.CD_KAISYA = T5.CD_KAISYA ");
                sql.AppendLine("   AND T1.CD_TENPO = T5.CD_TENPO ");
                sql.AppendLine("   AND TRIM(T1.CD_KCAMERA) = TRIM(T5.CD_KCAMERA) ");
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.KB_ZYOUTAI = :KB_ZYOUTAI_4 ");
                sql.AppendLine("    AND T1.DT_KAOTUTI BETWEEN :DT_KAOTUTI_ST AND :DT_KAOTUTI_ED ");
                sql.AppendLine("    AND T1.KB_SAKUJYO = :KB_SAKUJYO ");
                sql.AppendLine(" ) T5 ");
                sql.AppendLine("  WHERE NOT EXISTS (  ");
                sql.AppendLine("        SELECT *  ");
                sql.AppendLine("          FROM TVWL225T T1 ");
                sql.AppendLine("         INNER JOIN TVWL227T T2 ");
                sql.AppendLine("            ON T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("         INNER JOIN TVWL226T T3 ");
                sql.AppendLine("           ON T3.CD_KAOTUTI = T2.CD_KAOTUTI ");
                sql.AppendLine("        WHERE T1.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("          AND T1.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20, :CD_UKEST_30) ");
                sql.AppendLine("          AND T5.CD_GROUP = T3.CD_GROUP ");
                sql.AppendLine("  ) ");
                sql.AppendLine(CreateConditionsFaceCamera(cameraList, "T5"));
                sql.AppendLine("  ORDER BY T5.DT_KAOTUTI DESC ");
                sql.AppendLine("         , T5.CD_KAOTUTI "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":KB_ZYOUTAI_1", L2Constant.TVWL226TConst.KB_ZYOUTAI.New);
                command.Add(":KB_ZYOUTAI_4", L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered);
                command.Add(":DT_KAOTUTI_ST", stData);
                command.Add(":DT_KAOTUTI_ED", edDate);
                command.Add(":KB_SAKUJYO", L2Constant.TVWL226TConst.KB_SAKUJYO.UnDelete);

                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 紐づけ済顔情報リストを取得
        /// </summary>
        /// <param name="rttCdList">来店通知IDリスト</param>
        /// <returns>紐づけ済顔情報リスト</returns>
        public DataTable GetPeggingFaceInfoList(decimal[] rttCdList = null) {

            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" SELECT T1.CD_RTT ");
                sql.AppendLine("      , T2.MJ_SKAOIMG ");
                sql.AppendLine("   FROM TVWL227T T1 ");
                sql.AppendLine("  INNER JOIN TVWL226T T2 ");
                sql.AppendLine("     ON T1.CD_KAOTUTI = T2.CD_KAOTUTI ");

                // 取得対象カメラコード
                if (rttCdList != null && rttCdList.Count() != 0)
                {
                    sql.Append("   WHERE T1.CD_RTT IN(");
                    for (int i = 0; i < rttCdList.Length; i++)
                    {
                        if (i == 0)
                        {
                            sql.Append(rttCdList[i]);
                        }
                        else
                        {
                            sql.Append(", " + rttCdList[i]);
                        }
                    }
                    sql.AppendLine(")");
                }

                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.CD_RTT ");
                sql.AppendLine("      , T1.KB_ZOKUGARA ");
                sql.AppendLine("      , T1.DT_SAKUSEI ");

                command.CommandText = sql.ToString();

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

                sql.AppendLine(" SELECT COUNT(*) AS NO_CNTVIS "); 
                sql.AppendLine("      , SUM(CASE WHEN T2.KB_MOKUTEKI = '1' THEN 1 ELSE 0 END) AS NO_CNTSVC "); 
                sql.AppendLine("      , SUM(CASE WHEN T2.KB_MOKUTEKI = '2' THEN 1 ELSE 0 END) AS NO_CNTCW "); 
                sql.AppendLine("      , SUM(CASE WHEN T2.KB_MOKUTEKI = '3' THEN 1 ELSE 0 END) AS NO_CNTNEW "); 
                sql.AppendLine("      , SUM(CASE WHEN T2.KB_MOKUTEKI = '4' THEN 1 ELSE 0 END) AS NO_CNTOTH "); 
                sql.AppendLine("   FROM TVWL225T T1 "); 
                sql.AppendLine("  INNER JOIN TVWL221M T2 ");
                sql.AppendLine("     ON T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("    AND T1.CD_UMOKUTEKI = T2.CD_MOKUTEKI "); 
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA "); 
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.KB_RTT = :KB_RTT ");
                sql.AppendLine("    AND T1.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("    AND T1.CD_UKEST IN('" + L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete + "', '" + L2Constant.TVWL225TConst.CD_UKEST.Leaving + "') ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":KB_RTT", L2Constant.TVWL225TConst.KB_RTT.NotificationTarget);
                command.Add(":DT_KENTI_ST", DateTime.Today);
                command.Add(":DT_KENTI_ED", DateTime.Today.AddDays(1).AddSeconds(-1));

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
        /// 来店通知チップの検索処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ(1:ナンバー、2:顧客氏名)</param>
        /// <param name="searchValue">検索値</param>
        /// <param name="cameraCdList">取得除外ゲートカメラコード</param>
        /// <returns>来店通知情報</returns>
        public DataTable SearchRaitenChip(string kaisyaCd, string tenpoCd, string searchType, string searchValue, string[] cameraCdList = null)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" WITH ");
                sql.AppendLine("     RAITEN AS ( ");
                sql.AppendLine("         SELECT * ");
                sql.AppendLine("           FROM TVWL225T T1 ");
                sql.AppendLine("          WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("            AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("            AND T1.KB_RTT = :KB_RTT ");
                sql.AppendLine("            AND TO_CHAR(T1.DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                sql.AppendLine("            AND T1.CD_UKEST IN(:CD_UKEST_00, :CD_UKEST_10, :CD_UKEST_20, :CD_UKEST_30, :CD_UKEST_40, :CD_UKEST_50) ");

                // 取得除外カメラコード
                sql.AppendLine(CreateConditionsGateCamera(cameraCdList, "T1"));

                // 検索条件
                sql.AppendLine(CreateConditionsSearchParam(searchType, searchValue, "T1", command));

                sql.AppendLine("     ), ");
                sql.AppendLine("     TAITENINFO AS ( ");
                sql.AppendLine("         SELECT T1.CD_RTT ");
                sql.AppendLine("              , MIN(CASE WHEN T2.DD_TAITEN IS NULL THEN 0 ELSE 1 END) AS FG_ALLTAITEN  ");
                sql.AppendLine("           FROM RAITEN T1 ");
                sql.AppendLine("          LEFT JOIN TVWL310T T2 ");
                sql.AppendLine("            ON T2.CD_KAISYA = T1.CD_KAISYA ");
                sql.AppendLine("           AND T2.CD_TENPO = T1.CD_TENPO ");
                sql.AppendLine("           AND T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("           AND T2.KB_RCHIP = '1' ");
                sql.AppendLine("         GROUP BY T1.CD_RTT    ");
                sql.AppendLine("     ) ");
                sql.AppendLine(" SELECT DISTINCT ");
                sql.AppendLine("        CASE WHEN T1.CD_UKEST = :CD_UKEST_00 THEN '1' ");
                sql.AppendLine("             WHEN T1.CD_UKEST = :CD_UKEST_10 THEN '1' ");
                sql.AppendLine("             WHEN T1.CD_UKEST = :CD_UKEST_20 THEN '1' ");
                sql.AppendLine("             WHEN T1.CD_UKEST = :CD_UKEST_30 AND T8.FG_ALLTAITEN = '0' THEN '2'  ");
                sql.AppendLine("             WHEN T1.CD_UKEST = :CD_UKEST_30 AND T8.FG_ALLTAITEN = '1' THEN '3'  ");
                sql.AppendLine("             WHEN T1.CD_UKEST = :CD_UKEST_40 THEN '4'  ");
                sql.AppendLine("             WHEN T1.CD_UKEST = :CD_UKEST_50 THEN '4' ");
                sql.AppendLine("        END AS AREA_TYPE ");
                sql.AppendLine("   FROM RAITEN T1 ");
                sql.AppendLine("  INNER JOIN TAITENINFO T8 ");
                sql.AppendLine("     ON T1.CD_RTT = T8.CD_RTT "); 

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":KB_RTT", L2Constant.TVWL225TConst.KB_RTT.NotificationTarget);
                command.Add(":CD_UKEST_00", L2Constant.TVWL225TConst.CD_UKEST.Untreated);
                command.Add(":CD_UKEST_10", L2Constant.TVWL225TConst.CD_UKEST.Welcome);
                command.Add(":CD_UKEST_20", L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete);
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                command.Add(":CD_UKEST_40", L2Constant.TVWL225TConst.CD_UKEST.Delete);
                command.Add(":CD_UKEST_50", L2Constant.TVWL225TConst.CD_UKEST.NonNotification);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 来店通知チップ非通知取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="HtSyaryoId">非通知車両ID</param>
        /// <param name="UketukeStatus">受付ｽﾃｰﾀｽ</param>
        /// <returns>更新結果</returns>
        public int HitutiCancelVisitChip(decimal RaitenTutiId, decimal HtSyaryoId, string UketukeStatus)
        {
            int ret;

            // 受付ステータス更新
            ret = UpdateUketukeStatus(RaitenTutiId, UketukeStatus);

            // 非通知車両を削除
            ret = DeleteHitutiSyaryo(HtSyaryoId);

            return ret;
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
                con.Append("   AND " + tablePreFix + ".CD_GCAMERA NOT IN (");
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

        #endregion
    }
}
