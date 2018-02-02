using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Reflection;
using Lexus.Omotenashi.L3Biz.DTO;
using System.Data.OracleClient;

namespace Lexus.Omotenashi.L3DbAccess
{
    public abstract class L3BaseRepository : CommonRepository, IL3BaseRepository
    {
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public L3BaseRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
    }
}
