using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09918Common.MVCUtil;
using Lexus.Omotenashi.BC9L09918Common.DbUtil;
using Lexus.Omotenashi.BC9L09918DBAccess;

namespace Lexus.Omotenashi.BC9L09918Biz
{
    public partial class BC9L09918ServiceContext : BaseServiceContext
    {
        #region 変数定義
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

        public BC9L09918ServiceContext(string programId)
            : base(programId, new BC9L09918DbAccessContext(programId))
        {
        }

        public BC9L09918ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion
    }
}
