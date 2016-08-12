using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IDummyLoginRepository
    {
        DataTable Authenticate(string syainCd, string dealerCd, string password);
        DataTable GetUserInfo(string syainCd, string dealerCd);
    }
}
