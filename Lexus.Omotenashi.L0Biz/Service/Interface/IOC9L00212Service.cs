using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IOC9L00212Service
    {
        OC9L00212Model Load(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd,
            string mokutekiName, string MatiGaisyutuKbn, string ModoriDate, string ModoriTime);

        void Commit(OC9L00212Model model);
    }
}
