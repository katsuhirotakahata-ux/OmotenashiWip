using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ICustomerDetailsWorkStatusRepository
    {
        /// <summary>
        /// お客様詳細画面 作業状況取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        CustomerDetailsWorkStatusDTO GetCustomerDetailsWorkStatus(string cdKaisya, string cdTenpo, decimal cdRtt);

    }
}
