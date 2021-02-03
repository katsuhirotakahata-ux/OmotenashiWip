using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.BC9L09909Common.DbUtil;
using Lexus.Omotenashi.BC9L09909Common.DbUtil.Attribute;
using Lexus.Omotenashi.BC9L09909DBAccess.Interface;
using System.Reflection;
using System.Data.OracleClient;

namespace Lexus.Omotenashi.BC9L09909DBAccess
{
    public abstract class BC9L09909BaseRepository : BaseRepository, IBC9L09909BaseRepository
    {
        #region コンストラクタ
        public BC9L09909BaseRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion
    }
}
