using System;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IScStaffService _scStaff = null;
        public IScStaffService scStaff
        {
            get { return _scStaff ?? (_scStaff = new ScStaffService(this)); }
        }
    }
    #endregion

    #region 引数クラス
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class ScStaffService : BaseService<L3ServiceContext, L3DbAccessContext>, IScStaffService
    {
        #region 変数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public ScStaffService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region スタッフリスト
        #endregion

        #region SC応対
        #endregion

        #region スタッフスケジュール
        #endregion

    }
}
