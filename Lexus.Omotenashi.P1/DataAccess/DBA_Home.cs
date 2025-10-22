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
    public class DBA_Home
    {

        /// <summary>
        /// お知らせエリア取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <returns>お知らせ情報DT</returns>
        public DataTable GetOshiraseData(OracleConnection con)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("select CD_TUTI,");
            sb.Append(" TO_CHAR(DT_KOSIN,'yyyy/MM/DD HH24:MI') KOSIN, ");
            sb.Append(" Case KB_TUTIBUN ");
            sb.Append(" WHEN '1'  THEN '障害' ");
            sb.Append(" WHEN '2'  THEN '緊急' ");
            sb.Append(" WHEN '3'  THEN 'システム関係' ");
            sb.Append(" WHEN '4'  THEN 'FAQ' ");
            sb.Append(" WHEN '5'  THEN 'その他おしらせ' ");
            sb.Append(" END KB_TUTIBUN, ");
            sb.Append(" MJ_TUTITLE, ");
            sb.Append(" MJ_TENPFILE, ");
            sb.Append(" NVL2(MJ_TENPFILE,'true','false') IMAGE_VISIBLE, ");
            sb.Append(" Case KB_TUTIBUN ");
            sb.Append("  WHEN '1'  THEN '2' ");
            sb.Append("  WHEN '2'  THEN '1' ");
            sb.Append("  WHEN '3'  THEN '3' ");
            sb.Append("  WHEN '4'  THEN '4' ");
            sb.Append("  WHEN '5'  THEN '5' ");
            // 2020/05/26 STA STEP1.5対応
            sb.Append("  END OrderbyInfo, ");
            sb.Append("  TO_CHAR(DD_TUTIFROM,'yyyy/MM/DD HH24:MI') TUTIFROM ");
            // 2020/05/26 END STEP1.5対応
            sb.Append("from TVWL701T ");
            sb.Append("where TO_CHAR(DD_TUTIFROM,'yyyymmdd') <= TO_CHAR(SYSDATE,'yyyymmdd') ");
            sb.Append("  and TO_CHAR(DD_TUTITO,'yyyymmdd') >= TO_CHAR(SYSDATE,'yyyymmdd') ");
            // 2020/06/26 STA 削除フラグ条件漏れ対応
            sb.Append("  and MJ_DELFLG = :MJ_DELFLG ");
            // 2020/06/26 END 削除フラグ条件漏れ対応
            sb.Append(" order by OrderbyInfo,KOSIN desc");

            // 2020/06/26 STA 削除フラグ条件漏れ対応
            cmd.Parameters.Add("MJ_DELFLG", OracleDbType.Char).Value = CommonConstants.FLG.OFF;
            // 2020/06/26 END 削除フラグ条件漏れ対応


            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }



    }
}