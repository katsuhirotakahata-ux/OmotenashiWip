using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using Lexus.Omotenashi.BC9L09918Common.DbUtil;
using Lexus.Omotenashi.BC9L09918Common.DbUtil.Attribute;
using Lexus.Omotenashi.BC9L09918DBAccess.Interface;

namespace Lexus.Omotenashi.BC9L09918DBAccess
{
    public partial class BC9L09918DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

        #region コンストラクタ
        public BC9L09918DbAccessContext(string programId)
            : base(programId)
        {
        }

        public BC9L09918DbAccessContext(string programId, DbConnection dbConnection, TransactionHolder tranHolder)
            : base(programId, dbConnection, tranHolder)
        {
        }
        #endregion

        #region リポジトリ
        // 変数とプロパティ定義は各リポジトリクラスに記述してください
        #endregion

    }
}
