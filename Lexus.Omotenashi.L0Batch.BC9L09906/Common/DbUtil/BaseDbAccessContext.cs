using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;

namespace Lexus.Omotenashi.BC9L09906Common.DbUtil
{
    public abstract class BaseDbAccessContext
    {
        protected string _programId;
        private Func<string> _userIdFunc;
        protected Func<string> _hanbaitenCdFunc;
        private Func<string> _cdKaisyaFunc;
        private Func<string> _cdSyozotenFunc;
        private Func<string> _cdDealerFunc;
        protected DbConnection _connection;                                       // データベース接続
        protected TransactionHolder _currentTransaction = new TransactionHolder();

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
        public BaseDbAccessContext(string programId, DbConnection dbConnection, TransactionHolder tranHolder)
        {
            this._programId = programId;
            _connection = dbConnection;
            _currentTransaction = tranHolder;
        }
        #endregion

        public void SetUserIdFunc(Func<string> func)
        {
            this._userIdFunc = func;
        }

        public void SetCdHanbaitenFunc(Func<string> func)
        {
            this._hanbaitenCdFunc = func;
        }

        public void SetCdKaisyaFunc(Func<string> func)
        {
            this._cdKaisyaFunc = func;
        }

        public void SetCdSyozotenFunc(Func<string> func)
        {
            this._cdSyozotenFunc = func;
        }

        public void SetCdDealerFunc(Func<string> func)
        {
            this._cdDealerFunc = func;
        }

        public string ProgramId
        {
            get
            {
                return _programId;
            }
        }

        public string UserId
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

        public string HanbaitenCd
        {
            get
            {
                if (_hanbaitenCdFunc == null)
                {
                    return "*****";
                }
                else
                {
                    return this._hanbaitenCdFunc();
                }
            }
        }

        public string CdKaisya
        {
            get
            {
                if (_cdKaisyaFunc == null)
                {
                    return "**";
                }
                else
                {
                    return this._cdKaisyaFunc();
                }
            }
        }

        public string CdSyozoten
        {
            get
            {
                if (_cdSyozotenFunc == null)
                {
                    return "***";
                }
                else
                {
                    return this._cdSyozotenFunc();
                }
            }
        }

        public string CdDealer
        {
            get
            {
                if (_cdDealerFunc == null)
                {
                    return "*****";
                }
                else
                {
                    return this._cdDealerFunc();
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

        public TransactionHolder TransactionHolder
        {
            get
            {
                return _currentTransaction;
            }
        }

        public DbTransaction CurrentTransaction
        {
            get
            {
                return _currentTransaction.Transaction;
            }
        }

        public void BeginTransaction()
        {
            if (_currentTransaction.Transaction != null)
            {
                throw new Exception("A transaction has been started.");
            }
            _connection.Open();
            _currentTransaction.Transaction = _connection.BeginTransaction();
        }

        public void Commit()
        {
            if (_currentTransaction.Transaction == null)
            {
                throw new Exception("A transaction has not been started.");
            }
            _currentTransaction.Transaction.Commit();
            _currentTransaction = null;
            _connection.Close();
            _connection = null;
        }

        public void Rollback()
        {
            if (_currentTransaction.Transaction == null)
            {
                throw new Exception("A transaction has not been started.");
            }
            _currentTransaction.Transaction.Rollback();
            _currentTransaction = null;
            _connection.Close();
            _connection = null;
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
