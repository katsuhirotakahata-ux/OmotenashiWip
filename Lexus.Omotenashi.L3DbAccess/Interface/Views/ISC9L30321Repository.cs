using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30321Repository
    {
        SC9L30321_DTO.StaffSchedule GetStaffSchedule(string cdKaisya, string cdTenpo, string cdSyain, int seqNo);
    }
}
