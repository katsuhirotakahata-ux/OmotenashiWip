using OmotenashiPortalSite.Common;
using OmotenashiPortalSite.Model;
using OmotenashiPortalSite.WebUI;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Web;

namespace OmotenashiPortalSite.DataAccess
{
    /// <summary>
    /// 運営側ホームDataAccess
    /// </summary>
    public class DBA_SC9P10101 : BasePage
    {

        /// <summary>
        /// お知らせエリア取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <returns>お知らせ情報DT</returns>
        public DataTable GetOshiraseData(OracleConnection con, string cdHanbaiten, string cdKaisya, string cdSyain, string flgMidoku)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("SELECT ");
            sb.Append(" T701.CD_TUTI ");
            sb.Append(" , T701.MJ_TUTITLE ");
            sb.Append(" , T701.MJ_TUTIMESSAGE ");
            sb.Append(" , T701.DD_TUTIFROM ");
            sb.Append(" , CASE ");
            sb.Append("     WHEN (REGEXP_COUNT(T701.MJ_TAISHOHANBAITEN, ',') + 1) = ");
            sb.Append("          (SELECT COUNT(*) FROM TVWL049M) ");
            sb.Append("     THEN 'すべて' ");
            sb.Append("     ELSE TO_CHAR(REGEXP_COUNT(T701.MJ_TAISHOHANBAITEN, ',') + 1) ");
            sb.Append("   END AS HANBAITEN_COUNT ");
            // 販売店の場合
            if (UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
            {
                sb.Append(" , T704.FL_KIDOKU ");
            }
            sb.Append(" , ( ");
            sb.Append("    SELECT ");
            sb.Append("     COUNT(CD_TUTI)");
            sb.Append("    FROM ");
            sb.Append("     TVWL706T T706 ");
            sb.Append("    WHERE ");
            sb.Append("     T706.CD_TUTI = T701.CD_TUTI ");
            sb.Append(" )  AS MJ_TENPFILE ");
            sb.Append(" , M705.MJ_TUTIBUNIMG ");
            sb.Append("FROM ");
            sb.Append(" TVWL701T T701 ");

            // 販売店の場合
            if (UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
            {
                sb.Append(" INNER JOIN TVWL704T T704 ");
                sb.Append("  ON T704.CD_TUTI = T701.CD_TUTI ");
                sb.Append("  AND ',' || T701.MJ_TAISHOHANBAITEN || ',' LIKE '%,' || T704.CD_HANBAITEN || ',%' ");
            }

            sb.Append(" INNER JOIN TVWL705M M705 ");
            sb.Append("  ON M705.KB_TUTIBUN = T701.KB_TUTIBUN ");
            sb.Append("WHERE ");
            sb.Append(" T701.MJ_DELFLG = :MJ_DELFLG ");

            // 販売店の場合
            if (UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
            {
                sb.Append(" AND T704.CD_HANBAITEN = :CD_HANBAITEN ");
                sb.Append(" AND T704.CD_KAISYA = :CD_KAISYA ");
                sb.Append(" AND T704.CD_SYAIN = :CD_SYAIN ");
                sb.Append(" AND TRUNC(T701.DD_TUTIFROM) <= TRUNC(SYSDATE) ");
                sb.Append(" AND TRUNC(T701.DD_TUTITO)   >= TRUNC(SYSDATE) ");
            }

            // 未読のみ
            if (flgMidoku == CommonConstants.FLG.ON && UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
            {
                sb.Append(" AND T704.FL_KIDOKU = :FL_KIDOKU ");
            }

            sb.Append("ORDER BY ");
            sb.Append(" T701.DD_TUTIFROM DESC ");
            sb.Append(" , T701.CD_TUTI ");

            cmd.Parameters.Add("MJ_DELFLG", OracleDbType.Char).Value = CommonConstants.FLG.OFF;
            // 販売店の場合
            if (UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
            {
                cmd.Parameters.Add("CD_HANBAITEN", OracleDbType.Char).Value = cdHanbaiten;
                cmd.Parameters.Add("CD_KAISYA", OracleDbType.Char).Value = cdKaisya;
                cmd.Parameters.Add("CD_SYAIN", OracleDbType.Char).Value = cdSyain;
            }

            // 未読のみ
            if (flgMidoku == CommonConstants.FLG.ON && UserInfo.FlgHanbaiten == CommonConstants.FLG.ON)
            {
                cmd.Parameters.Add("FL_KIDOKU", OracleDbType.Char).Value = CommonConstants.FLG.OFF;
            }

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// アカウント表示情報にユーザーのデータ登録
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <returns>お知らせ情報DT</returns>
        public Boolean InsertAccountData(OracleConnection con, TVWL704T pTVWL704T)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("INSERT INTO TVWL704T ( ");
            sb.Append(" CD_HANBAITEN");
            sb.Append(" , CD_KAISYA ");
            sb.Append(" , CD_SYAIN ");
            sb.Append(" , CD_TUTI ");
            sb.Append(" , FL_KIDOKU ");
            sb.Append(" , DT_SAKUSEI ");
            sb.Append(" , DT_KOSIN ");
            sb.Append(" , CD_SKSISYA ");
            sb.Append(" , CD_KSNSYA ");
            sb.Append(" , CD_SKSIAPP ");
            sb.Append(" , CD_KSNAPP ) ");
            sb.Append("SELECT ");
            sb.Append(" :CD_HANBAITEN, ");
            sb.Append(" :CD_KAISYA, ");
            sb.Append(" :CD_SYAIN, ");
            sb.Append(" T701.CD_TUTI, ");
            sb.Append(" :FL_KIDOKU, ");
            sb.Append(" SYSDATE, ");
            sb.Append(" SYSDATE, ");
            sb.Append(" :CD_SKSISYA, ");
            sb.Append(" :CD_KSNSYA, ");
            sb.Append(" :CD_SKSIAPP, ");
            sb.Append(" :CD_KSNAPP ");
            sb.Append("FROM TVWL701T T701 ");
            sb.Append("WHERE ',' || NVL(T701.MJ_TAISHOHANBAITEN,'') || ',' ");
            sb.Append(" LIKE '%,' || :CD_HANBAITEN || ',%'");
            sb.Append(" AND TRUNC(T701.DD_TUTIFROM) <= TRUNC(SYSDATE)");
            sb.Append(" AND TRUNC( T701.DD_TUTITO) >= TRUNC(SYSDATE)");
            sb.Append(" AND T701.MJ_DELFLG = :MJ_DELFLG");
            sb.Append(" AND NOT EXISTS (");
            sb.Append(" SELECT 1 ");
            sb.Append(" FROM TVWL704T T704");
            sb.Append(" WHERE T704.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.Append("  AND T704.CD_KAISYA = :CD_KAISYA ");
            sb.Append("  AND T704.CD_SYAIN = :CD_SYAIN ");
            sb.Append("  AND T704.CD_TUTI = T701.CD_TUTI ");
            sb.Append(" ) ");

            // Set Parameter
            cmd.Parameters.Add("CD_HANBAITEN", OracleDbType.Char).Value = pTVWL704T.CD_HANBAITEN;
            cmd.Parameters.Add("CD_KAISYA", OracleDbType.Char).Value = pTVWL704T.CD_KAISYA;
            cmd.Parameters.Add("CD_SYAIN", OracleDbType.Char).Value = pTVWL704T.CD_SYAIN;
            cmd.Parameters.Add("FL_KIDOKU", OracleDbType.Char).Value = pTVWL704T.FL_KIDOKU;
            cmd.Parameters.Add("CD_SKSISYA", OracleDbType.Char).Value = pTVWL704T.CD_SKSISYA;
            cmd.Parameters.Add("CD_KSNSYA", OracleDbType.Char).Value = pTVWL704T.CD_KSNSYA;
            cmd.Parameters.Add("CD_SKSIAPP", OracleDbType.Char).Value = pTVWL704T.CD_SKSIAPP;
            cmd.Parameters.Add("CD_KSNAPP", OracleDbType.Char).Value = pTVWL704T.CD_KSNAPP;
            cmd.Parameters.Add("MJ_DELFLG", OracleDbType.Char).Value = CommonConstants.FLG.OFF;

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            Boolean result = dbaCommon.DBUpdate(con, cmd);
            cmd.Connection.Close();
            return result;
        }

        /// <summary>
        /// アカウント表示情報の既読フラグを更新
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="cdTuti">通知コード</param>
        /// <returns></returns>
        public Boolean UpDateKidokuFlg(OracleConnection con, string cdHanbaiten, string cdKaisya, string cdSyain, string cdTuti, string kidokuFlg)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("UPDATE TVWL704T ");
            sb.Append("SET");
            sb.Append(" FL_KIDOKU = :FL_KIDOKU ");
            sb.Append("WHERE ");
            sb.Append(" CD_HANBAITEN = :CD_HANBAITEN");
            sb.Append(" AND CD_KAISYA = :CD_KAISYA ");
            sb.Append(" AND CD_SYAIN = :CD_SYAIN ");
            sb.Append(" AND CD_TUTI = :CD_TUTI ");

            // Set Parameter
            cmd.Parameters.Add("FL_KIDOKU", OracleDbType.Char).Value = kidokuFlg;
            cmd.Parameters.Add("CD_HANBAITEN", OracleDbType.Char).Value = cdHanbaiten;
            cmd.Parameters.Add("CD_KAISYA", OracleDbType.Char).Value = cdKaisya;
            cmd.Parameters.Add("CD_SYAIN", OracleDbType.Char).Value = cdSyain;
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = cdTuti;


            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            Boolean result = dbaCommon.DBUpdate(con, cmd);
            return result;
        }
    }
}