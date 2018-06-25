using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface IGetRaitenMokutekiConversionRepository
    {
        RaitenMokutekiConversionDTO GetRaitenMokutekiConversion(string CD_Kaisya, string CD_Tenpo, string NO_SYOHIN, string CD_Teitensb, string KB_Duo);
    }
}