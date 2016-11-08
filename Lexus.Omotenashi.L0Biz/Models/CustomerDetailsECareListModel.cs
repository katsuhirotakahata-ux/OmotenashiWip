using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細のeケア情報リストを扱うクラス
    /// </summary>
    public class CustomerDetailsECareListModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsECareListModel()
        {
            ECareList = new List<CustomerDetailsECareModel>();
        }

        /// <summary>
        /// 会社コード
        /// </summary>
        [JsonProperty(PropertyName = "kaisyaCd")]
        public string CdKaisya { get; set; }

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
        /// eケア情報リスト
        /// </summary>
        [JsonProperty(PropertyName = "eCareList")]
        public List<CustomerDetailsECareModel> ECareList { get; set; }
    }
}
