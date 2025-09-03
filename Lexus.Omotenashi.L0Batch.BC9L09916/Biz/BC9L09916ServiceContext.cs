using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09916Common.MVCUtil;
using Lexus.Omotenashi.BC9L09916Common.DbUtil;
using Lexus.Omotenashi.BC9L09916DBAccess;

namespace Lexus.Omotenashi.BC9L09916Biz
{
    public partial class BC9L09916ServiceContext : BaseServiceContext
    {
        #region 変数定義
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

        public BC9L09916ServiceContext(string programId)
            : base(programId, new BC9L09916DbAccessContext(programId))
        {
        }

        public BC9L09916ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion
    }
}
