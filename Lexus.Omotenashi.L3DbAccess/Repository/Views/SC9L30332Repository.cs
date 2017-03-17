using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30332Repository _SC9L30332 = null;
        public ISC9L30332Repository SC9L30332
        {
            get { return _SC9L30332 ?? (_SC9L30332 = new SC9L30332Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// お客様行先管理画面(統合管理タブ)
    /// </summary>
    public class SC9L30332Repository : L3BaseRepository, ISC9L30332Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30332Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion
    }
}
