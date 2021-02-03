using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09909DBAccess.DTO;

namespace Lexus.Omotenashi.BC9L09909DBAccess.Interface
{
    public interface IBC9L09909Repository
    {
        /// <summary>
        /// TVWL041Tを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        BC9L09909TVWL041TDTO SelectTVWL041T(string cdKaisya, string dtOnlnEd);
    }
}
