using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class CodeKubunDTO
    {
        /// <summary>
        /// 区分ID
        /// </summary>
        [Column("MJ_KUBUNID")]
        public string MjKubunid { get; set; }

        /// <summary>
        /// 区分コード
        /// </summary>
        [Column("CD_KUBUN")]
        public string CdKubun { get; set; }

        /// <summary>
        /// 区分名称
        /// </summary>
        [Column("MJ_KUBUNMEI")]
        public string MjKubunmei { get; set; }

        /// <summary>
        /// 区分内容
        /// </summary>
        [Column("MJ_KUBUNNAI")]
        public string MjKubunnai { get; set; }
    }
}
