using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0DbAccess
{
    class VisitorTableRepository : BaseRepository, IVisitorTableRepository
    {
        #region コンストラクタ
        public VisitorTableRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        #endregion
    }
}
