using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    public abstract class BaseDTO : CommonDTO
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public BaseDTO(string tableName,string funcId, string user)
            : base(tableName, funcId, user)
        {
        }
    }
}
