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
        List<GoyomeiDTO> GetGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string yoyakuDt, string yoteiTm);
        void CreateGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue, string yoyakuDt, string yoteiTm, string kbGoyomei, string cdStatus);
        void DeleteGoyomeiList(decimal cdGymelist);
        void MergeGoyomei(decimal cdYoyaku, string dtYoyaku, string tmYotei, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue, string kbGoyomei);
        void UpdateGoyomeiList(decimal cdGymelist, string yoyakuDt, string yoteiTm);
        void UpdateCdRtuke(decimal cdYoyaku, decimal cdRtuke);
    }
}
