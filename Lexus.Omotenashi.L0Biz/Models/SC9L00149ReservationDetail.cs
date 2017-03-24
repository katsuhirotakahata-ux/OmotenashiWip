using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細_予約情報詳細モデル
    /// </summary>
    public class SC9L00149ReservationDetail : BaseModel
    {
        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        public string CdUmokuteki { get; set; }

        /// <summary>
        /// 受付時来店目的名称(予約内容)
        /// </summary>
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// 項目名
        /// </summary>
        public string ColumnName { get; set; }

        /// <summary>
        /// 予約内容
        /// </summary>
        public string Content { get; set; }

    }
}