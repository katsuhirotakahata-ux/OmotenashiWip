using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.BC9L09903DbAccess;
using Lexus.Omotenashi.BC9P10103DbAccess;

namespace Lexus.Omotenashi.BC9P10103Biz.Service
{
    public partial class BC9P10103ServiceContext : BaseServiceContext
    {
        #region 変数定義
        #endregion

        public BC9P10103ServiceContext(string programId)
            : base(programId, new BC9P10103DbAccessContext(programId))
        {
        }

        public BC9P10103ServiceContext(string programId, string hanbaitenCd)
            : base(programId, new BC9P10103DbAccessContext(programId))
        {
            this.SetCdHanbaitenFunc(() => hanbaitenCd);
        }

        public BC9P10103ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        #endregion
    }
}
