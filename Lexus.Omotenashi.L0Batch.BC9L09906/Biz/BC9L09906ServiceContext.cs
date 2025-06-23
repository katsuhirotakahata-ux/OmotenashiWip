using Lexus.Omotenashi.BC9L09906Common.DbUtil;
using Lexus.Omotenashi.BC9L09906Common.MVCUtil;
using Lexus.Omotenashi.BC9L09906DBAccess;

namespace Lexus.Omotenashi.BC9L09906Biz
{
    public partial class BC9L09906ServiceContext : BaseServiceContext
    {
        #region 変数定義
        // 変数とプロパティ定義は各サービスクラスに記述してください
        #endregion

        public BC9L09906ServiceContext(string programId)
            : base(programId, new BC9L09906DbAccessContext(programId))
        {
        }

        public BC9L09906ServiceContext(string programId, string hanbaitenCd)
            : base(programId, new BC9L09906DbAccessContext(programId))
        {
            this.SetCdHanbaitenFunc(() => hanbaitenCd);
        }

        public BC9L09906ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        // 変数とプロパティ定義は各サービスクラスに記述してください
        #endregion
    }
}
