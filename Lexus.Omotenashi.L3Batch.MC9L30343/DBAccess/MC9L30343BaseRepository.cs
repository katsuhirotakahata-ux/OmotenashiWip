using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.MC9L30343.Interface;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Reflection;
using System.Data.OracleClient;

namespace Lexus.Omotenashi.MC9L30343DbAccess
{
    public abstract class MC9L30341BaseRepository : BaseRepository, IMC9L30343BaseRepository
    {
        #region コンストラクタ
        public MC9L30341BaseRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion
    }
}
