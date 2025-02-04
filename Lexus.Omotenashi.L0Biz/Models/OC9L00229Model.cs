using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 詳細画面共通ヘッダモデル
    /// </summary>
    public class OC9L00229Model : BaseModel
    {
        /// <summary>
        /// お客様カナ（名義人）
        /// </summary>
        public string KnOkyakuMeigi { get; set; }

        /// <summary>
        /// お客さま名漢字（名義人）
        /// </summary>
        public string KjOkyakuMeigi { get; set; }

        /// <summary>
        /// お客様カナ（使用人）
        /// </summary>
        public string KnOkyakuSiyo { get; set; }

        /// <summary>
        /// お客さま名漢字（使用人）
        /// </summary>
        public string KjOkyakuSiyo { get; set; }

        /// <summary>
        /// 顧客予備区分値
        /// </summary>
        public string KjKyayobi { get; set; }

        /// <summary>
        /// 属性
        /// </summary>
        public string KjZokusei { get; set; }

        /// <summary>
        /// 担当営業
        /// </summary>
        public string KjStaff { get; set; }

        /// <summary>
        /// 担当店
        /// </summary>
        public string KjTantoTenpo { get; set; }

        /// <summary>
        /// 陸支名称
        /// </summary>
        public string KjRikusim { get; set; }

        /// <summary>
        /// 車種区分
        /// </summary>
        public string KbNosyashu { get; set; }

        /// <summary>
        /// 業態コード（表示）
        /// </summary>
        public string CdNogyotaid { get; set; }
        /// <summary>
        /// 整理番号
        /// </summary>
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        public string MjSyasyu { get; set; }
 
        /// <summary>
        /// カラー名称
        /// </summary>
        public string MjColor { get; set; }

        /// <summary>
        /// 前回来店日(YYYY/MM/DD)
        /// </summary>
        public string Zenkairaitenbi { get; set; }

        /// <summary>
        /// 前回来店目的
        /// </summary>
        public string Zenkairaitenmokuteki { get; set; }

        /// <summary>
        /// キャンペーン
        /// </summary>
        public string Campaign { get; set; }

        /// <summary>
        /// eケア有無フラグ
        /// </summary>
        public string FgEkea { get; set; }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        public string FgTanjyobi { get; set; }

        /// <summary>
        /// 代車フラグ
        /// </summary>
        public string FgDaisya { get; set; }

        /// <summary>
        /// ご用命フラグ
        /// </summary>
        public string FgGoyomei { get; set; }

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        public string FgRyuui { get; set; }

        /// <summary>
        /// 申し送りフラグ
        /// </summary>
        public string FgMoushiokuri { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 誕生日リスト
        /// </summary>
        public string BirthdayList { get; set; }

        /// <summary>
        /// 誕生日本人
        /// </summary>
        public string Birthday { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 名前変更可能フラグ
        /// </summary>
        public string NameChangeFlg { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// お客さま名漢字（デフォルト）
        /// </summary>
        public string KjOkyakuDefault { get; set; }

        /// <summary>
        /// LTCフラグ
        /// </summary>
        public string KbLtc { get; set; }

        /// <summary>
        /// 車両画像ファイル名
        /// </summary>
        //[Column("MJ_VCLPICNM")]
        public string MjVclpicnm { get; set; }
    }

}
