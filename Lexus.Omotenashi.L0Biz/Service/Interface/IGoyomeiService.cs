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
        List<GoyomeiModel> LoadGoyomeiList(string cdYoyaku, string cdRtuke, string cdCstmr, string cdVcl);
        string CommitGoyomeiList(string cdCstmr, string cdVcl, List<GoyomeiModel> modelList, string cdYoyaku = null);
    }
}
