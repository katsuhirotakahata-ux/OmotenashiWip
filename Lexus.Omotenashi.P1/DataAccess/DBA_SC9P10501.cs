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
    public class DBA_SC9P10501
    {
        /// <summary>
        /// 編集用ファイル管理情報取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="CdFile">ファイルコード</param>
        /// <returns>ファイル情報DT</returns>
        public DataTable GetUploadData(OracleConnection con, String CdFile)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("select KB_FILE,");
            sb.Append(" MJ_FILETITLE, ");
            sb.Append(" MJ_TENPFILE, ");
            sb.Append(" MJ_YOUTO, ");
            sb.Append(" KB_SOUHU, ");
            sb.Append(" MJ_DELFLG, ");
            sb.Append(" UKTK_FLG, ");
            sb.Append(" WATCH_FLG, ");
            sb.Append(" SENSYA_FLG ");
            sb.Append("from TVWL702T ");
            sb.Append("where CD_FILE =:CD_FILE  ");

            // Set Parameter
            cmd.Parameters.Add("CD_FILE", OracleDbType.Char).Value = CdFile;

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// 確認画面出力用送付先管理データ取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="SoufuCd">送付先区分</param>
        /// <returns>送付先管理DT</returns>
        public DataTable GetSoufuData(OracleConnection con, String SoufuCd)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("select KB_SOUHU,");
            sb.Append(" MJ_SOUHUNAME, ");
            sb.Append(" MJ_SOUHUMAIL ");
            sb.Append("from TVWL703T ");
            sb.Append("where KB_SOUHU =:KB_SOUHU  ");

            // Set Parameter
            cmd.Parameters.Add("KB_SOUHU", OracleDbType.Char).Value = SoufuCd;

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// ファイルコードの最大値を取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <returns>ファイル管理DT</returns>
        public DataTable GetMaxFileCd(OracleConnection con)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("select MAX(CD_FILE) CD_FILE ");
            sb.Append("from TVWL702T ");


            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// ファイル管理情報登録
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="pTVWL702T">登録情報</param>
        /// <returns>登録結果</returns>
        public Boolean InsertTVWL702T(OracleConnection con, TVWL702T pTVWL702T)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("INSERT INTO TVWL702T (");
            sb.Append(" CD_FILE, ");
            sb.Append(" KB_FILE, ");
            sb.Append(" MJ_FILETITLE, ");
            sb.Append(" MJ_TENPFILE, ");
            sb.Append(" MJ_YOUTO, ");
            sb.Append(" KB_SOUHU, ");
            sb.Append(" MJ_DELFLG, ");
            sb.Append(" UKTK_FLG, ");
            sb.Append(" WATCH_FLG, ");
            sb.Append(" SENSYA_FLG, ");
            sb.Append(" DT_SAKUSEI, ");
            sb.Append(" DT_KOSIN, ");
            sb.Append(" CD_SKSISYA, ");
            sb.Append(" CD_KSNSYA, ");
            sb.Append(" CD_SKSIAPP, ");
            sb.Append(" CD_KSNAPP ) ");
            sb.Append("VALUES ( ");
            sb.Append(" :CD_FILE, ");
            sb.Append(" :KB_FILE, ");
            sb.Append(" :MJ_FILETITLE, ");
            sb.Append(" :MJ_TENPFILE, ");
            sb.Append(" :MJ_YOUTO, ");
            sb.Append(" :KB_SOUHU, ");
            sb.Append(" :MJ_DELFLG, ");
            sb.Append(" :UKTK_FLG, ");
            sb.Append(" :WATCH_FLG, ");
            sb.Append(" :SENSYA_FLG, ");
            sb.Append(" SYSDATE, ");
            sb.Append(" SYSDATE, ");
            sb.Append(" :CD_SKSISYA, ");
            sb.Append(" :CD_KSNSYA, ");
            sb.Append(" :CD_SKSIAPP, ");
            sb.Append(" :CD_KSNAPP ) ");

            // Set Parameter
            cmd.Parameters.Add("CD_FILE", OracleDbType.Char).Value = pTVWL702T.CD_FILE;
            cmd.Parameters.Add("KB_FILE", OracleDbType.Char).Value = pTVWL702T.KB_FILE;
            cmd.Parameters.Add("MJ_FILETITLE", OracleDbType.Char).Value = pTVWL702T.MJ_FILETITLE;
            cmd.Parameters.Add("MJ_TENPFILE", OracleDbType.Char).Value = pTVWL702T.MJ_TENPFILE;
            cmd.Parameters.Add("MJ_YOUTO", OracleDbType.Char).Value = pTVWL702T.MJ_YOUTO;
            cmd.Parameters.Add("KB_SOUHU", OracleDbType.Char).Value = pTVWL702T.KB_SOUHU;
            cmd.Parameters.Add("MJ_DELFLG", OracleDbType.Char).Value = pTVWL702T.MJ_DELFLG;
            cmd.Parameters.Add("UKTK_FLG", OracleDbType.Char).Value = pTVWL702T.UKTK_FLG;
            cmd.Parameters.Add("WATCH_FLG", OracleDbType.Char).Value = pTVWL702T.WATCH_FLG;
            cmd.Parameters.Add("SENSYA_FLG", OracleDbType.Char).Value = pTVWL702T.SENSYA_FLG;
            cmd.Parameters.Add("CD_SKSISYA", OracleDbType.Char).Value = pTVWL702T.CD_SKSISYA;
            cmd.Parameters.Add("CD_KSNSYA", OracleDbType.Char).Value = pTVWL702T.CD_KSNSYA;
            cmd.Parameters.Add("CD_SKSIAPP", OracleDbType.Char).Value = pTVWL702T.CD_SKSIAPP;
            cmd.Parameters.Add("CD_KSNAPP", OracleDbType.Char).Value = pTVWL702T.CD_KSNAPP;

            cmd.CommandText = sb.ToString();

            // Return DataTable

            DBA_Common dbaCommon = new DBA_Common();
            Boolean result = dbaCommon.DBUpdate(con, cmd);
            cmd.Connection.Close();
            return result;
        }

        /// <summary>
        /// ファイル管理情報更新
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="pTVWL702T">更新情報</param>
        /// <returns>更新結果</returns>
        public Boolean UpdateTVWL702T(OracleConnection con, TVWL702T pTVWL702T)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("UPDATE TVWL702T");
            sb.Append("   SET KB_FILE = :KB_FILE");
            sb.Append("      ,MJ_FILETITLE = :MJ_FILETITLE");
            sb.Append("      ,MJ_TENPFILE = :MJ_TENPFILE");
            sb.Append("      ,MJ_YOUTO = :MJ_YOUTO");
            sb.Append("      ,KB_SOUHU = :KB_SOUHU");
            sb.Append("      ,MJ_DELFLG = :MJ_DELFLG");
            sb.Append("      ,UKTK_FLG = :UKTK_FLG");
            sb.Append("      ,WATCH_FLG = :WATCH_FLG");
            sb.Append("      ,SENSYA_FLG = :SENSYA_FLG");
            sb.Append("      ,DT_KOSIN = SYSDATE");
            sb.Append("      ,CD_KSNSYA = :CD_KSNSYA");
            sb.Append("      ,CD_KSNAPP = :CD_KSNAPP");
            sb.Append(" WHERE CD_FILE = :CD_FILE");

            // Set Parameter
            cmd.Parameters.Add("KB_FILE", OracleDbType.Char).Value = pTVWL702T.KB_FILE;
            cmd.Parameters.Add("MJ_FILETITLE", OracleDbType.Char).Value = pTVWL702T.MJ_FILETITLE;
            cmd.Parameters.Add("MJ_TENPFILE", OracleDbType.Char).Value = pTVWL702T.MJ_TENPFILE;
            cmd.Parameters.Add("MJ_YOUTO", OracleDbType.Char).Value = pTVWL702T.MJ_YOUTO;
            cmd.Parameters.Add("KB_SOUHU", OracleDbType.Char).Value = pTVWL702T.KB_SOUHU;
            cmd.Parameters.Add("MJ_DELFLG", OracleDbType.Char).Value = pTVWL702T.MJ_DELFLG;
            cmd.Parameters.Add("UKTK_FLG", OracleDbType.Char).Value = pTVWL702T.UKTK_FLG;
            cmd.Parameters.Add("WATCH_FLG", OracleDbType.Char).Value = pTVWL702T.WATCH_FLG;
            cmd.Parameters.Add("SENSYA_FLG", OracleDbType.Char).Value = pTVWL702T.SENSYA_FLG;
            cmd.Parameters.Add("CD_KSNSYA", OracleDbType.Char).Value = pTVWL702T.CD_KSNSYA;
            cmd.Parameters.Add("CD_KSNAPP", OracleDbType.Char).Value = pTVWL702T.CD_KSNAPP;
            cmd.Parameters.Add("CD_FILE", OracleDbType.Char).Value = pTVWL702T.CD_FILE;

            cmd.CommandText = sb.ToString();

            // Return DataTable

            DBA_Common dbaCommon = new DBA_Common();
            Boolean result = dbaCommon.DBUpdate(con, cmd);
            cmd.Connection.Close();
            return result;
        }
    }
}