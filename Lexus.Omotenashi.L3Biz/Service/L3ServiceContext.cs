using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Api;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        #region 変数定義
        // 変数とプロパティの定義は各サービスクラスに定義してください
        #endregion

        public L3ServiceContext(string programId)
            : base(programId, new L3DbAccessContext(programId))
        {
        }

        public L3ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }
        
        public L3ServiceContext(string programId, BaseServiceContext serviceContext)
            : base(programId, new L3DbAccessContext(programId, serviceContext.DbContext.Connection))
        {
        }

        #region サービスコンテキスト取得
        // 変数とプロパティの定義は各サービスクラスに定義してください
        #endregion
    }
}
