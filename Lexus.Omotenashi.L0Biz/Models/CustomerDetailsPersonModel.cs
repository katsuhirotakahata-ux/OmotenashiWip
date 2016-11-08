using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細のお客様情報を扱うクラス
    /// </summary>
    public class CustomerDetailsPersonModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsPersonModel()
        {
            Anniversaries = new List<CustomerDetailsPersonAnniversaryModel>();
            PurchaseHistories = new List<CustomerDetailsPersonPurchaseHistoryModel>();
            VisitHistories = new List<CustomerDetailsPersonVisitHistoryModel>();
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
        /// 来店通知ID
        /// </summary>
        [JsonProperty(PropertyName = "rttCd")]
        public int CdRtt { get; set; }

        /// <summary>
        /// 名義人名漢字１
        /// </summary>
        [JsonProperty(PropertyName = "meigiMei1")]
        public string KjMeigiMe1 { get; set; }

        /// <summary>
        /// 名義人名漢字２
        /// </summary>
        [JsonProperty(PropertyName = "meigiMei2")]
        public string KjMeigiMe2 { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [JsonProperty(PropertyName = "okyakuSeiKana")]
        public string KnOkyakuSe { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [JsonProperty(PropertyName = "okyakuMeiKana")]
        public string KnOkyakuMe { get; set; }

        /// <summary>
        /// お各様漢字姓
        /// </summary>
        [JsonProperty(PropertyName = "okyakuSeiKanji")]
        public string KjOkyakuSe { get; set; }

        /// <summary>
        /// お客様漢字名
        /// </summary>
        [JsonProperty(PropertyName = "okyakuMeiKanji")]
        public string KjOkyakuMe { get; set; }

        /// <summary>
        /// 購入店舗
        /// </summary>
        [JsonProperty(PropertyName = "konyuTenpo")]
        public string MjKonyuTenpo { get; set; }

        /// <summary>
        /// 担当SCコード
        /// </summary>
        [JsonProperty(PropertyName = "tantoScCd")]
        public string CdTntSc { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        [JsonProperty(PropertyName = "telNo")]
        public string NoTel { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [JsonProperty(PropertyName = "kaoImgPath")]
        public string MjSKaoImg { get; set; }

        /// <summary>
        /// 記念日
        /// </summary>
        [JsonProperty(PropertyName = "anniversaries")]
        public List<CustomerDetailsPersonAnniversaryModel> Anniversaries;

        /// <summary>
        /// 購入履歴
        /// </summary>
        [JsonProperty(PropertyName = "purchaseHistories")]
        public List<CustomerDetailsPersonPurchaseHistoryModel> PurchaseHistories;

        /// <summary>
        /// 来店履歴
        /// </summary>
        [JsonProperty(PropertyName = "visitHistories")]
        public List<CustomerDetailsPersonVisitHistoryModel> VisitHistories;
    }
}
