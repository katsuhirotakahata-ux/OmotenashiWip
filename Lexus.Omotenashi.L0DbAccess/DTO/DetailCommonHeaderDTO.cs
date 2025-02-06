using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 詳細共通ヘッダー情報
    /// </summary>
    public class DetailCommonHeaderDTO
    {
        /// <summary>
        /// 検知日時
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime DtKenti { get; set; }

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
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAID")]
        public string KbNosgyotaid { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri{ get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public Decimal CdCstmr { get; set; }

        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        [Column("CD_DCSTMR")]
        public string CdDcstmr { get; set; }

        /// <summary>
        /// お客様カナ姓（使用者）
        /// </summary>
        [Column("KN_OKYAKUSE_SIYO")]
        public string KnOkyakuseSiyo { get; set; }

        /// <summary>
        /// お客様カナ名（使用者）
        /// </summary>
        [Column("KN_OKYAKUME_SIYO")]
        public string KnOkyakumeSiyo { get; set; }

        /// <summary>
        /// お客さま名漢字（使用者）
        /// </summary>
        [Column("KJ_OKYAKUM_SIYO")]
        public string KjOkyakumSiyo { get; set; }

        /// <summary>
        /// お客様カナ姓（名義人）
        /// </summary>
        [Column("KN_OKYAKUSE_MEIGI")]
        public string KnOkyakuseMeigi { get; set; }

        /// <summary>
        /// お客様カナ名（名義人）
        /// </summary>
        [Column("KN_OKYAKUME_MEIGI")]
        public string KnOkyakumeMeigi { get; set; }

        /// <summary>
        /// お客さま名漢字（名義人）
        /// </summary>
        [Column("KJ_OKYAKUM_MEIGI")]
        public string KjOkyakumMeigi { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public Decimal CdVcl { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// eケアフラグ
        /// </summary>
        [Column("FG_EKEA")]
        public string FgEkea { get; set; }

        /// <summary>
        /// 顧客予備区分値1
        /// </summary>
        [Column("KJ_KYAYOBI1")]
        public string KjKyayobi1 { get; set; }

        /// <summary>
        /// 顧客予備区分値2
        /// </summary>
        [Column("KJ_KYAYOBI2")]
        public string KjKyayobi2 { get; set; }

        /// <summary>
        /// 担当営業
        /// </summary>
        [Column("SYAINSEIYAKU")]
        public string SyainseiYaku { get; set; }

        /// <summary>
        /// 担当店
        /// </summary>
        [Column("KJ_TENTANMS")]
        public string KjTentanms { get; set; }

        /// <summary>
        /// 受付日時(YYYY/MM/DD)
        /// </summary>
        [Column("DT_UKETSIKE")]
        public string DtUketsike { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// ToDoリストID(申し送り)
        /// </summary>
        [Column("CD_TODOID")]
        public string CdTodoid { get; set; }

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        [Column("FG_RYUUI")]
        public string FgRyuui { get; set; }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        [Column("FG_TANJYOBI")]
        public string FgTanjyobi { get; set; }

        /// <summary>
        /// 受付時その他ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MjSntagyme { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyame { get; set; }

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
        /// 属性名
        /// </summary>
        [Column("MJ_KYAKUZOKUSEI")]
        public string MjKyakuzokusei { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// 車両画像ファイル名
        /// </summary>
        [Column("MJ_VCLPICNM")]
        public string MjVclpicnm { get; set; }
    }
}
