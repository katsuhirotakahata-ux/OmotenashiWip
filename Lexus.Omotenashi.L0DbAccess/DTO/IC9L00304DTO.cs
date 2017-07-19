using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class IC9L00304DTO
    {
        /// <summary>
        /// 工程コード
        /// </summary>
        [Column("CD_PROCESS")]
        public string CdProcess { get; set; }

        /// <summary>
        /// 工程名称
        /// </summary>
        [Column("MJ_PROCESS")]
        public string MjProcess { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public string NoDispodr { get; set; }

        /// <summary>
        /// 通知フラグ
        /// </summary>
        [Column("KB_NOTICE")]
        public string KbNotice { get; set; }
    }
}
