using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2Biz.Util;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20130_顔認識受信IF
    /// </summary>
    class IC9L20130Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20130Service
    {
        #region コンストラクタ

        public IC9L20130Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion
    }
}
