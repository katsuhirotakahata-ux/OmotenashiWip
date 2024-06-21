using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Data;
using System.Globalization;
using System.Data.SqlClient;

namespace Lexus.Omotenashi.Common.DbUtil.LogMonitoring
{
    public class LogsWriter
    {
        /// <summary>出力対象ログ</summary>
        private List<IInputLog> Logs;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public  LogsWriter(List<IInputLog> logs)
        {
            Logs = logs;
        }

        
        /// <summary>
        /// ログをセンターサーバのDBへ書き込む
        /// </summary>
        public void Write()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["LogMonitoring.ConnectionString"];
            DbProviderFactory factory = DbProviderFactories.GetFactory(settings.ProviderName);

            using (DbConnection dbConnection = factory.CreateConnection())
            {
                dbConnection.ConnectionString = settings.ConnectionString;
                dbConnection.Open();

                // create table テーブルがなければ作成処理

                // 出力対象ログからテーブル一覧を取得
                var tableNameList = new List<string>();

                foreach (var log in Logs)
                {
                    var tableName = log.TableName;
                    var tableCreationSqlFormat = log.LogKindInfo.TableCreationSqlFormat;
                    var indexCreationSqlFormat = log.LogKindInfo.IndexCreationSqlFormat;

                    if (tableNameList.Contains(tableName) == false)
                    {
                        // テーブル名リストに無ければDBに問い合わせ
                        if (HasTable(dbConnection, tableName))
                        {
                            tableNameList.Add(tableName);
                        }
                        else
                        {
                            // DBになければテーブルを作成
                            CreateTable(dbConnection, tableName, tableCreationSqlFormat, indexCreationSqlFormat);
                            tableNameList.Add(tableName);
                        }
                    }
                }

                // insert
                Insert(dbConnection);

                return; 
            }
        }


        /// <summary>
        /// テーブル有無
        /// </summary>
        /// <param name="dbConnection"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        private bool HasTable(DbConnection dbConnection, string tableName )
        {

            DbCommand command = dbConnection.CreateCommand();
            command.CommandText = "SELECT * FROM USER_TABLES WHERE table_name = '" + tableName.ToUpper() + "'";
            if (command.ExecuteScalar() != null)
            {
                return true;
            }

            return false;
        }


        /// <summary>
        /// テーブル作成
        /// </summary>
        /// <param name="dbConnection"></param>
        /// <param name="tableName"></param>
        /// <param name="tableCreationSqlFormat"></param>
        /// <param name="indexCreationSqlFormat"></param>
        /// <param name="retried"></param>
        private void CreateTable(DbConnection dbConnection, string tableName, string tableCreationSqlFormat, string indexCreationSqlFormat, bool retried = false)
        {
            try
            {
                // テーブル作成
                DbCommand command = dbConnection.CreateCommand();
                command.CommandText = String.Format(CultureInfo.InvariantCulture, tableCreationSqlFormat, tableName);
                command.ExecuteNonQuery();

                var createIndexes = String.Format(CultureInfo.InvariantCulture, indexCreationSqlFormat, tableName).Split(';');
                foreach (var createIndex in createIndexes)
                {
                    DbCommand commandi = dbConnection.CreateCommand();
                    commandi.CommandText = createIndex;
                    commandi.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                if (retried == false)
                {
                    // テーブルCREATEは複数インスタンスから実行されるため競合して失敗する可能性があるので例外とはせずに
                    // 再度テーブル有無を問い合わせし、それでもない場合のみテーブル作成を再度行うする。
                    Task.Delay(500 + new Random().Next(0, 500));
                    if (HasTable(dbConnection, tableName) == false)
                    {
                        CreateTable(dbConnection, tableName, tableCreationSqlFormat, indexCreationSqlFormat, true);
                    }
                }
                else
                {
                    // リトライ時に例外が発生した場合は何らかのエラーが発生しているため例外とする
                    throw ex;
                }
            }
        }


        /// <summary>
        /// INSERT実行
        /// </summary>
        /// <param name="dbConnection"></param>
        private void Insert(DbConnection dbConnection)
        {

            DbCommand command = dbConnection.CreateCommand();
            
            var sb = new StringBuilder();

            sb.AppendLine("INSERT ALL");

            int i = 0;
            foreach (var log in Logs)
            {
                log.AppendInsertSqlAndParam(i, sb, command);
                i++;
            }

            sb.AppendLine(" SELECT * FROM DUAL");
            command.CommandText = sb.ToString();

            command.ExecuteNonQuery();

            return;
        }
    }
}
