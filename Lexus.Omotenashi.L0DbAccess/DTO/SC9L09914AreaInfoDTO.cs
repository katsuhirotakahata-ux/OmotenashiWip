
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class SC9L09914AreaInfoDTO
    {
        /// <summary>
        /// テーブル名称
        /// </summary>
        [Column("MJ_TABLENO")]
        public string MjTableNo { get; set; }

        /// <summary>
        /// 店内エリア名(AppleWatch)
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string MjTanamea { get; set; }
    }
}
