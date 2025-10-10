using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 通知履歴DTO
    /// </summary>
    public class SC9L09914DTO
    {
        /// <summary>
        /// 送信年月日
        /// </summary>
        [Column("DD_TUTI")]
        public string DdTuti { get; set; }

        /// <summary>
        /// 送信時間
        /// </summary>
        [Column("TM_TUTI")]
        public string TmTuti { get; set; }

        /// <summary>
        /// 通知内容
        /// </summary>
        [Column("MJ_TUTI")]
        public string MjTuti { get; set; }
    }
}
