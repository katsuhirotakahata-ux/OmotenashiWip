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
        int SetUpdateTableNo(string kaisyaCd, string tenpoCd, string TAreaCd, string TableNo, int RttCd, int ChipNo);
    }
}
