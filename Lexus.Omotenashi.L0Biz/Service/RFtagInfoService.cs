using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class RFtagInfoService : BaseService<L0ServiceContext, L0DbAccessContext>, IRFtagInfoService
    {
        public RFtagInfoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
    }
}
