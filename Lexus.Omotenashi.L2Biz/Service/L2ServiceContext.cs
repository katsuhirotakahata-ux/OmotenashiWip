using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess;
//using Lexus.Omotenashi.L2Biz.Service.Interface;

namespace Lexus.Omotenashi.L2Biz.Service
{
    public class L2ServiceContext : BaseServiceContext
    {
        #region 変数定義
        #endregion

        public L2ServiceContext()
            : base(new L2DbAccessContext())
        {
        }

        public L2ServiceContext(BaseDbAccessContext dbContext)
            : base(dbContext)
        {
        }

        #region サービスコンテキスト取得
        #endregion
    }
}
