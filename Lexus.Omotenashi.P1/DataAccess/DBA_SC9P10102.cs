using OmotenashiPortalSite.Common;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;

namespace OmotenashiPortalSite.DataAccess
{
    public class DBA_SC9P10102
    {
        /// <summary>
        /// 既読フラグを既読にする
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="id">通知コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns></returns>
        public Boolean UpdateKidoku(OracleConnection con, string id, string cdHanbaiten, string cdKaisya, string cdSyain)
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
            cmd.Parameters.Add("FL_KIDOKU", OracleDbType.Char).Value = CommonConstants.FLG.ON;
            cmd.Parameters.Add("CD_HANBAITEN", OracleDbType.Char).Value = cdHanbaiten;
            cmd.Parameters.Add("CD_KAISYA", OracleDbType.Char).Value = cdKaisya;
            cmd.Parameters.Add("CD_SYAIN", OracleDbType.Char).Value = cdSyain;
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = id;


            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            Boolean result = dbaCommon.DBUpdate(con, cmd);
            return result;
        }

        /// <summary>
        /// お知らせ詳細情報を取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="id">通知コード</param>
        /// <returns>お知らせ情報</returns>
        public DataTable GetShosai(OracleConnection con, string id)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("SELECT ");
            sb.Append(" MJ_TUTITLE ");
            sb.Append(" , MJ_TUTIMESSAGE ");
            sb.Append("FROM ");
            sb.Append(" TVWL701T ");
            sb.Append("WHERE ");
            sb.Append(" CD_TUTI = :CD_TUTI ");

            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = id;

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// 添付ファイルを取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="id">通知コード</param>
        /// <returns>添付ファイル</returns>
        public DataTable GetTenpFileData(OracleConnection con, string id)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("SELECT ");
            sb.Append(" MJ_TENPFILE ");
            sb.Append("FROM ");
            sb.Append(" TVWL706T ");
            sb.Append("WHERE ");
            sb.Append(" CD_TUTI = :CD_TUTI ");
            sb.Append("ORDER BY ");
            sb.Append(" CD_LOG ");

            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = id;

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }
    }
}