using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30333Service _SC9L30333 = null;

        public ISC9L30333Service SC9L30333
        {
            get { return _SC9L30333 ?? (_SC9L30333 = new SC9L30333Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public class SC9L30333Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30333Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30333Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion
    }
}
