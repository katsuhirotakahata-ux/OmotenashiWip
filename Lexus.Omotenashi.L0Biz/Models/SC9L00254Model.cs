namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L00254_座席使用リスト画面モデル
    /// </summary>
    public class SC9L00254Model
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 移動時間
        /// </summary>
        public string DtMove { get; set; }

        /// <summary>
        /// フロア名
        /// </summary>
        public string MjTfloorp { get; set; }

        /// <summary>
        /// 店内エリア名
        /// </summary>
        public string MjTaname { get; set; }

        /// <summary>
        /// テーブル名称
        /// </summary>
        public string MjTableNo { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        public string KjOkyakum { get; set; }
    }
}
