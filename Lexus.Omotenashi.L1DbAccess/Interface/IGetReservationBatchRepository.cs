using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface IGetReservationBatchRepository
    {
        List<GetReservationBatchDTO> GetReservationBatch(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lastupdates, string sqlConnection);

        List<CodeKubunDTO> GetCodeKubunListDB(string cdKaisya, string idList);
    }
}
