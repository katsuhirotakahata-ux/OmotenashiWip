using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.BC9L09903.Repository.DTO
{
    /// <summary>
    /// BC9L09903DTO
    /// </summary>
    public class BC9L09903DTO
    {
        /// <summary>
        /// ゲートコード
        /// </summary>
        [Column("CD_GETO")]
        public string cdGeto { get; set; }

        /// <summary>
        /// 鍵タグ出力先
        /// </summary>
        [Column("MJ_PRINTER")]
        public string mjPrinter { get; set; }
    }
}