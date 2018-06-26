using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.BC9L09903.Interface;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Reflection;
using System.Data.OracleClient;

namespace Lexus.Omotenashi.BC9L09903DbAccess
{
    public abstract class BC9L09903BaseRepository : BaseRepository, IBC9L09903BaseRepository
    {
        #region コンストラクタ
        public BC9L09903BaseRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion
    }
}
