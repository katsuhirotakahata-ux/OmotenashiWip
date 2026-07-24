using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2Biz.Service;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2Biz.Service
{
    public class L2ServiceContext : BaseServiceContext
    {
        #region 変数定義
        private ISC9L20124Service _SC9L20124Service;
        private IIC9L20101Service _IC9L20101Service;
        private ISC9L20125Service _SC9L20125Service;
        private ISC9L20115Service _SC9L20115Service;
        private ISC9L20116Service _SC9L20116Service;
        private ISC9L20117Service _SC9L20117Service;
        private IIC9L20130Service _IC9L20130Service;
        private IIC9L20132Service _IC9L20132Service;
        private IIC9L20133Service _IC9L20133Service;
        private ISC9L20121Service _SC9L20121Service;
        private IIC9L20134Service _IC9L20134Service;
        private IIC9L20135Service _IC9L20135Service;
        private IIC9L20136Service _IC9L20136Service;
        private IIC9L20137Service _IC9L20137Service;
        private IIC9L20141Service _IC9L20141Service;
        private IIC9L20144Service _IC9L20144Service;
        private IIC9L20153Service _IC9L20153Service;
        private ISC9L20145Service _SC9L20145Service;
		private IBC9L20140Service _BC9L20140Service;
		private IBC9L20154Service _BC9L20154Service;
        private ISC9L20218Service _SC9L20218Service;
        private IBC9L20160Service _BC9L20160Service;
        #endregion

        public L2ServiceContext(string programId)
            : base(programId, new L2DbAccessContext(programId))
        {
        }

        public L2ServiceContext(string programId, string hanbaitenCd)
            : base(programId, new L2DbAccessContext(programId))
        {
            this.SetCdHanbaitenFunc(() => hanbaitenCd);
        }

        public L2ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        public ISC9L20124Service SC9L20124Service
        {
            get { return _SC9L20124Service ?? (_SC9L20124Service = BizProxy<ISC9L20124Service>.Create(new SC9L20124Service((L2ServiceContext)this))); }
        }
        public IIC9L20101Service IC9L20101Service
        {
            get { return _IC9L20101Service ?? (_IC9L20101Service = BizProxy<IIC9L20101Service>.Create(new IC9L20101Service((L2ServiceContext)this))); }
        }
        public ISC9L20125Service SC9L20125Service
        {
            get { return _SC9L20125Service ?? (_SC9L20125Service = BizProxy<ISC9L20125Service>.Create(new SC9L20125Service((L2ServiceContext)this))); }
        }
        public IIC9L20130Service IC9L20130Service
        {
            get { return _IC9L20130Service ?? (_IC9L20130Service = BizProxy<IIC9L20130Service>.Create(new IC9L20130Service((L2ServiceContext)this))); }
        }
        public IIC9L20132Service IC9L20132Service
        {
            get { return _IC9L20132Service ?? (_IC9L20132Service = BizProxy<IIC9L20132Service>.Create(new IC9L20132Service((L2ServiceContext)this))); }
        }
        public IIC9L20133Service IC9L20133Service
        {
            get { return _IC9L20133Service ?? (_IC9L20133Service = BizProxy<IIC9L20133Service>.Create(new IC9L20133Service((L2ServiceContext)this))); }
        }
        public ISC9L20115Service SC9L20115Service
        {
            get { return _SC9L20115Service ?? (_SC9L20115Service = BizProxy<ISC9L20115Service>.Create(new SC9L20115Service((L2ServiceContext)this))); }
        }
        public ISC9L20116Service SC9L20116Service
        {
            get { return _SC9L20116Service ?? (_SC9L20116Service = BizProxy<ISC9L20116Service>.Create(new SC9L20116Service((L2ServiceContext)this))); }
        }
        public ISC9L20117Service SC9L20117Service
        {
            get { return _SC9L20117Service ?? (_SC9L20117Service = BizProxy<ISC9L20117Service>.Create(new SC9L20117Service((L2ServiceContext)this))); }
        }
        public ISC9L20121Service SC9L20121Service
        {
            get { return _SC9L20121Service ?? (_SC9L20121Service = BizProxy<ISC9L20121Service>.Create(new SC9L20121Service((L2ServiceContext)this))); }
        }
        public IIC9L20134Service IC9L20134Service
        {
            get { return _IC9L20134Service ?? (_IC9L20134Service = BizProxy<IIC9L20134Service>.Create(new IC9L20134Service((L2ServiceContext)this))); }
        }
        public IIC9L20135Service IC9L20135Service
        {
            get { return _IC9L20135Service ?? (_IC9L20135Service = BizProxy<IIC9L20135Service>.Create(new IC9L20135Service((L2ServiceContext)this))); }
        }
        public IIC9L20136Service IC9L20136Service
        {
            get { return _IC9L20136Service ?? (_IC9L20136Service = BizProxy<IIC9L20136Service>.Create(new IC9L20136Service((L2ServiceContext)this))); }
        }
        public IIC9L20137Service IC9L20137Service
        {
            get { return _IC9L20137Service ?? (_IC9L20137Service = BizProxy<IIC9L20137Service>.Create(new IC9L20137Service((L2ServiceContext)this))); }
        }
        public IIC9L20141Service IC9L20141Service
        {
            get { return _IC9L20141Service ?? (_IC9L20141Service = BizProxy<IIC9L20141Service>.Create(new IC9L20141Service((L2ServiceContext)this))); }
        }
        public IIC9L20144Service IC9L20144Service
        {
            get { return _IC9L20144Service ?? (_IC9L20144Service = BizProxy<IIC9L20144Service>.Create(new IC9L20144Service((L2ServiceContext)this))); }
        }
        public IIC9L20153Service IC9L20153Service
        {
            get { return _IC9L20153Service ?? (_IC9L20153Service = BizProxy<IIC9L20153Service>.Create(new IC9L20153Service((L2ServiceContext)this))); }
        }
        public ISC9L20145Service SC9L20145Service
        {
            get { return _SC9L20145Service ?? (_SC9L20145Service = BizProxy<ISC9L20145Service>.Create(new SC9L20145Service((L2ServiceContext)this))); }
        }
        public IBC9L20140Service BC9L20140Service
        {
            get { return _BC9L20140Service ?? (_BC9L20140Service = BizProxy<IBC9L20140Service>.Create(new BC9L20140Service((L2ServiceContext)this))); }
        }
		public IBC9L20154Service BC9L20154Service
		{
			get { return _BC9L20154Service ?? (_BC9L20154Service = BizProxy<IBC9L20154Service>.Create(new BC9L20154Service((L2ServiceContext)this))); }
		}
        public ISC9L20218Service SC9L20218Service
        {
            get { return _SC9L20218Service ?? (_SC9L20218Service = BizProxy<ISC9L20218Service>.Create(new SC9L20218Service((L2ServiceContext)this))); }
        }
        public IBC9L20160Service BC9L20160Service
        {
            get { return _BC9L20160Service ?? (_BC9L20160Service = BizProxy<IBC9L20160Service>.Create(new BC9L20160Service((L2ServiceContext)this))); }
        }
        #endregion
    }
}
