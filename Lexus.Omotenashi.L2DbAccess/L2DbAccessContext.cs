using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    public class L2DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        private ISC9L20124Repository _SC9L20124Repository;
        private IIC9L20101Repository _IC9L20101Repository;
        private ISC9L20125Repository _SC9L20125Repository;
        private ISC9L20115Repository _SC9L20115Repository;
        private ISC9L20116Repository _SC9L20116Repository;
        private ISC9L20117Repository _SC9L20117Repository;
        private ISC9L20121Repository _SC9L20121Repository;
        private IIC9L20130Repository _IC9L20130Repository;
        private IIC9L20132Repository _IC9L20132Repository;
        private IIC9L20133Repository _IC9L20133Repository;
        private IIC9L20134Repository _IC9L20134Repository;
        private IIC9L20135Repository _IC9L20135Repository;
        private IIC9L20136Repository _IC9L20136Repository;
        private IIC9L20137Repository _IC9L20137Repository;
        private IIC9L20141Repository _IC9L20141Repository;
        private IIC9L20144Repository _IC9L20144Repository;
        private IIC9L20153Repository _IC9L20153Repository;
        private ISC9L20145Repository _SC9L20145Repository;
        private IBC9L20140Repository _BC9L20140Repository;
        private IBC9L20160Repository _BC9L20160Repository;
        #endregion

        #region コンストラクタ
        public L2DbAccessContext(string programId)
            : base(programId)
        {
        }
        #endregion

        #region リポジトリ
        public ISC9L20124Repository SC9L20124Repository
        {
            get { return _SC9L20124Repository ?? (_SC9L20124Repository = DbProxy<ISC9L20124Repository>.Create(new SC9L20124Repository(this))); }
        }
        public IIC9L20101Repository IC9L20101Repository
        {
            get { return _IC9L20101Repository ?? (_IC9L20101Repository = DbProxy<IIC9L20101Repository>.Create(new IC9L20101Repository(this))); }
        }
        public ISC9L20125Repository SC9L20125Repository
        {
            get { return _SC9L20125Repository ?? (_SC9L20125Repository = DbProxy<ISC9L20125Repository>.Create(new SC9L20125Repository(this))); }
        }
        public ISC9L20115Repository SC9L20115Repository
        {
            get { return _SC9L20115Repository ?? (_SC9L20115Repository = DbProxy<ISC9L20115Repository>.Create(new SC9L20115Repository(this))); }
        }
        public ISC9L20116Repository SC9L20116Repository
        {
            get { return _SC9L20116Repository ?? (_SC9L20116Repository = DbProxy<ISC9L20116Repository>.Create(new SC9L20116Repository(this))); }
        }
        public ISC9L20117Repository SC9L20117Repository
        {
            get { return _SC9L20117Repository ?? (_SC9L20117Repository = DbProxy<ISC9L20117Repository>.Create(new SC9L20117Repository(this))); }
        }
        public ISC9L20121Repository SC9L20121Repository
        {
            get { return _SC9L20121Repository ?? (_SC9L20121Repository = DbProxy<ISC9L20121Repository>.Create(new SC9L20121Repository(this))); }
        }
        public IIC9L20130Repository IC9L20130Repository
        {
            get { return _IC9L20130Repository ?? (_IC9L20130Repository = DbProxy<IIC9L20130Repository>.Create(new IC9L20130Repository(this))); }
        }
        public IIC9L20132Repository IC9L20132Repository
        {
            get { return _IC9L20132Repository ?? (_IC9L20132Repository = DbProxy<IIC9L20132Repository>.Create(new IC9L20132Repository(this))); }
        }
        public IIC9L20133Repository IC9L20133Repository
        {
            get { return _IC9L20133Repository ?? (_IC9L20133Repository = DbProxy<IIC9L20133Repository>.Create(new IC9L20133Repository(this))); }
        }
        public IIC9L20134Repository IC9L20134Repository
        {
            get { return _IC9L20134Repository ?? (_IC9L20134Repository = DbProxy<IIC9L20134Repository>.Create(new IC9L20134Repository(this))); }
        }
        public IIC9L20135Repository IC9L20135Repository
        {
            get { return _IC9L20135Repository ?? (_IC9L20135Repository = DbProxy<IIC9L20135Repository>.Create(new IC9L20135Repository(this))); }
        }
        public IIC9L20136Repository IC9L20136Repository
        {
            get { return _IC9L20136Repository ?? (_IC9L20136Repository = DbProxy<IIC9L20136Repository>.Create(new IC9L20136Repository(this))); }
        }
        public IIC9L20137Repository IC9L20137Repository
        {
            get { return _IC9L20137Repository ?? (_IC9L20137Repository = DbProxy<IIC9L20137Repository>.Create(new IC9L20137Repository(this))); }
        }
        public IIC9L20141Repository IC9L20141Repository
        {
            get { return _IC9L20141Repository ?? (_IC9L20141Repository = DbProxy<IIC9L20141Repository>.Create(new IC9L20141Repository(this))); }
        }
        public IIC9L20144Repository IC9L20144Repository
        {
            get { return _IC9L20144Repository ?? (_IC9L20144Repository = DbProxy<IIC9L20144Repository>.Create(new IC9L20144Repository(this))); }
        }
        public IIC9L20153Repository IC9L20153Repository
        {
            get { return _IC9L20153Repository ?? (_IC9L20153Repository = DbProxy<IIC9L20153Repository>.Create(new IC9L20153Repository(this))); }
        }
        public ISC9L20145Repository SC9L20145Repository
        {
            get { return _SC9L20145Repository ?? (_SC9L20145Repository = DbProxy<ISC9L20145Repository>.Create(new SC9L20145Repository(this))); }
        }
        public IBC9L20140Repository BC9L20140Repository
        {
            get { return _BC9L20140Repository ?? (_BC9L20140Repository = DbProxy<IBC9L20140Repository>.Create(new BC9L20140Repository(this))); }
        }
        public IBC9L20160Repository BC9L20160Repository
        {
            get { return _BC9L20160Repository ?? (_BC9L20160Repository = DbProxy<IBC9L20160Repository>.Create(new BC9L20160Repository(this))); }
        }
        #endregion
    }
}
