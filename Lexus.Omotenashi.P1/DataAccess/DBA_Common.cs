using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;


namespace OmotenashiPortalSite.DataAccess
{
    public class DBA_Common
    {

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DBA_Common()
        {

        }


        /// <summary>
        /// Select文を発行する
        /// </summary>
        /// <param name="cmd">SQLコマンド</param>
        /// <returns></returns>
        public DataTable DBSelect(OracleCommand cmd)
        {
            DataTable dtTable = new DataTable();
           
            try
            {
                // SQL文の実行
                OracleDataAdapter sqlAdapter = new OracleDataAdapter(cmd);
                sqlAdapter.Fill(dtTable);

                // 接続解除
                cmd.Connection.Close();
            }
            catch(Exception ex)
            {

            }
            finally
            {
                
            }
            return dtTable;
        }


    }

}