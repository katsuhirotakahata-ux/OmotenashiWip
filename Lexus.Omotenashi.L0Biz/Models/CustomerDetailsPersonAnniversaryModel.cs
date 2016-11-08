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
        [JsonProperty(PropertyName = "seiMei")]
        public string KjSeiMei { get; set; }

        /// <summary>
        /// 続柄コード
        /// </summary>
        [JsonProperty(PropertyName = "zokugaraCd")]
        public string CdZokugara { get; set; }

        /// <summary>
        /// 記念日名
        /// </summary>
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 記念日（8桁の文字: yyyyMMdd）
        /// </summary>
        [JsonProperty(PropertyName = "date")]
        public string Date { get; set; }
    }
}
