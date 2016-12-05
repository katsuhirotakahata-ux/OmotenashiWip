using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細の記念日情報を扱うクラス
    /// </summary>
    public class CustomerDetailsPersonAnniversaryModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsPersonAnniversaryModel()
        {
        }

        /// <summary>
        /// 姓名
        /// </summary>
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 続柄名称
        /// </summary>
        [JsonProperty(PropertyName = "relation")]
        public string Relation { get; set; }

        /// <summary>
        /// 記念日名
        /// </summary>
        [JsonProperty(PropertyName = "event")]
        public string Event { get; set; }

        /// <summary>
        /// 記念日（10桁の文字: yyyy/MM/dd）
        /// </summary>
        [JsonProperty(PropertyName = "date")]
        public string Date { get; set; }
    }
}
