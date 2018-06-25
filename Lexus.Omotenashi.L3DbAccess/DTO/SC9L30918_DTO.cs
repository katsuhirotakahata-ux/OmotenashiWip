using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    public class SC9L30918_DTO
    {
        /// <summary>
        /// RFIDタグ情報
        /// </summary>
        [Column("MJ_TAGINFO")]
        public string mj_TagInfo { get; set; }
    }
}
