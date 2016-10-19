using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// 担当SC紐づけ情報登録
    /// </summary>
    public interface IVisitorSetSCService
    {
        /// <param name="cmnKey"></param>
        /// <param name="cbSCInfo"></param>
        /// <returns></returns>
        int Set(CommonKey cmnKey, CombineSCInfo cbSCInfo, DbTransaction txn = null);
    }
}
