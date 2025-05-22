using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;
using System.Data;
using System.Web;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using System.Data.SqlTypes;
using System.Reflection;
using System.Diagnostics;
using System.Runtime.Remoting.Contexts;
using System.Configuration;

namespace Lexus.Omotenashi.Common.DbUtil
{
    public abstract class BaseRepository : MarshalByRefObject
    {
        BaseDbAccessContext _context;
        private string _programId;
        private string _userId;
        private string _hanbaitenCd;
        private DbConnection _connection;
        private DbDataAdapter _adapter;

        #region コンストラクタ
        /// <summary>
        /// 初期化する
        /// </summary>
        /// <param name="connection">データベース接続</param>
        public BaseRepository(BaseDbAccessContext context)
        {
            if (context.Connection == null)
            {
                throw new ArgumentNullException("connection == null");
            }
            this._programId = context.ProgramId;
            this._hanbaitenCd = context.HanbaitenCd;
            this._userId = context.UserId;
            this._connection = context.Connection;
            this._context = context;
        }
        #endregion

        #region プロパティ
        /// <summary>
        /// プログラムIDを取得する。
        /// </summary>
        protected string ProgramId
        {
            get { return _programId; }
        }

        /// <summary>
        /// ログイン中のユーザIDを取得する。
        /// 非ログイン状態では"unknown"が取得できる。
        /// </summary>
        protected string UserId
        {
            get { return _userId; }
        }

        /// <summary>
        /// ログイン中の販売店コードを取得する。
        /// </summary>
        protected string HanbaitenCd
        {
            get { return _hanbaitenCd; }
        }

        internal void SetUserId(string userId)
        {
            this._userId = userId;
        }

        /// <summary>
        /// DB接続を取得する
        /// </summary>
        public DbConnection Connection
        {
            get { return _connection; }
        }

        /// <summary>
        /// データアダプターを取得または設定します。
        /// </summary>
        protected DbDataAdapter Adapter
        {
            get
            {
                if (_adapter == null)
                {
                    // データアダプターを初期化する
                    string providerName = this.Connection.GetType().Namespace;
                    DbProviderFactory factory = DbProviderFactories.GetFactory(providerName);
                    _adapter = factory.CreateDataAdapter();
                }
                return _adapter;
            }
            set
            {
                _adapter = value;
            }
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 検索コマンドを実行してデータテーブルにセットする
        /// </summary>
        /// <param name="dt">データテーブル</param>
        /// <param name="selectCmd">検索コマンド</param>
        /// <returns>データ件数</returns>
        protected int Fill(DataTable dt, DbCommand selectCmd)
        {
            if (_context.CurrentTransaction != null)
            {
                selectCmd.Transaction = _context.CurrentTransaction;
            }
            ReplaceTableName(selectCmd);
            this.Adapter.SelectCommand = selectCmd;

            // 経過時間を計測
            var stopwatch = new System.Diagnostics.Stopwatch();
            stopwatch.Start();

            // 検索コマンドを実行
            var ret = this.Adapter.Fill(dt);

            // 経過時間を計測終了し、データベースログの追加
            stopwatch.Stop();
            AddSqlLog(stopwatch.Elapsed, selectCmd);

            return ret;
        }

        /// <summary>
        /// DataRowでDBを登録するコマンドを作る
        /// </summary>
        /// <param name="dataRow">登録データ</param>
        /// <returns>コマンド</returns>
        protected DbCommand MakeCommandForInsertRow(DataRow dataRow)
        {
            // コマンド
            DbCommand cmd = this.Connection.CreateCommand();

            // コマンドテキストを編集する
            cmd.CommandText = string.Format("INSERT INTO {0} ({1}) VALUES ({2})",
                dataRow.Table.TableName,
                string.Join(", ", dataRow.Table.Columns.Cast<DataColumn>().Select(o => o.ColumnName)),
                string.Join(", ", dataRow.Table.Columns.Cast<DataColumn>().Select(o => ":" + o.ColumnName)));

            // パラメーターを追加する
            DbParameter param;
            foreach (DataColumn column in dataRow.Table.Columns)
            {
                param = cmd.CreateParameter();
                param.ParameterName = ":" + column.ColumnName;
                param.SourceColumn = column.ColumnName;
                param.SourceVersion = DataRowVersion.Current;
                param.Direction = ParameterDirection.Input;
                param.Value = dataRow[column.ColumnName];
                cmd.Parameters.Add(param);
            }

            return cmd;
        }

        /// <summary>
        /// DataRowでDBを更新するコマンドを作る
        /// </summary>
        /// <param name="dataRow">更新データ</param>
        /// <returns>コマンド</returns>
        protected DbCommand MakeCommandForUpdateRow(DataRow dataRow)
        {
            // コマンド
            DbCommand cmd = this.Connection.CreateCommand();

            // 主キー名
            DataColumn[] primaryKeys = dataRow.Table.PrimaryKey;

            // 主キー列リスト
            IList<DataColumn> pkClmLst = dataRow.Table.Columns.Cast<DataColumn>().Where(o => primaryKeys.Contains(o)).ToList();

            // 主キー以外の列のリスト
            IList<DataColumn> otherClmLst = dataRow.Table.Columns.Cast<DataColumn>().Where(o => !primaryKeys.Contains(o)).ToList();

            // コマンドテキストを編集する
            cmd.CommandText = string.Format("UPDATE {0} SET {1} WHERE {2}",
                dataRow.Table.TableName,
                string.Join(", ", otherClmLst.Select(o => string.Format("{0} = :{0}", o.ColumnName))),
                string.Join(" AND ", pkClmLst.Select(o => string.Format("{0} = :{0}", o.ColumnName))));

            // パラメーターを追加する
            DbParameter param;
            foreach (DataColumn column in dataRow.Table.Columns)
            {
                param = cmd.CreateParameter();
                param.ParameterName = ":" + column.ColumnName;
                param.SourceColumn = column.ColumnName;
                param.SourceVersion = DataRowVersion.Current;
                param.Direction = ParameterDirection.Input;
                param.Value = dataRow[column.ColumnName];

                cmd.Parameters.Add(param);
            }

            return cmd;
        }

        /// <summary>
        /// DataRowで削除するコマンドを作る
        /// </summary>
        /// <param name="dataRow">削除DataRow</param>
        /// <returns>コマンド</returns>
        protected DbCommand MakeCommandForDeleteRow(DataRow dataRow)
        {
            // コマンド
            DbCommand cmd = this.Connection.CreateCommand();

            // 主キー列リスト
            IList<DataColumn> pkClmLst = dataRow.Table.Columns.Cast<DataColumn>()
                .Where(o => dataRow.Table.PrimaryKey.Contains(o)).ToList();

            // コマンドテキストを編集する
            cmd.CommandText = string.Format("DELETE FROM {0} WHERE {1}",
                dataRow.Table.TableName,
                string.Join(" AND ", pkClmLst.Select(o => string.Format("{0} = :{0}", o.ColumnName))));

            // パラメーターを追加する
            DbParameter param;
            foreach (DataColumn column in dataRow.Table.PrimaryKey)
            {
                param = cmd.CreateParameter();
                param.ParameterName = ":" + column.ColumnName;
                param.SourceColumn = column.ColumnName;
                param.SourceVersion = DataRowVersion.Current;
                param.Direction = ParameterDirection.Input;
                param.Value = dataRow[column.ColumnName];
                cmd.Parameters.Add(param);
            }

            return cmd;
        }

        /// <summary>
        /// データベース接続のオープンとクローズを管理してコマンドを実行します。
        /// </summary>
        /// <typeparam name="T">コマンド戻り値の型</typeparam>
        /// <param name="command">コマンドを実行するメソッド</param>
        /// <returns>コマンド戻り値</returns>
        protected virtual T Execute<T>(Func<T> command)
        {
            // データベース接続が閉じた可能性があります
            // 接続が閉じたらデータベース接続を開く
            DbConnection con = this.Connection;
            bool isConOpen = con.State.HasFlag(ConnectionState.Open);
            if (!isConOpen)
                con.Open();

            try
            {
                // コマンドを実行する
                return command();
            }
            finally
            {
                // 接続を開いた場合は閉じる
                if (!isConOpen)
                    con.Close();
            }
        }

        /// <summary>
        /// コマンドを実行する
        /// </summary>
        /// <param name="command">コマンド</param>
        /// <returns>実行行数</returns>
        protected int ExecuteNonQuery(DbCommand command)
        {
            if (_context.CurrentTransaction != null)
            {
                command.Transaction = _context.CurrentTransaction;
            }
            ReplaceTableName(command);

            // 経過時間を計測
            var stopwatch = new System.Diagnostics.Stopwatch();
            stopwatch.Start();

            int ret = this.Execute(new Func<int>(() => command.ExecuteNonQuery()));

            // 経過時間を計測終了し、データベースログの追加
            stopwatch.Stop();
            AddSqlLog(stopwatch.Elapsed, command);

            return ret;
        }

        /// <summary>
        /// コマンドのテーブルがリンクテーブルの場合、リンクテーブル名に置換える
        /// </summary>
        /// <param name="cmd">DBコマンド</param>
        private void ReplaceTableName(DbCommand cmd)
        {
            // コマンドテキスト
            string cmdText = cmd.CommandText;
            
            // パラメーター
            string param = "Parameter";
            try { foreach (DbParameter a in cmd.Parameters) { param += "[" + a.ParameterName + "=" + a.Value + "]"; } }
            catch (Exception e) { param = ""; }

            //変数バインドオプション設定
            cmd.GetType().GetProperty("BindByName").SetValue(cmd, true, null);

            Log.TraceSQL(cmdText + ";\r\n" + param);
        }

        /// <summary>
        /// 検索して結果の最初行の最初列を戻す
        /// </summary>
        /// <param name="command">コマンド</param>
        /// <returns>最初のセル値</returns>
        protected object ExecuteScalar(DbCommand command)
        {
            ReplaceTableName(command);

            // 経過時間を計測
            var stopwatch = new System.Diagnostics.Stopwatch();
            stopwatch.Start();

            object ret = this.Execute(new Func<object>(() => command.ExecuteScalar()));

            // 経過時間を計測終了し、データベースログの追加
            stopwatch.Stop();
            AddSqlLog(stopwatch.Elapsed, command);

            return ret;
        }

        /// <summary>
        /// 検索して結果のDataReaderを戻す
        /// </summary>
        /// <param name="command">コマンド</param>
        /// <returns>DataReader</returns>
        protected DbDataReader ExecuteReader(DbCommand command)
        {
            ReplaceTableName(command);
            return this.ExecuteReader(command, CommandBehavior.Default);
        }

        /// <summary>
        /// 検索して結果のDataReaderを戻す
        /// </summary>
        /// <param name="command">コマンド</param>
        /// <param name="behavior">CommandBehavior</param>
        /// <returns>DataReader</returns>
        protected DbDataReader ExecuteReader(DbCommand command, CommandBehavior behavior)
        {
            // データベース接続が閉じていたら
            bool connectionWasOpen = this.Connection.State.HasFlag(System.Data.ConnectionState.Open);
            if (!connectionWasOpen)
            {
                // データベース接続を開く
                this.Connection.Open();

                // DataReaderが終了した時、データベース接続を閉じる
                behavior = behavior | System.Data.CommandBehavior.CloseConnection;
            }

            DbDataReader ret = command.ExecuteReader(behavior);
            return ret;
        }
        #endregion


        /// <summary>
        /// SQLログの追加
        /// </summary>
        /// <param name="elapsed">実行時間</param>
        /// <param name="command">DBコマンド</param>
        protected void AddSqlLog(TimeSpan elapsed, DbCommand command)
        {
            StackFrame stackFrame = new StackFrame(2);
            String methodName = stackFrame.GetMethod().ReflectedType.Name + "." + stackFrame.GetMethod().Name;

            String userIpAddress = "unknown";
            if (HttpContext.Current?.Request != null)
            {
                userIpAddress = HttpContext.Current.Request.UserHostAddress;
            }

            var sqlValue = InputDatabaseLog.CreateSqlDescription(command.CommandText, command.Parameters);

            var cdKaisya = _context.CdKaisya;
            var cdSyozoten = _context.CdSyozoten;
            var cdDealer = _context.CdDealer;
            if (cdDealer == "*****")
            {
                var dealer = ConfigurationManager.AppSettings["LogMonitoring.CD_DEALER"];
                if(dealer != null)
                {
                    cdDealer = dealer;
                }
            }

            // SQLログを追加
            var log = new InputDatabaseLog(
                DateTime.Now - elapsed,
                DateTime.Now, 
                elapsed,
                methodName, 
                "1", 
                sqlValue,
                LogLevel.Information, 
                _userId, 
                userIpAddress,
                cdKaisya,
                cdSyozoten,
                cdDealer);

            LogManager.GetInstance().AddLog(log);

        }
    }
}
