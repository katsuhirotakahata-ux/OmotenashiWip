using System;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IAC9L30914Service _AC9L30914 = null;

        public IAC9L30914Service AC9L30914
        {
            get { return _AC9L30914 ?? (_AC9L30914 = new AC9L30914Service(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    public class AC9L30914Service : BaseService<L3ServiceContext, L3DbAccessContext>, IAC9L30914Service
    {
        #region 変数
        private const string FUNC_ID = "AC9L30914";
        #endregion

        #region 定数
        
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public AC9L30914Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
 
        #endregion
    }
}
