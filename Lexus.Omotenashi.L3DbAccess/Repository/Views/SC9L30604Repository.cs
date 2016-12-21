using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30604Repository _SC9L30604 = null;
        public ISC9L30604Repository SC9L30604
        {
            get { return _SC9L30604 ?? (_SC9L30604 = new SC9L30604Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30604Repository : L3BaseRepository, ISC9L30604Repository
    {

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30604";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30604Repository(L3DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        #endregion
    }
}
