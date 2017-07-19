using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.Util
{
    /// <summary>
    /// お客様表示名取得ユーティリティ
    /// </summary>
    public static class CustomerDisplayNameUtil
    {
        /// <summary>
        /// お客様表示名取得
        /// </summary>
        /// <param name="cstmrCd"></param>
        /// <returns>お客様表示名</returns>
        public static CustomerDisplayNameModel GetCustomerDisplayName(decimal cstmrCd)
        {
            L0ServiceContext context = new L0ServiceContext("OC9L00106");
            return context.GetCustomerDisplayNameService.GetCustomerDisplayName(cstmrCd);
        }
    }
}
