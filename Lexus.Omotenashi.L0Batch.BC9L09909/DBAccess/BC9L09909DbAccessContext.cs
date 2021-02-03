using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using Lexus.Omotenashi.BC9L09909Common.DbUtil;
using Lexus.Omotenashi.BC9L09909Common.DbUtil.Attribute;
using Lexus.Omotenashi.BC9L09909DBAccess.Interface;

namespace Lexus.Omotenashi.BC9L09909DBAccess
{
    public partial class BC9L09909DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

        #region コンストラクタ
        public BC9L09909DbAccessContext(string programId)
            : base(programId)
        {
        }

        public BC9L09909DbAccessContext(string programId, DbConnection dbConnection, TransactionHolder tranHolder)
            : base(programId, dbConnection, tranHolder)
        {
        }
        #endregion

        #region リポジトリ
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

    }
}
