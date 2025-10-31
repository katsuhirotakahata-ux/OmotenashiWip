using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09919Common.MVCUtil;
using Lexus.Omotenashi.BC9L09919Common.DbUtil;
using Lexus.Omotenashi.BC9L09919DBAccess;

namespace Lexus.Omotenashi.BC9L09919Biz
{
    public partial class BC9L09919ServiceContext : BaseServiceContext
    {
        #region 変数定義
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

        public BC9L09919ServiceContext(string programId)
            : base(programId, new BC9L09919DbAccessContext(programId))
        {
        }

        public BC9L09919ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion
    }
}
