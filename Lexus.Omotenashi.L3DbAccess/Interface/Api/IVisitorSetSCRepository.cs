using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Api
{
    public interface IVisitorSetSCRepository : IL3BaseRepository
    {
        int UpdateVisitorSC(int rttId, string outaiSc);
    }
}
