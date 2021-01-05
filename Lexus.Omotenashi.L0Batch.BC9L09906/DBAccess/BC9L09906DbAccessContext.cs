using System.Data.Common;
using Lexus.Omotenashi.BC9L09906Common.DbUtil;

namespace Lexus.Omotenashi.BC9L09906DBAccess
{
    public partial class BC9L09906DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

        #region コンストラクタ
        public BC9L09906DbAccessContext(string programId)
            : base(programId)
        {
        }

        public BC9L09906DbAccessContext(string programId, DbConnection dbConnection, TransactionHolder tranHolder)
            : base(programId, dbConnection, tranHolder)
        {
        }
        #endregion

        #region リポジトリ
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion
    }
}
