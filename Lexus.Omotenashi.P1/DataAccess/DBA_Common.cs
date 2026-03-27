using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using OmotenashiPortalSite.Common;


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
        private static Logger log = Logger.GetInstance(DateTime.Now.ToString("yyyyMMdd") + ".log");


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
            catch (Exception ex)
            {

            }
            finally
            {

            }
            return dtTable;
        }

        public Boolean DBUpdate(OracleConnection con, OracleCommand cmd)
        {
            OracleTransaction tran;

            con.Open();
            tran = con.BeginTransaction();
            try
            {
                cmd.BindByName = true;
                cmd.ExecuteNonQuery();

                tran.Commit();

                // 接続解除
                cmd.Connection.Close();

                return true;
            }
            catch (Exception ex)
            {
                tran.Rollback();

                // 接続解除
                cmd.Connection.Close();
                log.Error(ex);

                return false;
            }


        }

        public Boolean DBUpdate(OracleCommand cmd)
        {
            try
            {
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return false;
            }
        }
    }

}