using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class L0DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        private IDummyLoginRepository _DummyLogin;
        private ISC9L20115Repository _SC9L20115Repository;
        #endregion

        #region コンストラクタ
        public L0DbAccessContext(string programId)
            : base(programId)
        {
        }

        public L0DbAccessContext(string programId, DbConnection dbConnection)
            : base(programId, dbConnection)
        {
        }
        #endregion

        #region リポジトリ
        public IDummyLoginRepository DummyLogin
        {
            get { return _DummyLogin ?? (_DummyLogin = new DummyLoginRepository(_programId, UserId, _connection)); }
        }
        public ISC9L20115Repository SC9L20115Repository
        {
            get { return _SC9L20115Repository ?? (_SC9L20115Repository = new SC9L20115Repository(_programId, UserId, _connection)); }
        }
        #endregion
    }
}
