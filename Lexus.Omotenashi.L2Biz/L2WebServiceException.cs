using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz
{
    /// <summary>
    /// L2WebServiceException
    /// </summary>
    public class L2WebServiceException : Exception
    {
        public L2WebServiceException() { }

        public L2WebServiceException(string message) : base(message) { }

        public L2WebServiceException(string message, Exception inner) : base(message) { }
    }
}
