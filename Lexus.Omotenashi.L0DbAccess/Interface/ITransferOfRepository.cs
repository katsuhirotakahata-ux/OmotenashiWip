using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ITransferOfRepository
    {
        List<TransferOfDTO> GetTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string ddTutied, string taitenFlg, decimal cdRtuke);
        void CreateTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string mjValue, string kbTuti, string ddTutied, string cdMousi, decimal cdRtt, string cdStatus);
        void UpdateTransferOfList(string kbTuti, string ddTutied, decimal cdRtuke, decimal cdMsoklist);
        void DeleteTransferOfList(decimal cdMsoklist);
        DateTime GetLeaveDate(decimal cdRtt);
    }
}
