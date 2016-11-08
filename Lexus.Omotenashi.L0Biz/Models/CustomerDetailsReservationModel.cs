using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細の予約情報を扱うクラス
    /// </summary>
    public class CustomerDetailsReservationModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsReservationModel()
        {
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
        /// 予約年月日
        /// </summary>
        [JsonProperty(PropertyName = "yoyakuDate")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [JsonProperty(PropertyName = "yoyakuId")]
        public int CdYoyaku { get; set; }

        /// <summary>
        /// 予約時刻
        /// </summary>
        [JsonProperty(PropertyName = "yoyakuTime")]
        public string TmYotei { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [JsonProperty(PropertyName = "smbYoyakuId")]
        public string CdSmbYoyaku { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [JsonProperty(PropertyName = "mokuteki")]
        public string mjMokuteki { get; set; }

        /// <summary>
        /// 活動名称
        /// </summary>
        [JsonProperty(PropertyName = "katudo")]
        public string mjKatudo { get; set; }

        /// <summary>
        /// 引渡年月日
        /// </summary>
        [JsonProperty(PropertyName = "deliveryDate")]
        public string ddHkYotei { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        [JsonProperty(PropertyName = "deliveryTime")]
        public string tmHkYotei { get; set; }
    }
}
