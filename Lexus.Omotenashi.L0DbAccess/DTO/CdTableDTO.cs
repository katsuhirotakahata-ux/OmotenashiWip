using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// テーブル名情報
    /// </summary>
    public class CdTableDTO
    {
        /// <summary>
        /// テーブル名
        /// </summary>
        [Column("MJ_TABLENO")]
        public string MjTableno { get; set; }
    }
}
