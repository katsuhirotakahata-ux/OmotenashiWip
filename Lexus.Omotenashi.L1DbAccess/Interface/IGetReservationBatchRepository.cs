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
        List<GetReservationBatchDTO> GetReservationBatch(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);

        TVWL010TDTO GetCustomer(string cdokyaku);

        List<TVWL011TDTO> GetVclList(string cdnorikusi, string kbnosyasyu, string cdnogyotai, string nonoseiri);

        List<CodeKubunDTO> GetCodeKubunListDB(string cdKaisya, string idList);
    }
}
