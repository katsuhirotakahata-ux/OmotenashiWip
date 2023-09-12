using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 店内エリア情報を保持するデータクラス
    /// </summary>
    public class BoothInfoDTO
    {
        /// <summary>
        /// 店内エリア名（AppleWatch）
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string MjTanamea { get; set; }
    }
}