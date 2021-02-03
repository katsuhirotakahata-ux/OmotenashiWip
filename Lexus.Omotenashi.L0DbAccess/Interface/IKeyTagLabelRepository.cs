using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IKeyTagLabelRepository
    {
        KeyTagDTO GetKagiTag(decimal rttCd);

        string GetPrinterName(string kaisyaCd, string tempoCd, string gateCameraCd);
    }
}
