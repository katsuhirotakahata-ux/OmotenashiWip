using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IOC9L00214Service
    {
        /// <summary>
        /// 作業状況を取得
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        OC9L00214Model GetWorkStatus(string CdKaisya, string CdTenpo, decimal rtt);

    }
}
