using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IAtscLoginRepository
    {
        LoginDTO Authenticate(string syainCd, string kaisyaCd);
        LoginDTO GetUserInfo(string syainCd, string kaisyaCd);
    }
}
