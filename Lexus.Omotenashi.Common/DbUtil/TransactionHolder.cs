using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;

namespace Lexus.Omotenashi.Common.DbUtil
{
    public class TransactionHolder
    {
        public DbTransaction Transaction { get; set; }
    }
}
