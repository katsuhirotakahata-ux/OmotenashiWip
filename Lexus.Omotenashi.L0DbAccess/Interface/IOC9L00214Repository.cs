using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IOC9L00214Repository
    {
        /// <summary>
        /// お客様詳細画面 作業状況取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        OC9L00214DTO GetCustomerDetailsWorkStatus(string cdKaisya, string cdTenpo, decimal cdRtt);

    }
}
