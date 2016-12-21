using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30604Service _SC9L30604 = null;

        public ISC9L30604Service SC9L30604
        {
            get { return _SC9L30604 ?? (_SC9L30604 = new SC9L30604Service(this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3Biz.Service.Views
{

    public class SC9L30604Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30604Service
    {
        #region 変数

        #endregion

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
        /// <param name="context"></param>
        public SC9L30604Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        #endregion
    }
}
