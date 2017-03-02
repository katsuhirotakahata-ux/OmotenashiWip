using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客情報更新通知データモデル
    /// </summary>
    public class UpdateCustomerModel
    {
        /// <summary>
        /// チップ番号
        /// </summary>
        public decimal ChipNo { get; set; }
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string TAreaCd { get; set; }
        /// <summary>
        /// テーブルNo
        /// </summary>
        public string TableNo { get; set; }
        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CustomerId { get; set; }
        /// <summary>
        /// 削除フラグ
        /// </summary>
        public string KbDelete { get; set; }
        /// <summary>
        /// 退店日
        /// </summary>
        public DateTime? DdTaiten { get; set; }
    }
}
