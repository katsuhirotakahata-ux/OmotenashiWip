using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ITransferOfService
    {
        TransferOfListModel LoadTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string ddTutied, decimal cdRtuke, int editMode);
        string CommitTransferOfList(TransferOfListModel modelList);
        string GetCdUkest(decimal cdRtt);
    }
}
