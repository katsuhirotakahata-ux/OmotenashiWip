using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Configuration;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 洗車マスタメンテ
    /// </summary>
    public class SC9L00252Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L00252Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L00252Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion
    }
}
