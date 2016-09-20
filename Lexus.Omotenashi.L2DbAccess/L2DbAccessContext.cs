using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    public class L2DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        private INotifyVisitRepository _NotifyVisitRepository;
        private ISC9L20124Repository _SC9L20124Repository;
        private IIC9L20101Repository _C9L20101Repository;
        #endregion

        #region コンストラクタ
        public L2DbAccessContext(string programId)
            : base(programId)
        {
        }
        #endregion

        #region リポジトリ
        public INotifyVisitRepository NotifyVisitRepository
        {
            get { return _NotifyVisitRepository ?? (_NotifyVisitRepository = new NotifyVisitRepository(_programId, _connection)); }
        }
        public ISC9L20124Repository SC9L20124Repository
        {
            get { return _SC9L20124Repository ?? (_SC9L20124Repository = new SC9L20124Repository(_programId, _connection)); }
        }
        public IIC9L20101Repository C9L20101Repository
        {
            get { return _C9L20101Repository ?? (_C9L20101Repository = new IC9L20101Repository(_programId, _connection)); }
        }
        #endregion
    }
}
