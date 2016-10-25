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
        /// 名義人顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "holderCstmrCd")]
        public decimal HolderCdCstmr { get; set; }

        /// <summary>
        /// 名義人基幹顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "holderDcstmrCd")]
        public string HolderCdDcstmr { get; set; }

        /// <summary>
        /// 名義人カナ姓
        /// </summary>
        [JsonProperty(PropertyName = "holderSeiKana")]
        public string HolderKnOkyakuSe { get; set; }

        /// <summary>
        /// 名義人カナ名
        /// </summary>
        [JsonProperty(PropertyName = "holderMeiKana")]
        public string HolderKnOkyakuMe { get; set; }

        /// <summary>
        /// 名義人名漢字
        /// </summary>
        [JsonProperty(PropertyName = "holderName")]
        public string HolderKjOkyakuM { get; set; }

        /// <summary>
        /// 利用者顧客ID
        /// </summary>
        [JsonProperty(PropertyName = "userCstmrCd")]
        public decimal UserCdCstmr { get; set; }

        /// <summary>
        /// 利用者カナ姓
        /// </summary>
        [JsonProperty(PropertyName = "userSeiKana")]
        public string UserKnOkyakuSe { get; set; }

        /// <summary>
        /// 利用者カナ名
        /// </summary>
        [JsonProperty(PropertyName = "userMeiKana")]
        public string UserKnOkyakuMe { get; set; }

        /// <summary>
        /// 利用者名漢字
        /// </summary>
        [JsonProperty(PropertyName = "userName")]
        public string UserKjOkyakuM { get; set; }

        /// <summary>
        /// 担当店舗コード
        /// </summary>
        [JsonProperty(PropertyName = "staffTenpoCd")]
        public string CdStaffTen { get; set; }

        /// <summary>
        /// 担当店舗名
        /// </summary>
        [JsonProperty(PropertyName = "staffTenpoName")]
        public string KjStaffTenMei { get; set; }

        /// <summary>
        /// 担当スタッフコード
        /// </summary>
        [JsonProperty(PropertyName = "staffCd")]
        public string CdStaff { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        [JsonProperty(PropertyName = "telNo")]
        public string NoTel { get; set; }

        /// <summary>
        /// 携帯電話番号
        /// </summary>
        [JsonProperty(PropertyName = "keitaiNo")]
        public string NoKeitai { get; set; }

        /// <summary>
        /// 性別
        /// </summary>
        [JsonProperty(PropertyName = "sex")]
        public string KbSex { get; set; }

        /// <summary>
        /// 顧客予備区分タイトル１
        /// </summary>
        [JsonProperty(PropertyName = "yobiTitle1")]
        public string KjKyYobiT1 { get; set; }

        /// <summary>
        /// 顧客予備区分値１
        /// </summary>
        [JsonProperty(PropertyName = "yobiValue1")]
        public string KjKyaYobi1 { get; set; }

        /// <summary>
        /// 顧客予備区分タイトル２
        /// </summary>
        [JsonProperty(PropertyName = "yobiTitle2")]
        public string KjKyYobiT2 { get; set; }

        /// <summary>
        /// 顧客予備区分値２
        /// </summary>
        [JsonProperty(PropertyName = "yobiValue2")]
        public string KjKyaYobi2 { get; set; }

        /// <summary>
        /// 顔登録ID
        /// </summary>
        [JsonProperty(PropertyName = "kaoTorokuCd")]
        public decimal CdKaotoroku { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [JsonProperty(PropertyName = "kaoImgSPath")]
        public string MjSKaoImg { get; set; }

        /// <summary>
        /// 顔画像(L)パス
        /// </summary>
        [JsonProperty(PropertyName = "kaoImgLPath")]
        public string MjLkaoImg { get; set; }

        /// <summary>
        /// Webから参照可能な顔画像パス
        /// </summary>
        [JsonProperty(PropertyName = "kaoImgPath")]
        public string KaoImgPath { get; set; }

        /// <summary>
        /// 来店者メモ
        /// </summary>
        [JsonProperty(PropertyName = "raitenMemo")]
        public string MjRtmemo { get; set; }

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
