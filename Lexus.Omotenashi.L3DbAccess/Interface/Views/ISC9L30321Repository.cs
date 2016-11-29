using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30321Repository
    {
        Lexus.Omotenashi.L3DbAccess.Repository.Views.SC9L30321Repository.StaffSchedule GetStaffSchedule(string cdKaisya, string cdTenpo, string cdSyain, int seqNo);
        int RegistStaffSchedule(string cdKaisya, string cdTenpo, string cdSyain, string dst, string category, DateTime startDate, DateTime endDate);
    }
}
