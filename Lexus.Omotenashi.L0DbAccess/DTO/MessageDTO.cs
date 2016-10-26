using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class MessageDTO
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
        public string CdTenpo {get; set;}

        /// <summary>
        /// メッセージID
        /// </summary>
        [Column("CD_MESSAGE")]
        public string CdMessage {get; set;}

        /// <summary>
        /// メッセージ本文
        /// </summary>
        [Column("MJ_MESSAGE")]
        public string MjMessage { get; set; }
    }
}
