using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ICautionRepository
    {
        List<CautionDTO> GetCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr);
        void CreateCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string mjRyuui, string cdRyuui, string dtSakusei, string dtKosin, string noPriority);
        void DeleteCautionList(decimal cdRyui);
        void UpdateCautionList(string mjRyuui, decimal cdRyui, string dtKosin, string noPriority);
    }
}
