

using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class SC9L09914AreaDataDTO
    {
        /// <summary>
        /// 店内エリア名(AppleWatch)
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string MjTanamea { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string KbTarea { get; set; }
    }
}
