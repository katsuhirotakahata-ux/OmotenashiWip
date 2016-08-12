using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess;
//using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public class L3ServiceContext : BaseServiceContext
    {
        #region 変数定義
        #endregion

        public L3ServiceContext()
            : base(new L3DbAccessContext())
        {
        }

        public L3ServiceContext(BaseDbAccessContext dbContext)
            : base(dbContext)
        {
        }

        #region サービスコンテキスト取得
        #endregion
    }
}
