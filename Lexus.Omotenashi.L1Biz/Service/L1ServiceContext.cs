using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess;
//using Lexus.Omotenashi.L1Biz.Service.Interface;

namespace Lexus.Omotenashi.L1Biz.Service
{
    public class L1ServiceContext : BaseServiceContext
    {
        #region 変数定義
        #endregion

        public L1ServiceContext(string programId)
            : base(programId, new L1DbAccessContext(programId))
        {
        }

        public L1ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        #endregion
    }
}
