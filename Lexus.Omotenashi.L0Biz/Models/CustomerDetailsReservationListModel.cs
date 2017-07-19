using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客明細の予約情報リストを扱うクラス
    /// </summary>
    public class CustomerDetailsReservationListModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsReservationListModel()
        {
            MokutekiList = new List<CustomerDetailsReservationMokutekiModel>();
            ReserveList = new List<CustomerDetailsReservationModel>();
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
        /// 予約ID
        /// </summary>
        [JsonProperty(PropertyName = "yoyakuId")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [JsonProperty(PropertyName = "rttCd")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 予約時間入力表示間隔
        /// </summary>
        [JsonProperty(PropertyName = "timeInterval")]
        public int TimeInterval { get; set; }

        /// <summary>
        /// 来店目的リスト
        /// </summary>
        [JsonProperty(PropertyName = "mokutekiList")]
        public List<CustomerDetailsReservationMokutekiModel> MokutekiList;

        /// <summary>
        /// 予約リスト
        /// </summary>
        [JsonProperty(PropertyName = "reserveList")]
        public List<CustomerDetailsReservationModel> ReserveList;
    }
}
