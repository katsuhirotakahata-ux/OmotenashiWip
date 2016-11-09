using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IOC9L00212Repository
    {
        OC9L00212DTO GetOC9L00212(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd);

        int UpdateOC9L00212(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd, string mokutekiMj, string matiazukariKb, string modoriDd, string modoriTm, string sntagymeMj);
    }
}
