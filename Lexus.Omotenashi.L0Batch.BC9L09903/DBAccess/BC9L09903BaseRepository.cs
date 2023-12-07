using Lexus.Omotenashi.BC9L09903.Interface;
using Lexus.Omotenashi.Common.DbUtil;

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
