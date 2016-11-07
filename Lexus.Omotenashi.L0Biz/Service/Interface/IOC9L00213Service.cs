using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IOC9L00213Service
    {
        OC9L00213Model Load(string cdKaisya, int cdVcl, int cdCstmr, int rttCd);

        void Commit(OC9L00213Model person);
    }
}
