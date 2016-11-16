using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ITeicyaSijiService
    {
        //int Set(CommonKey cmnKey, ServingInstructInfo[] sevInfo, DbTransaction txn);
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <returns></returns>
        int Set(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo);
    }
}
