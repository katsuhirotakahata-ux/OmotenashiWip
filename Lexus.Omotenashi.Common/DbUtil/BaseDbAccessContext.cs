using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;

namespace Lexus.Omotenashi.Common.DbUtil
{
    public abstract class BaseDbAccessContext
    {
        protected string _programId;
        private Func<string> _userIdFunc;
        protected DbConnection _connection;                                       // データベース接続

        #region コンストラクタ

        /// <summary>
        /// DBAccessContextを初期化する
        /// </summary>
        public BaseDbAccessContext(string programId)
        {
            this._programId = programId;
            System.Configuration.ConnectionStringSettings settings = System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionString"];
            DbProviderFactory factory = DbProviderFactories.GetFactory(settings.ProviderName);
            _connection = factory.CreateConnection();
            _connection.ConnectionString = settings.ConnectionString;
        }

        /// <summary>
        /// DBAccessContextを初期化する
        /// </summary>
        public BaseDbAccessContext(string programId, DbConnection dbConnection)
        {
            this._programId = programId;
            _connection = dbConnection;
        }
        #endregion

        public void SetUserIdFunc(Func<string> func)
        {
            this._userIdFunc = func;
        }

        protected string UserId
        {
            get
            {
                if (_userIdFunc == null)
                {
                    return "unknown";
                }
                else
                {
                    return this._userIdFunc();
                }
            }
        }

        public DbConnection Connection
        {
            get
            {
                return _connection;
            }
        }

        #region IDisposable

        /// <summary>
        /// DB接続を破棄する
        /// </summary>
        public void Dispose()
        {
            if (_connection != null)
            {
                _connection.Dispose();
            }
        }
        #endregion
    }
}
