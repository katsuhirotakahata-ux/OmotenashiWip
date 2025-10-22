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
    /// <summary>
    /// 運営側ホームDataAccess
    /// </summary>
    public class DBA_Syosai
    {

        /// <summary>
        /// 通知情報取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="Tsuchi_Cd">通知コード</param>
        /// <returns>お知らせ情報DT</returns>
        public DataTable GetTsuchiData(OracleConnection con,String Tsuchi_Cd)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("select KB_TUTIBUN,MJ_TUTITLE,MJ_TUNAIYO,MJ_TENPFILE");
            sb.Append(" from TVWL701T ");
            sb.Append(" where CD_TUTI=:CD_TUTI ");


            // Set Parameter
            cmd.Parameters.Add("CD_TUTI", OracleDbType.Char).Value = Tsuchi_Cd;


            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }



    }
}