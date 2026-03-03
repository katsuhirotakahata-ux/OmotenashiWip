using Lexus.Omotenashi.BC9L09903.Interface;
using Lexus.Omotenashi.Common.DbUtil;

namespace Lexus.Omotenashi.BC9L09903DbAccess
{
    public abstract class BC9P10103BaseRepository : BaseRepository, IBC9P10103BaseRepository
    {
        #region コンストラクタ
        public BC9P10103BaseRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion
    }
}
