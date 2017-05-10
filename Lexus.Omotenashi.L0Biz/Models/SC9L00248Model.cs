using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// メモ情報登録・編集モデル
    /// </summary>
    public class SC9L00248Model : BaseModel
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNO
        /// </summary>
        public decimal ChipNo { get; set; }

        /// <summary>
        /// 戻りURL（クエリ付き）
        /// </summary>
        public string BackUrl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CstmrCd { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal VclCd { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 申し送りリスト
        /// </summary>
        public TransferOfListModel TransferOfList { get; set; }

    }
}