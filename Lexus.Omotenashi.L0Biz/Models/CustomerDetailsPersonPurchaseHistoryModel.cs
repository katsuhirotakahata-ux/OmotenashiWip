using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客明細の購入履歴を扱うクラス
    /// </summary>
    public class CustomerDetailsPersonPurchaseHistoryModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsPersonPurchaseHistoryModel()
        {
        }

        /// <summary>
        /// 購入日（8桁の文字: yyyyMMdd）
        /// </summary>
        [JsonProperty(PropertyName = "date")]
        public string Date { get; set; }

        /// <summary>
        /// 購入内容
        /// </summary>
        [JsonProperty(PropertyName = "content")]
        public string Content { get; set; }
    }
}
