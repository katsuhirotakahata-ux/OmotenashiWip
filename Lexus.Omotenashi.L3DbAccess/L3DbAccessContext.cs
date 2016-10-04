using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
//using Lexus.Omotenashi.L3DbAccess.Interface;

namespace Lexus.Omotenashi.L3DbAccess
{
    public class L3DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        #endregion

        #region コンストラクタ
        public L3DbAccessContext(string programId)
            : base(programId)
        {
        }
        #endregion

        #region リポジトリ
        #endregion
    }
}
