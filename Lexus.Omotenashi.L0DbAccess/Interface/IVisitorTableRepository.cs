using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVisitorTableRepository
    {
        int UpdateVisitorTable(string kaisyaCd, string tenpoCd, int RttCd, int ChipNo, string TAreaCd, string TableNo);
    }
}
