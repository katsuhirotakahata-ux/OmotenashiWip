using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using OmotenashiPortalSite.Common;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Text;

namespace OmotenashiPortalSite.DataAccess
{
    public class DBA_SC9P10401
    {
        /// <summary>
        /// お知らせエリア取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="TsutiCd">通知コード</param>
        /// <returns>お知らせ情報DT</returns>
        public DataTable GetOshiraseData(OracleConnection con, String TsutiCd)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("select CD_TUTI,");
            sb.Append(" KB_TUTIBUN, ");
            sb.Append(" MJ_TAISHOHANBAITEN, ");
            sb.Append(" MJ_TUTITLE, ");
            sb.Append(" MJ_TUTIMESSAGE, ");
            sb.Append(" TO_CHAR(DD_TUTIFROM,'YYYY/MM/DD HH24:MI:SS') AS DD_TUTIFROM, ");
            sb.Append(" TO_CHAR(DD_TUTITO,'YYYY/MM/DD HH24:MI:SS') AS DD_TUTITO, ");
            sb.Append(" MJ_DELFLG ");
            sb.Append("from TVWL701T ");
            sb.Append("where CD_TUTI =:CD_TUTI  ");

            // Set Parameter
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = TsutiCd;

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// お知らせエリア取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="TsutiCd">通知コード</param>
        /// <returns>お知らせ情報DT</returns>
        public DataTable GetAttachedFile(OracleConnection con, String TsutiCd)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append(" SELECT MJ_TENPFILE,CD_LOG ");
            sb.Append(" FROM TVWL706T ");
            sb.Append(" WHERE CD_TUTI = :CD_TUTI ");
            sb.Append(" ORDER BY CD_LOG ASC ");

            // Set Parameter
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = TsutiCd;

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// お知らせエリア取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="TsutiCd">通知コード</param>
        /// <returns>お知らせ情報DT</returns>
        public DataTable GetRiyoMaster(OracleConnection con, String TsutiCd)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append(" SELECT CD_HANBAITEN, ");
            sb.Append(" MJ_HANBAITEN ");
            sb.Append(" FROM TVWL049M  ");
            sb.Append(" ORDER BY CD_HANBAITEN ASC ");

            // Set Parameter
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = TsutiCd;

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// 通知コードの最大値を取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <returns>お知らせ情報DT</returns>
        public DataTable GetMaxTutiCd(OracleConnection con)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("select MAX(CD_TUTI) CD_TUTI ");
            sb.Append("from TVWL701T ");


            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// 通知情報登録
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="pTVWL701T">登録情報</param>
        /// <returns>登録結果</returns>
        public Boolean InsertTVWL701T(OracleConnection con, TVWL701T pTVWL701T)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("INSERT INTO TVWL701T (");
            sb.Append(" CD_TUTI, ");
            sb.Append(" KB_TUTIBUN, ");
            sb.Append(" MJ_TUTITLE, ");
            sb.Append(" MJ_TAISHOHANBAITEN, ");
            sb.Append(" MJ_TUTIMESSAGE, ");
            sb.Append(" DD_TUTIFROM, ");
            sb.Append(" DD_TUTITO, ");
            sb.Append(" MJ_DELFLG, ");
            sb.Append(" DT_SAKUSEI, ");
            sb.Append(" DT_KOSIN, ");
            sb.Append(" CD_SKSISYA, ");
            sb.Append(" CD_KSNSYA, ");
            sb.Append(" CD_SKSIAPP, ");
            sb.Append(" CD_KSNAPP ) ");
            sb.Append("VALUES ( ");
            sb.Append(" :CD_TUTI, ");
            sb.Append(" :KB_TUTIBUN, ");
            sb.Append(" :MJ_TUTITLE, ");
            sb.Append(" :MJ_TAISHOHANBAITEN, ");
            sb.Append(" :MJ_TUTIMESSAGE, ");
            sb.Append(" :DD_TUTIFROM, ");
            sb.Append(" :DD_TUTITO, ");
            sb.Append(" :MJ_DELFLG, ");
            sb.Append(" SYSDATE, ");
            sb.Append(" SYSDATE, ");
            sb.Append(" :CD_SKSISYA, ");
            sb.Append(" :CD_KSNSYA, ");
            sb.Append(" :CD_SKSIAPP, ");
            sb.Append(" :CD_KSNAPP ) ");

            // Set Parameter
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = pTVWL701T.CD_TUTI;
            cmd.Parameters.Add("KB_TUTIBUN", OracleDbType.Char).Value = pTVWL701T.KB_TUTIBUN;
            cmd.Parameters.Add("MJ_TUTITLE", OracleDbType.Char).Value = pTVWL701T.MJ_TUTITLE;
            cmd.Parameters.Add("MJ_TAISHOHANBAITEN", OracleDbType.Char).Value = pTVWL701T.MJ_TAISHOHANBAITEN;
            cmd.Parameters.Add("MJ_TUTIMESSAGE", OracleDbType.Char).Value = pTVWL701T.MJ_TUTIMESSAGE;
            cmd.Parameters.Add("DD_TUTIFROM", OracleDbType.TimeStamp).Value = DateTime.Parse(pTVWL701T.DD_TUTIFROM);
            cmd.Parameters.Add("DD_TUTITO", OracleDbType.TimeStamp).Value = DateTime.Parse(pTVWL701T.DD_TUTITO);
            cmd.Parameters.Add("MJ_DELFLG", OracleDbType.Char).Value = pTVWL701T.MJ_DELFLG;
            cmd.Parameters.Add("CD_SKSISYA", OracleDbType.Char).Value = pTVWL701T.CD_SKSISYA;
            cmd.Parameters.Add("CD_KSNSYA", OracleDbType.Char).Value = pTVWL701T.CD_KSNSYA;
            cmd.Parameters.Add("CD_SKSIAPP", OracleDbType.Char).Value = pTVWL701T.CD_SKSIAPP;
            cmd.Parameters.Add("CD_KSNAPP", OracleDbType.Char).Value = pTVWL701T.CD_KSNAPP;

            cmd.CommandText = sb.ToString();

            // Return DataTable

            DBA_Common dbaCommon = new DBA_Common();
            Boolean result = dbaCommon.DBUpdate(con, cmd);
            cmd.Connection.Close();
            return result;
        }

        /// <summary>
        /// 通知情報更新
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="pTVWL701T">更新情報</param>
        /// <returns>更新結果</returns>
        public Boolean UpdateTVWL701T(OracleConnection con, TVWL701T pTVWL701T)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("UPDATE TVWL701T");
            sb.Append("   SET KB_TUTIBUN = :KB_TUTIBUN");
            sb.Append("      ,MJ_TUTITLE = :MJ_TUTITLE");
            sb.Append("      ,MJ_TAISHOHANBAITEN = :MJ_TAISHOHANBAITEN");
            sb.Append("      ,MJ_TUTIMESSAGE = :MJ_TUTIMESSAGE");
            sb.Append("      ,DD_TUTIFROM = :DD_TUTIFROM");
            sb.Append("      ,DD_TUTITO = :DD_TUTITO");
            sb.Append("      ,MJ_DELFLG = :MJ_DELFLG");
            sb.Append("      ,DT_KOSIN = SYSDATE");
            sb.Append("      ,CD_KSNSYA = :CD_KSNSYA");
            sb.Append("      ,CD_KSNAPP = :CD_KSNAPP");
            sb.Append(" WHERE CD_TUTI = :CD_TUTI");

            // Set Parameter
            cmd.Parameters.Add("KB_TUTIBUN", OracleDbType.Char).Value = pTVWL701T.KB_TUTIBUN;
            cmd.Parameters.Add("MJ_TUTITLE", OracleDbType.Char).Value = pTVWL701T.MJ_TUTITLE;
            cmd.Parameters.Add("MJ_TAISHOHANBAITEN", OracleDbType.Char).Value = pTVWL701T.MJ_TAISHOHANBAITEN;
            cmd.Parameters.Add("MJ_TUTIMESSAGE", OracleDbType.Char).Value = pTVWL701T.MJ_TUTIMESSAGE;
            cmd.Parameters.Add("DD_TUTIFROM", OracleDbType.TimeStamp).Value = DateTime.Parse(pTVWL701T.DD_TUTIFROM);
            cmd.Parameters.Add("DD_TUTITO", OracleDbType.TimeStamp).Value = DateTime.Parse(pTVWL701T.DD_TUTITO);
            cmd.Parameters.Add("MJ_DELFLG", OracleDbType.Char).Value = pTVWL701T.MJ_DELFLG;
            cmd.Parameters.Add("CD_KSNSYA", OracleDbType.Char).Value = pTVWL701T.CD_KSNSYA;
            cmd.Parameters.Add("CD_KSNAPP", OracleDbType.Char).Value = pTVWL701T.CD_KSNAPP;
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = pTVWL701T.CD_TUTI;

            cmd.CommandText = sb.ToString();

            // Return DataTable

            DBA_Common dbaCommon = new DBA_Common();
            Boolean result = dbaCommon.DBUpdate(con, cmd);
            cmd.Connection.Close();
            return result;
        }
        /// <summary>
        /// 添付ファイル詳細登録
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="pTVWL706T">登録情報</param>
        /// <returns>登録結果</returns>
        public Boolean InsertTVWL706T(OracleConnection con, TVWL706T pTVWL706T)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("INSERT INTO TVWL706T (");
            sb.Append(" CD_TUTI, ");
            sb.Append(" CD_LOG, ");
            sb.Append(" MJ_TENPFILE, ");
            sb.Append(" DT_SAKUSEI, ");
            sb.Append(" DT_KOSIN, ");
            sb.Append(" CD_SKSISYA, ");
            sb.Append(" CD_KSNSYA, ");
            sb.Append(" CD_SKSIAPP, ");
            sb.Append(" CD_KSNAPP ) ");
            sb.Append("VALUES ( ");
            sb.Append(" :CD_TUTI, ");
            sb.Append(" :CD_LOG, ");
            sb.Append(" :MJ_TENPFILE, ");
            sb.Append(" SYSDATE, ");
            sb.Append(" SYSDATE, ");
            sb.Append(" :CD_SKSISYA, ");
            sb.Append(" :CD_KSNSYA, ");
            sb.Append(" :CD_SKSIAPP, ");
            sb.Append(" :CD_KSNAPP ) ");

            // Set Parameter
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = pTVWL706T.CD_TUTI;
            cmd.Parameters.Add("CD_LOG", OracleDbType.Char).Value = pTVWL706T.CD_LOG;
            cmd.Parameters.Add("MJ_TENPFILE", OracleDbType.Char).Value = pTVWL706T.MJ_TENPFILE;
            cmd.Parameters.Add("CD_SKSISYA", OracleDbType.Char).Value = pTVWL706T.CD_SKSISYA;
            cmd.Parameters.Add("CD_KSNSYA", OracleDbType.Char).Value = pTVWL706T.CD_KSNSYA;
            cmd.Parameters.Add("CD_SKSIAPP", OracleDbType.Char).Value = pTVWL706T.CD_SKSIAPP;
            cmd.Parameters.Add("CD_KSNAPP", OracleDbType.Char).Value = pTVWL706T.CD_KSNAPP;

            cmd.CommandText = sb.ToString();

            // Return DataTable

            DBA_Common dbaCommon = new DBA_Common();
            Boolean result = dbaCommon.DBUpdate(con, cmd);
            cmd.Connection.Close();
            return result;
        }

        /// <summary>
        /// 添付ファイル詳細更新
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="pTVWL706T">更新情報</param>
        /// <returns>更新結果</returns>
        public Boolean UpdateTVWL706T(OracleConnection con, TVWL706T pTVWL706T)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("UPDATE TVWL706T");
            sb.Append("   SET MJ_TENPFILE = :MJ_TENPFILE");
            sb.Append("      ,DT_KOSIN = SYSDATE");
            sb.Append("      ,CD_KSNSYA = :CD_KSNSYA");
            sb.Append("      ,CD_KSNAPP = :CD_KSNAPP");
            sb.Append(" WHERE CD_TUTI = :CD_TUTI");
            sb.Append(" AND CD_LOG = :CD_LOG");

            // Set Parameter
            cmd.Parameters.Add("MJ_TENPFILE", OracleDbType.Char).Value = pTVWL706T.MJ_TENPFILE;
            cmd.Parameters.Add("CD_KSNSYA", OracleDbType.Char).Value = pTVWL706T.CD_KSNSYA;
            cmd.Parameters.Add("CD_KSNAPP", OracleDbType.Char).Value = pTVWL706T.CD_KSNAPP;
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = pTVWL706T.CD_TUTI;
            cmd.Parameters.Add("CD_LOG", OracleDbType.Char).Value = pTVWL706T.CD_LOG;

            cmd.CommandText = sb.ToString();

            // Return DataTable

            DBA_Common dbaCommon = new DBA_Common();
            Boolean result = dbaCommon.DBUpdate(con, cmd);
            cmd.Connection.Close();
            return result;
        }
    }
}