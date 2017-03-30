using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGoyomeiRepository
    {
        List<GoyomeiDTO> GetGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, int dispMode);
        void CreateGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue);
        void UpdateGoyomeiList(decimal cdRtuke, string cdStatus, decimal cdGymelist);
        void MergeOtherGoyomei(decimal cdYoyaku, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue);
    }
}
