using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class RaitenmoketekiData
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("MJ_MOKUTEKI")]
        public string MjMoku { get; set; }

        /// <summary>
        /// 目的登録プログラムID
        /// </summary>
        [Column("CD_PGM")]
        public string CdPgm { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        [Column("MJ_SIYO")]
        public string MjSiyo { get; set; }
    }
}
