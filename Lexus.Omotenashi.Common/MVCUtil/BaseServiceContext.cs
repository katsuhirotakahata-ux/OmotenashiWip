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
        private string _programId;
        #endregion

        public BaseServiceContext(string programId)
        {
            this._programId = programId;
        }

        public BaseServiceContext(string programId, BaseDbAccessContext context)
        {
            this._context = context;
        }

        public BaseDbAccessContext DbContext
        {
            get { return _context; }
        }

        public string ProgramId
        {
            get { return _programId; }
        }
    }
}
