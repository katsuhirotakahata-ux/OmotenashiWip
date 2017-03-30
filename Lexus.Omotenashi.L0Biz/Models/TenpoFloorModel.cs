
namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 店内フロア情報リスト
    /// </summary>
    public class TenpoFloorModel
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        public string TFloorCd { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string TAreaCd { get; set; }

        /// <summary>
        /// 店内エリア名(PCモニタ)
        /// </summary>
        public string TAreaMj { get; set; }

        /// <summary>
        /// 選択状態
        /// </summary>
        public string Selected { get; set; }
    }
}
