using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class InformationMarkDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 表示コード
        /// </summary>
        [Column("CD_DISPLAY")]
        public string CdDisplay { get; set; }

        /// <summary>
        /// 表示区分
        /// </summary>
        [Column("KB_DISPLAY")]
        public string KbDisplay { get; set; }
        
    }
}
