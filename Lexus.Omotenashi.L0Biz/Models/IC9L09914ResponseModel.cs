using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// ふりわけくんデータ取得API
    /// </summary>
    public class IC9L09914ResponseModel
    {
        /// <summary>
        /// ステータスコード
        /// </summary>
        [JsonProperty("Status Code")]
        public int StatusCode { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        [JsonProperty("Body")]
        public string Data { get; set; }
    }
}
