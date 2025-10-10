using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 車両情報DTO
    /// </summary>
    public class CarInfoDTO
    {
        /// <summary>
        /// 登録NO陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録NO車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録NO業態コード（表示）
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }
    }
}
