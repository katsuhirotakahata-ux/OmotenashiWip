using System;
using Lexus.Omotenashi.BC9L09909Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.BC9L09909DBAccess.DTO
{
    public class BC9L09909TVWL041TDTO
    {
        /// <summary>
        /// オンライン稼働異常フラグ
        /// </summary>
        [Column("FL_ONLN_FAIL")]
        public string FlOnlnFail { get; set; }
    }
}