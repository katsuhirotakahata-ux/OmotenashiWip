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

        /// <summary>
        /// バッチで作成した予約を取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Smbyoyaku">SMB予約ID</param>
        /// <returns>予約情報</returns>
        Lexus.Omotenashi.L1DbAccess.DTO.ReservationDTO GetYoyaku(string CD_Kaisya, string CD_Tenpo, string CD_Smbyoyaku);
        string GetYoyakuId(string CD_Kaisya, string CD_Tenpo, string CD_Smbyoyaku);
        string GetWalkInServiceId(string CD_Kaisya, string CD_Tenpo, string CD_Cstmr, string CD_Vcl);
    }
}
