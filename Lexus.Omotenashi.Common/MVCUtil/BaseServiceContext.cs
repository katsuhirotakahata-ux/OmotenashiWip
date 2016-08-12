using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;

namespace Lexus.Omotenashi.Common.MVCUtil
{
    public abstract class BaseServiceContext
    {
        #region 変数定義
        private BaseDbAccessContext _context;
        #endregion

        public BaseServiceContext(BaseDbAccessContext context)
        {
            this._context = context;
        }

        public BaseDbAccessContext DbContext
        {
            get { return _context; }
        }
    }
}
