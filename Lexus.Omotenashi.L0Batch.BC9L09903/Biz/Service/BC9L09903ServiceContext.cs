using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.BC9L09903DbAccess;

namespace Lexus.Omotenashi.BC9L09903Biz.Service
{
    public partial class BC9L09903ServiceContext : BaseServiceContext
    {
        #region 変数定義
        #endregion

        public BC9L09903ServiceContext(string programId)
            : base(programId, new BC9L09903DbAccessContext(programId))
        {
        }

        public BC9L09903ServiceContext(string programId, string hanbaitenCd)
            : base(programId, new BC9L09903DbAccessContext(programId))
        {
            this.SetCdHanbaitenFunc(() => hanbaitenCd);
        }

        public BC9L09903ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        #endregion
    }
}
