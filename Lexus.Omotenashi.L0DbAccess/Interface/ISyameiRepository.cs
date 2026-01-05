using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ISyameiRepository
    {
        DataTable GetSyamei(string kaisyaCd, bool isLexus);
        TBV0201MDTO GetKyotuTenpoDb(string kaisyaCd, string tenpoCd, string cdHanbaiten);
    }
}
