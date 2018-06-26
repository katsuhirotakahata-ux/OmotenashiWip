using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09903Biz.Models;

namespace Lexus.Omotenashi.BC9L09903Biz.Interface
{
    public interface IPrinterJobDeleteService
    {
        /// <summary>
        /// プリンターリストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        BC9L09903Model GetPrinter(string kaisyaCd, string tenpoCd);
    }
}
