
namespace Lexus.Omotenashi.L0Biz.Models
{
    public class IncomeInfo
    {
        /// <summary>
        /// 使用フラグ
        /// </summary>
        public string MjSiyo { get; set; }

        /// <summary>
        /// チャイム
        /// </summary>
        public string Chime { get; set; }

        /// <summary>
        /// LTCチャイム
        /// </summary>
        public string LtcChime { get; set; }

        /// <summary>
        /// 読み上げ音声テキスト
        /// </summary>
        public string NoticeText { get; set; }
    }
}
