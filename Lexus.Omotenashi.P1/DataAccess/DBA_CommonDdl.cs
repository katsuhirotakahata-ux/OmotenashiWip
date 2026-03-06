using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Text;
using Oracle.ManagedDataAccess.Client;
using OmotenashiPortalSite.Common;

namespace OmotenashiPortalSite.DataAccess
{
    public class DBA_CommonDdl
    {
        /// <summary>
        ///  お知らせ一覧登録画面の分類用、DropDownList作成
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <param name="TsutiCd">通知コード</param>
        /// <returns>お知らせ情報DT</returns>
        public DataTable GetTUTIBUN(OracleConnection con)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append(" SELECT KB_TUTIBUN,MJ_TUTIBUN ");
            sb.Append(" FROM TVWL705M ");
            sb.Append(" ORDER BY KB_TUTIBUN ASC ");

            cmd.CommandText = sb.ToString();

            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);
            cmd.Connection.Close();
            return dt;
        }

        /// <summary>
        /// ファイルアップロード画面の区分用、DropDownList作成
        /// </summary>
        /// <returns>DropDownList</returns>
        public List<DropDownItem> GetFileKbn()
        {
            string[] code = { "0", CommonConstants.KbDonwloadFile.TYOUHYOU, CommonConstants.KbDonwloadFile.MANUAL };
            string[] name = { "", CommonConstants.FILE_KBNMEI.REPORT, CommonConstants.FILE_KBNMEI.MANUAL };

            return GetDropDownList(code, name);
        }

        /// <summary>
        /// DropDownListに設定する値を受け取り、DropDownList作成
        /// </summary>
        /// <param name="code">DropDownListに表示される値のコード</param>
        /// <param name="name">DropDownListに表示される値</param>
        /// <returns>DropDownList</returns>
        private List<DropDownItem> GetDropDownList(string[] code, string[] name)
        {
            List<DropDownItem> dorpDownlist = new List<DropDownItem>();

            int cnt = code.Length;
            DropDownItem dropDownItem = null;

            for (int index = 0; index<cnt;index++)
            {
                dropDownItem = new DropDownItem();
                dropDownItem.Code = code[index];
                dropDownItem.Name = name[index];
                dorpDownlist.Add(dropDownItem);
            }

            return dorpDownlist;
        }

        /// <summary>
        /// 送付先名の一覧を取得
        /// </summary>
        /// <param name="con">コネクション</param>
        /// <returns>送付先名一覧</returns>
        public List<DropDownItem> GetSofusakiList(OracleConnection con)
        {
            StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            // SQL Create
            sb.Append("select KB_SOUHU CODE, MJ_SOUHUNAME NAME ");
            sb.Append("from TVWL703T ");
            sb.Append("Order by  KB_SOUHU ");


            return GetDropDownList(sb.ToString(), con);
        }

        /// <summary>
        /// SQLを実行してDropDownListを戻り返す。
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        private List<DropDownItem> GetDropDownList(string sql, OracleConnection con)
        {
            List<DropDownItem> dorpDownlist = new List<DropDownItem>();

            //StringBuilder sb = new StringBuilder();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = con;

            cmd.CommandText = sql;
            // Return DataTable
            DBA_Common dbaCommon = new DBA_Common();
            DataTable dt = dbaCommon.DBSelect(cmd);

            if (dt.Rows.Count > 0)
            {
                DropDownItem dropDownItem = null;

                dropDownItem = new DropDownItem();
                //空白設定
                dropDownItem.Code = "0";
                dropDownItem.Name = " ";
                dorpDownlist.Add(dropDownItem);
                foreach (DataRow dr in dt.Rows)
                {
                    dropDownItem = new DropDownItem();
                    dropDownItem.Code = dr["CODE"].ToString().Trim();
                    dropDownItem.Name = dr["NAME"].ToString();
                    dorpDownlist.Add(dropDownItem);
                }
            }
            return dorpDownlist;
        }
    }
}