using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ITransferOfRepository
    {
        List<TransferOfDTO> GetTransferOfList(string ddTutied, decimal cdYoyaku, decimal cdRtt, decimal cdRtuke);
        void CreateTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string mjValue, string kbTuti, string ddTutied, string cdMousi, decimal cdRtuke, string cdStatus, decimal cdYoyaku, decimal cdRtt, string dtSakusei, string dtKosin);
        void UpdateTransferOfList(string kbTuti, string ddTutied, decimal cdRtuke, decimal cdMsoklist, string mjValue, string dtKosin);
        void DeleteTransferOfList(decimal cdMsoklist);
        DateTime GetLeaveDate(decimal cdRtt);
        DataTable GetCdMSOKList(decimal cdYoyaku);
        void UpdateCdRtt(decimal cdRtt, List<decimal> CdMSOKLists);
        void UpdateCdYoyaku(decimal cdYoyakuOld, decimal cdYoyakuNew);
        void CopyTransferOfList(decimal cdYoyakuSource, string cdYoyakuTarget);
        DataTable GetOverlappingTransferOfList(decimal cdYoyaku);
        void DeleteOverlappingTransferOfList(List<decimal> deleteList);
    }
}
