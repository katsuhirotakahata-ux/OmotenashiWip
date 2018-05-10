using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class RFtagInfoRepository : BaseRepository, IRFtagInfoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public RFtagInfoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
    }
}
