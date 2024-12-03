using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 予約登録・お客様を保持するデータクラス
    /// </summary>
    public class SC9L00225Detail
    {
        //結果数
        public int count { get; set; }
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }


        /// <summary>
        /// 登録ＮＯ業態コード表示用
        /// </summary>
        public string CdNogyotaid
        {
            get
            {
                return Microsoft.VisualBasic.Strings.StrConv(this.CdNogyotai != null ? CdNogyotai.Trim() : string.Empty,
                    Microsoft.VisualBasic.VbStrConv.Hiragana |
                    Microsoft.VisualBasic.VbStrConv.Wide,
                    0x411);
            }
        }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MjSyamei { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// お客様漢字名
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 使用者名
        /// </summary>
        [Column("MJ_SIYOSYA")]
        public string KjSiyosya { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        [Column("NO_TEL")]
        public string NoTel { get; set; }

        /// <summary>
        /// 店舗名
        /// </summary>
        [Column("KJ_TENPOMEI")]
        public string KjTenpomei { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        [Column("KJ_TNTSC")]
        public string KjTntsc { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("TM_YOTEI")]
        public string TmYotei { get; set; }

        /// <summary>
        /// 来店目的リスト
        /// </summary>
        [Column("MJ_MOKUP_LIST")]
        public string MjMokupList { get; set; }

        /// <summary>
        /// 予約時間(車両ID、顧客IDで紐づけ)
        /// </summary>
        [Column("TM_YOTEI_ID")]
        public string TmYoteiId { get; set; }

        /// <summary>
        /// 来店目的リスト(車両ID、顧客IDで紐づけ)
        /// </summary>
        [Column("MJ_MOKUP_LIST_ID")]
        public string MjMokupListId { get; set; }


        /// <summary>
        /// カラー名称漢字
        /// </summary>
        [Column("KJ_COLOR")]
        public string KjColor { get; set; }

        /// <summary>
        /// 車種(色)
        /// </summary>
        public string Color { get; set; }


        /// <summary>
        /// 来店予定内容
        /// </summary>
        public string YoteiCell { get; set; }


        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        [Column("CD_DCSTMR")]
        public string CdDcstmr { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal? CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal? CdVcl { get; set; }

        //担当SC
        [Column("CD_STAFF")]
        public string CdStaff { get; set; }
        /// <summary>
        /// 表示用のお客様名名称を取得
        /// </summary>
        /// <returns></returns>
        public string GetCustNameForDisplay()
        {
            // お客様漢字名が存在する場合
            if (!string.IsNullOrWhiteSpace(KjOkyakum))
            {
                return KjOkyakum;
            }

            // お客様カナ姓名ともに存在する場合
            if (!string.IsNullOrWhiteSpace(KnOkyakuse) && !string.IsNullOrWhiteSpace(KnOkyakume))
            {
                return KnOkyakuse + " " + KnOkyakume;
            }

            // お客様カナ姓のみ存在する場合
            if (!string.IsNullOrWhiteSpace(KnOkyakuse) && string.IsNullOrWhiteSpace(KnOkyakume))
            {
                return KnOkyakuse;
            }

            return KnOkyakume;
        }
    }
}
