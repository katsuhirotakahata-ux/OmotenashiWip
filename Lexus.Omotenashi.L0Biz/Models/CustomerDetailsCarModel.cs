using Newtonsoft.Json;
using System;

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
        /// 車両ID
        /// </summary>
        [JsonProperty(PropertyName = "vclCd")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "cstmrCd")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 利用者ID
        /// </summary>
        [JsonProperty(PropertyName = "riyousyaCd")]
        public decimal CdRiyousya { get; set; }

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
        /// 会社コード
        /// </summary>
        [JsonProperty(PropertyName = "kaisyaCd")]
        public string CdKaisya { get; set; }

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
        [JsonProperty(PropertyName = "gyoutaiCd")]
        public string CdNoGyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [JsonProperty(PropertyName = "gyoutaiDisplay")]
        public string CdNoGyotaiD { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [JsonProperty(PropertyName = "seiriNo")]
        public string NoNoSeiri { get; set; }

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

        /// <summary>
        /// 初度登録年月日
        /// </summary>
        [JsonProperty(PropertyName = "tourokuYMD")]
        public string DdSyotoro { get; set; }

        /// <summary>
        /// 販売会社
        /// </summary>
        [JsonProperty(PropertyName = "hanbaikaisyaCd")]
        public string CdHankaisy { get; set; }

        /// <summary>
        /// 販売店舗コード
        /// </summary>
        [JsonProperty(PropertyName = "hanbaitenpoCd")]
        public string CdHantenpo { get; set; }

        /// <summary>
        /// フレーム型式
        /// </summary>
        [JsonProperty(PropertyName = "frameKatasiki")]
        public string MjFrameKat { get; set; }

        /// <summary>
        /// フレームＮＯ
        /// </summary>
        [JsonProperty(PropertyName = "frameNo")]
        public string NoFrame { get; set; }

        /// <summary>
        /// データ取得先区分
        /// </summary>
        [JsonProperty(PropertyName = "syutokuKb")]
        public string KbSyutoku { get; set; }
    }
}
