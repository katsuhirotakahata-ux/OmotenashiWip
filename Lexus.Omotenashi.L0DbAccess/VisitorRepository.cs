using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    class VisitorRepository : BaseRepository, IVisitorRepository
    {
        #region コンストラクタ
        public VisitorRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

       
        #endregion
    }
}
