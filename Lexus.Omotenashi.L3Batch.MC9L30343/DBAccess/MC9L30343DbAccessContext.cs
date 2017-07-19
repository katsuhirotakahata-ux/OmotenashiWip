using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.MC9L30343DbAccess
{
    public partial class MC9L30343DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

        #region コンストラクタ
        public MC9L30343DbAccessContext(string programId)
            : base(programId)
        {
        }

        public MC9L30343DbAccessContext(string programId, DbConnection dbConnection, TransactionHolder tranHolder)
            : base(programId, dbConnection, tranHolder)
        {
        }
        #endregion

        #region リポジトリ
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

    }
}
