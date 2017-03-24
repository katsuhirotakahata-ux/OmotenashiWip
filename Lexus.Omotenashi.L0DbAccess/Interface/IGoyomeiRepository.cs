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
        List<GoyomeiDTO> GetGoyomeiList(string cdYoyaku, string cdRtuke, string cdCstmr, string cdVcl);
        void CreateGoyomeiList(string cdYoyaku, string cdRtuke, string cdCstmr, string cdVcl, string cdGoyomei, string mjValue);
        void UpdateGoyomeiList(string cdRtuke, string cdStatus, string cdGymelist);
    }
}
