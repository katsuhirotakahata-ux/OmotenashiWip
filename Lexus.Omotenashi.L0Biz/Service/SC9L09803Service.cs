using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class SC9L09803Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09803Service
    {
        
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L09803Service(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion
    }
}
