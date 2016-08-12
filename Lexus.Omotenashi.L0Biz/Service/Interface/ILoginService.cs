using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ILoginService
    {
        LoginDTO Authenticate(string userId, string password);
        LoginDTO GetUserInfo(string userId);
    }
}
