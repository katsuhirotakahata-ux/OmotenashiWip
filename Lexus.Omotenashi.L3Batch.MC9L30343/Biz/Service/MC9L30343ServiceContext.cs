using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.MC9L30343DbAccess;

namespace Lexus.Omotenashi.MC9L30343Biz.Service
{
    public partial class MC9L30343ServiceContext : BaseServiceContext
    {
        #region 変数定義
        #endregion

        public MC9L30343ServiceContext(string programId)
            : base(programId, new MC9L30343DbAccessContext(programId))
        {
        }

        public MC9L30343ServiceContext(string programId, string hanbaitenCd)
            : base(programId, new MC9L30343DbAccessContext(programId))
        {
            this.SetCdHanbaitenFunc(() => hanbaitenCd);
        }

        public MC9L30343ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        #endregion
    }
}
