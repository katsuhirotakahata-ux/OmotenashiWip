using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IIC9L00306Repository
    {
        string GetWashFunc(string kaisyaCd, string tenpoCd);
    }
}
