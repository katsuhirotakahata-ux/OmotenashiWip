using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class L0ServiceContext : BaseServiceContext
    {
        #region 変数定義
        private ILoginService _loginService;
        private ISC9L20115Service _SC9L20115Service;
        #endregion

        public L0ServiceContext(string programId)
            : base(programId, new L0DbAccessContext(programId))
        {
        }

        public L0ServiceContext(string programId,  BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        public L0ServiceContext(string programId, BaseServiceContext serviceContext)
            : base(programId, new L0DbAccessContext(programId, serviceContext.DbContext.Connection))
        {
            this.SetUserIdFunc(serviceContext.UserIdFunc);
        }

        #region サービスコンテキスト取得

        /// <summary>
        /// ログインサービスを取得する
        /// </summary>
        public ILoginService Login
        {
            get { return _loginService ?? (_loginService = new LoginService((L0ServiceContext)this)); }
        }
        public ISC9L20115Service SC9L20115Service
        {
            get { return _SC9L20115Service ?? (_SC9L20115Service = new SC9L20115Service((L0ServiceContext)this)); }
        }

        #endregion
    }
}
