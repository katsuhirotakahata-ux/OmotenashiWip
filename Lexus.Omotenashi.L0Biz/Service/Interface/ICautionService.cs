using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ICautionService
    {
        CautionListModel LoadCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, int editMode);
        string CommitCautionList(CautionListModel modelList);
    }
}
