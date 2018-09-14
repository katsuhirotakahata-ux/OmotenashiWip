using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// システムURL取得マスタDTO
    /// </summary>
    public class SystemUrlMasterDTO
    {
        /// <summary>
        /// URL区分
        /// </summary>
        [Column("KB_URL")]
        public string KbUrl { get; set; }

        /// <summary>
        /// システムURL
        /// </summary>
        [Column("MJ_URL")]
        public string MjUrl { get; set; }
    }
}
