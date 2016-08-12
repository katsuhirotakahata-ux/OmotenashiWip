using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L4DbAccess;
//using Lexus.Omotenashi.L4Biz.Service.Interface;

namespace Lexus.Omotenashi.L4Biz.Service
{
    public class L4ServiceContext : BaseServiceContext
    {
        #region 変数定義
        #endregion

        public L4ServiceContext()
            : base(new L4DbAccessContext())
        {
        }

        public L4ServiceContext(BaseDbAccessContext dbContext)
            : base(dbContext)
        {
        }

        #region サービスコンテキスト取得
        #endregion
    }
}
