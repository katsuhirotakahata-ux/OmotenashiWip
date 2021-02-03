using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class BatchTargetTenpoDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// プログラムID
        /// </summary>
        [Column("CD_PROGRAM")]
        public string cdProgram { get; set; }

        /// <summary>
        /// 有効フラグ
        /// </summary>
        [Column("KB_ENABLE")]
        public string kbEnable { get; set; }

    }
}
