using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.MC9L30343.Interface;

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
