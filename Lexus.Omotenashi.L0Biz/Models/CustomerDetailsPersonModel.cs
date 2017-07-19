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
            Holder = new CustomerDetailsPersonInfoModel();
            User = new CustomerDetailsPersonInfoModel();
            StaffList = new List<CustomerDetailsPersonStaffModel>();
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
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [JsonProperty(PropertyName = "rttCd")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [JsonProperty(PropertyName = "yoyakuDate")]
        public DateTime DtYoyaku;

        /// <summary>
        /// 名義人
        /// </summary>
        [JsonProperty(PropertyName = "holder")]
        public CustomerDetailsPersonInfoModel Holder { get; set; }

        /// <summary>
        /// 利用者
        /// </summary>
        [JsonProperty(PropertyName = "user")]
        public CustomerDetailsPersonInfoModel User { get; set; }

        /// <summary>
        /// 販売店舗名
        /// </summary>
        [JsonProperty(PropertyName = "storeName")]
        public string KjHanTenpoMei { get; set; }

        /// <summary>
        /// Webから参照可能な顔画像パス
        /// </summary>
        [JsonProperty(PropertyName = "kaoImgPath")]
        public string KaoImgPath { get; set; }

        /// <summary>
        /// 担当サービス
        /// </summary>
        [JsonProperty(PropertyName = "service")]
        public string Service { get; set; }

        /// <summary>
        /// 担当者
        /// </summary>
        [JsonProperty(PropertyName = "staff")]
        public CustomerDetailsPersonStaffModel Staff;

        /// <summary>
        /// 担当者リスト
        /// </summary>
        [JsonProperty(PropertyName = "staffList")]
        public List<CustomerDetailsPersonStaffModel> StaffList;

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
