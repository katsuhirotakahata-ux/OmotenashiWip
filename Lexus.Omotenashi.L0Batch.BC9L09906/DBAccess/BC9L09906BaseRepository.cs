using Lexus.Omotenashi.BC9L09906Common.DbUtil;
using Lexus.Omotenashi.BC9L09906DBAccess.Interface;

namespace Lexus.Omotenashi.BC9L09906DBAccess
{
    public abstract class BC9L09906BaseRepository : BaseRepository, IBC9L09906BaseRepository
    {
        #region コンストラクタ
        public BC9L09906BaseRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion
    }
}
