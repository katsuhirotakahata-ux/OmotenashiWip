using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// 駐車不可台数取得DTO
    /// </summary>
    public class SC9L30403_DTO
    {
        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdParea { get; set; }

        /// <summary>
        /// 駐車場名称
        /// </summary>
        [Column("MJ_PANAMEP")]
        public string MjPaname { get; set; }

        /// <summary>
        /// 最大駐車可能台数
        /// </summary>
        [Column("NU_CAPACITY")]
        public int NuCapacity { get; set; }

        /// <summary>
        /// 最大不可台数
        /// </summary>
        [Column("NU_DISABLE")]
        public int NuDisable { get; set; }
    }
}
