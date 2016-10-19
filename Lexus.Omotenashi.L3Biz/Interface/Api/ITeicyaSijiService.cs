using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface ITeicyaSijiService
    {
        int Set(CommonKey cmnKey, ServingInstructInfo[] sevInfo, DbTransaction txn);
    }
}
