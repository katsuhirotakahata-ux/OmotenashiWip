using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IOC9L00213Repository
    {
        List<OC9L00213DTO> GetOC9L00213(string kaisyaCd, string tenpoCd, decimal rttCd);

        int UpdateOC9L00213(List<OC9L00213DTO> list);

        DataTable GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd);
    }
}
