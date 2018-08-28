using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09903.Repository.DTO;

namespace Lexus.Omotenashi.BC9L09903
{
    public interface IPrinterJobDeleteRepository
    {
        /// <summary>
        /// 対象のプリンターリスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<BC9L09903DTO> GetPrinter(string cdKaisya, string cdTenpo);
    }
}
