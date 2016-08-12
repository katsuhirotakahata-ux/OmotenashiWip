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
        #endregion

        public L0ServiceContext()
            : base(new L0DbAccessContext())
        {
        }

        public L0ServiceContext(BaseDbAccessContext dbContext)
            : base(dbContext)
        {
        }

        public L0ServiceContext(BaseServiceContext serviceContext)
            : base(new L0DbAccessContext(serviceContext.DbContext.Connection))
        {
        }

        #region サービスコンテキスト取得

        /// <summary>
        /// ログインサービスを取得する
        /// </summary>
        public ILoginService Login
        {
            get { return _loginService ?? (_loginService = new LoginService((L0ServiceContext)this)); }
        }

        #endregion
    }
}
