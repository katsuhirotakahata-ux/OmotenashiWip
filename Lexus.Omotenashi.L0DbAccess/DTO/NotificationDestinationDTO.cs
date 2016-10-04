using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class NotificationDestinationDTO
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
        /// 通知コード
        /// </summary>
        [Column("CD_TUTI")]
        public string CdTuti { get; set; }

        /// <summary>
        /// プログラムID
        /// </summary>
        [Column("CD_PROGRAM")]
        public string CdProgram { get; set; }
    }
}
