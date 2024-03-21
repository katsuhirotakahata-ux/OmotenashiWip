using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 重要メモDTO
    /// </summary>
    public class ZyuyoMemoDTO
    {
        /// <summary>
        /// 重要メモID
        /// </summary>
        [Column("CD_ZYUYOMEM")]
        public decimal CdZyuyoMem { get; set; }

        /// <summary>
        /// 重要メモ内容
        /// </summary>
        [Column("MJ_ZYUYOMEM")]
        public string MjZyuyoMem { get; set; }

        /// <summary>
        /// 重要メモ登録年月日
        /// </summary>
        [Column("DD_JYMTKYMD")]
        public string JymtkyMd { get; set; }


    }
}
