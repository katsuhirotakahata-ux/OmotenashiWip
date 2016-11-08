using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細の留意事項を扱うクラス
    /// </summary>
    public class CustomerDetailsCautionModel
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [JsonProperty(PropertyName = "kaisyaCd")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [JsonProperty(PropertyName = "tenpoCd")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [JsonProperty(PropertyName = "vclCd")]
        public int CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "cstmrCd")]
        public int CdCstmr { get; set; }

        /// <summary>
        /// 工程コード
        /// (1:出迎え、2:店内、3:回送、4:引渡し、5:共通)
        /// </summary>
        [JsonProperty(PropertyName = "proc")]
        public string CdKotei { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [JsonProperty(PropertyName = "content")]
        public string MjRyuui { get; set; }
    }
}
