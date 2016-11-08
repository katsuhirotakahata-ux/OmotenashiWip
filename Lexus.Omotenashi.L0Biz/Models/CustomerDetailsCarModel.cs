using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細の車両情報を扱うクラス
    /// </summary>
    public class CustomerDetailsCarModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsCarModel()
        {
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
        /// 登録ＮＯ陸支コード
        /// </summary>
        [JsonProperty(PropertyName = "rikusiCd")]
        public string CdNoRikusi { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [JsonProperty(PropertyName = "rikusiMei")]
        public string KjRikusiM { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [JsonProperty(PropertyName = "syasyuKubun")]
        public string KbNoSyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        [JsonProperty(PropertyName = "syasyuKubun")]
        public string CdNoGyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [JsonProperty(PropertyName = "syasyuKubunDisplay")]
        public string CdNoGyotaiD { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [JsonProperty(PropertyName = "syamei")]
        public string MjSyamei { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [JsonProperty(PropertyName = "color")]
        public string MjColor { get; set; }
    }
}
