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
    class VisitorChipRepository : BaseRepository, IVisitorChipRepository
    {
        #region コンストラクタ
        public VisitorChipRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        #endregion
    }
}
