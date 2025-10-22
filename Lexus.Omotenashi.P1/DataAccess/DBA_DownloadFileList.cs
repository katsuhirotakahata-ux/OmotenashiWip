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
    public class DBA_DownloadFileList
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DBA_DownloadFileList()
        {

        }

        /// <summary>
        /// ファイル一覧取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <returns>ファイル情報DT</returns>
        public DataTable GetDownloadFileListData(OracleConnection con)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("SELECT ");
            sb.Append("   TVWL702T.CD_FILE ");
            sb.Append(" , TVWL702T.MJ_FILETITLE ");
            sb.Append(" , TVWL702T.MJ_TENPFILE ");
            sb.Append(" , TVWL702T.MJ_YOUTO ");
            sb.Append(" , TO_CHAR(TVWL702T.DT_KOSIN,'yyyy/MM/DD') DT_KOSIN  ");
            sb.Append(" , TVWL703T.MJ_SOUHUNAME ");
            sb.Append(" , TVWL703T.MJ_SOUHUMAIL ");
            sb.Append("FROM TVWL702T ");
            sb.Append("LEFT JOIN TVWL703T ");
            sb.Append("   ON  TVWL702T.KB_SOUHU = TVWL703T.KB_SOUHU ");
            sb.Append("WHERE  ");
            sb.Append("   TVWL702T.KB_FILE=:KB_FILE ");
            sb.Append("   AND TVWL702T.MJ_DELFLG=:MJ_DELFLG ");
            sb.Append("ORDER BY ");
            sb.Append("   TVWL702T.CD_FILE ");

            // Set Parameter
            cmd.Parameters.Add("KB_FILE", OracleDbType.Char).Value = CommonConstants.KbDonwloadFile.TYOUHYOU;
            cmd.Parameters.Add("MJ_DELFLG", OracleDbType.Char).Value = CommonConstants.FLG.OFF;

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

    }
}