using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 受付行先情報DTO
    /// </summary>
    public class TenpoFloorDTO
    {
        /// <summary>
        /// 店内フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string CdTfloor { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア名
        /// </summary>
        [Column("MJ_TANAME")]
        public string MjTaname { get; set; }

    }
}
