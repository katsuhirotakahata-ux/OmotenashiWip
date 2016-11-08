using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細のeケア情報を扱うクラス
    /// </summary>
    public class CustomerDetailsECareModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsECareModel()
        {
        }

        /// <summary>
        /// WNG発生日時
        /// </summary>
        [JsonProperty(PropertyName = "date")]
        public DateTime DtWngHasei { get; set; }

        /// <summary>
        /// WNG内容
        /// </summary>
        [JsonProperty(PropertyName = "content")]
        public string MjWngNaiyo { get; set; }

        /// <summary>
        /// 詳細URL
        /// </summary>
        [JsonProperty(PropertyName = "sysUrl")]
        public string MjSysUrl { get; set; }

        /// <summary>
        /// 一覧URL
        /// </summary>
        [JsonProperty(PropertyName = "listUrl")]
        public string MjItrUrl { get; set; }
    }
}
