using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30334Service _SC9L30334 = null;

        public ISC9L30334Service SC9L30334
        {
            get { return _SC9L30334 ?? (_SC9L30334 = new SC9L30334Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public class SC9L30334Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30334Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30334Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion
    }
}
