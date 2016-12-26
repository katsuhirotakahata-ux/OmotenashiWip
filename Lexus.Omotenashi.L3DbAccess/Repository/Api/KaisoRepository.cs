using System;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IKaisoRepository _kaiso = null;
        public IKaisoRepository kaiso
        {
            get { return _kaiso ?? (_kaiso = new KaisoRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 回送リポジトリ
    /// </summary>
    public class KaisoRepository : L3BaseRepository, IKaisoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public KaisoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
    }
}
