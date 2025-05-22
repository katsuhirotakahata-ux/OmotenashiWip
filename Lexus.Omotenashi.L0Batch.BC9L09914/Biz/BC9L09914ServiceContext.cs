using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09914Common.MVCUtil;
using Lexus.Omotenashi.BC9L09914Common.DbUtil;
using Lexus.Omotenashi.BC9L09914DBAccess;

namespace Lexus.Omotenashi.BC9L09914Biz
{
    public partial class BC9L09914ServiceContext : BaseServiceContext
    {
        #region 変数定義
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

        public BC9L09914ServiceContext(string programId)
            : base(programId, new BC9L09914DbAccessContext(programId))
        {
        }

        public BC9L09914ServiceContext(string programId, string hanbaitenCd)
            : base(programId, new BC9L09914DbAccessContext(programId))
        {
            this.SetCdHanbaitenFunc(() => hanbaitenCd);
        }

        public BC9L09914ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion
    }
}
