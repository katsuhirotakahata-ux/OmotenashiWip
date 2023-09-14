using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface;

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
