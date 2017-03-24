using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGoyomeiService
    {
        List<GoyomeiModel> LoadGoyomeiList(decimal cdYoyaku, decimal cdRtuke, decimal cdCstmr, decimal cdVcl);
        string CommitGoyomeiList(decimal cdCstmr, decimal cdVcl, List<GoyomeiModel> modelList, decimal cdYoyaku = 0);
    }
}
