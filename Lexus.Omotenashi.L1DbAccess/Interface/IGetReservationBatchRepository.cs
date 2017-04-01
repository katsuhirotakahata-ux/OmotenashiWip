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

        List<ReservationCheckTantoDTO> GetReservationModifiedTBAZ006M(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);

        List<ReservationCheckMekaDTO> GetReservationModifiedTBSA012G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);
        List<ReservationCheckMekaDTO> GetReservationModifiedTBSA011G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);

        List<ReservationDeleteCheckDTO> GetReservationDeletedTBSA001G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);

        string GetYoyakuId(string CD_Kaisya, string CD_Tenpo, string CD_Smbyoyaku);
        string GetWalkInServiceId(string CD_Kaisya, string CD_Tenpo, string CD_Cstmr, string CD_Vcl);
    }
}
