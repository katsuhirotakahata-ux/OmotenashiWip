using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細の留意事項リストを扱うクラス
    /// </summary>
    public class CustomerDetailsCautionListModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsCautionListModel()
        {
            CautionList = new List<CustomerDetailsCautionModel>();
        }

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
        /// 重要メモ
        /// </summary>
        [JsonProperty(PropertyName = "zyuyoMemo")]
        public string MjZyuyoMem { get; set; }

        /// <summary>
        /// SMBメモ
        /// </summary>
        [JsonProperty(PropertyName = "smbMemo")]
        public string MjSmbMem { get; set; }

        /// <summary>
        /// 留意事項リスト
        /// </summary>
        [JsonProperty(PropertyName = "cautionList")]
        public List<CustomerDetailsCautionModel> CautionList { get; set; }
    }
}
