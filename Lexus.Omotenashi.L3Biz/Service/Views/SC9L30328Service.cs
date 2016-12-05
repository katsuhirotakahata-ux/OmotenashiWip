using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30328Service _SC9L30328 = null;

        public ISC9L30328Service SC9L3032
        {
            get { return _SC9L30328 ?? (_SC9L30328 = new SC9L30328Service(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    public class SC9L30328Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30328Service
    {
        #region 変数
        private const string FUNC_ID = "SC9L30328";
        #endregion

        #region
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30328Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region
        /// <summary>
        /// 店内利用状況詳細データの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>取得結果</returns>
        public SC9L30328Model GetUsedAreaData(string kaisyaCd, string tenpoCd, string tAreaCd)
        {
            // 最大収容組数表示区分の取得
            return null;
        }
        #endregion
    }
}
