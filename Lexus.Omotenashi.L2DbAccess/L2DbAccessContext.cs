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
        private IIC9L20101Repository _IC9L20101Repository;
        private ISC9L20125Repository _SC9L20125Repository;
        private ISC9L20115Repository _SC9L20115Repository;
        private ISC9L20121Repository _SC9L20121Repository;
        private ISC9L20123Repository _SC9L20123Repository;
        private IIC9L20130Repository _IC9L20130Repository;
        private IIC9L20132Repository _IC9L20132Repository;
        private IIC9L20134Repository _IC9L20134Repository;
        private IIC9L20136Repository _IC9L20136Repository;
        private IIC9L20137Repository _IC9L20137Repository;
        private IReceptionRepository _ReceptionRepository;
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
            get { return _NotifyVisitRepository ?? (_NotifyVisitRepository = new NotifyVisitRepository(_programId, UserId, _connection)); }
        }
        public ISC9L20124Repository SC9L20124Repository
        {
            get { return _SC9L20124Repository ?? (_SC9L20124Repository = new SC9L20124Repository(_programId, UserId, _connection)); }
        }
        public IIC9L20101Repository IC9L20101Repository
        {
            get { return _IC9L20101Repository ?? (_IC9L20101Repository = new IC9L20101Repository(_programId, UserId, _connection)); }
        }
        public ISC9L20125Repository SC9L20125Repository
        {
            get { return _SC9L20125Repository ?? (_SC9L20125Repository = new SC9L20125Repository(_programId, UserId, _connection)); }
        }
        public ISC9L20115Repository SC9L20115Repository
        {
            get { return _SC9L20115Repository ?? (_SC9L20115Repository = new SC9L20115Repository(_programId, UserId, _connection)); }
        }
        public ISC9L20121Repository SC9L20121Repository
        {
            get { return _SC9L20121Repository ?? (_SC9L20121Repository = new SC9L20121Repository(_programId, UserId, _connection)); }
        }
        public ISC9L20123Repository SC9L20123Repository
        {
            get { return _SC9L20123Repository ?? (_SC9L20123Repository = new SC9L20123Repository(_programId, UserId, _connection)); }
        }
        public IIC9L20130Repository IC9L20130Repository
        {
            get { return _IC9L20130Repository ?? (_IC9L20130Repository = new IC9L20130Repository(_programId, UserId, _connection)); }
        }
        public IIC9L20132Repository IC9L20132Repository
        {
            get { return _IC9L20132Repository ?? (_IC9L20132Repository = new IC9L20132Repository(_programId, UserId, _connection)); }
        }
        public IIC9L20134Repository IC9L20134Repository
        {
            get { return _IC9L20134Repository ?? (_IC9L20134Repository = new IC9L20134Repository(_programId, UserId, _connection)); }
        }
        public IIC9L20136Repository IC9L20136Repository
        {
            get { return _IC9L20136Repository ?? (_IC9L20136Repository = new IC9L20136Repository(_programId, UserId, _connection)); }
        }
        public IIC9L20137Repository IC9L20137Repository
        {
            get { return _IC9L20137Repository ?? (_IC9L20137Repository = new IC9L20137Repository(_programId, UserId, _connection)); }
        }
        public IReceptionRepository ReceptionRepository
        {
            get { return _ReceptionRepository ?? (_ReceptionRepository = new ReceptionRepository(_programId, UserId, _connection)); }
        }
        #endregion
    }
}
