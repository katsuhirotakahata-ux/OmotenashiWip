using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// SC9L10108 来店実績CSVデータを保持するモデルクラス
    /// </summary>
    public class SC9L10108CsvDataAct
    {

        /// <summary>
        /// 検知時間
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime DtKenti { get; set; }

        /// <summary>
        /// 退店時間
        /// </summary>
        [Column("DT_TAITEN")]
        public DateTime? DtTaiten { get; set; }

        /// <summary>
        /// お客様名漢字（名義人）
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// お客様名カナ姓名（名義人）
        /// </summary>
        [Column("KN_MEIGI")]
        public string KnMeigi { get; set; }

        /// <summary>
        /// 使用者名漢字
        /// </summary>
        [Column("KJ_SIYOM")]
        public string KjSiyom { get; set; }

        /// <summary>
        /// 使用者カナ姓名
        /// </summary>
        [Column("KN_SIYO")]
        public string KnSiyo { get; set; }

        /// <summary>
        /// 来店者数
        /// </summary>
        [Column("CNT_CSTMR")]
        public int CntCstmr { get; set; }

        /// <summary>
        /// 新車来店組数
        /// </summary>
        [Column("CNT_NEGOTIATION")]
        public int CntNegotiation { get; set; }

        /// <summary>
        /// 新規来店組数
        /// </summary>
        [Column("CNT_FIRST_COMSTORE")]
        public int CntFirstNegotiation { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 陸支
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 業態
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// NO
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 購入店鋪
        /// </summary>
        [Column("MJ_KONYUTENPO")]
        public string MjKonyutenpo { get; set; }

        /// <summary>
        /// 担当スタッフ店鋪
        /// </summary>
        [Column("KJ_TENTANMS")]
        public string KjTentanms { get; set; }

        /// <summary>
        /// 移管元販売店コード
        /// </summary>
        [Column("CD_IKANMHAN")]
        public string CdIkanmhan { get; set; }

        /// <summary>
        /// 移管先販売店コード
        /// </summary>
        [Column("CD_IKANSHAN")]
        public string CdIkanshan { get; set; }

        /// <summary>
        /// 移管先店鋪コード
        /// </summary>
        [Column("CD_IKANSTEN")]
        public string CdIkansten { get; set; }

        /// <summary>
        /// 新中区分
        /// </summary>
        [Column("KB_SINCYU")]
        public string KbSincyu { get; set; }

        /// <summary>
        /// CPO区分
        /// </summary>
        [Column("KB_CPO")]
        public string KbCpo { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_MOKUP")]
        public string MjMokup { get; set; }

        /// <summary>
        /// 担当ＳＣ
        /// </summary>
        [Column("KJ_TANSCMEI")]
        public string KjTanscmei { get; set; }

        /// <summary>
        /// 担当ＴＳ
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjMeka { get; set; }

        /// <summary>
        /// ご用命選択
        /// </summary>
        [Column("GOYOMEI_SELECT")]
        public string GoyomeiSelect { get; set; }

        /// <summary>
        /// ご用命フリー
        /// </summary>
        [Column("GOYOMEI_FREE")]
        public string GoyomeiFree { get; set; }

        /// <summary>
        /// メモ選択
        /// </summary>
        [Column("MEMO_SELECT")]
        public string MemoSelect { get; set; }

        /// <summary>
        /// メモフリー
        /// </summary>
        [Column("MEMO_FREE")]
        public string MemoFree { get; set; }

        /// <summary>
        /// 留意事項選択
        /// </summary>
        [Column("RYUI_SELECT")]
        public string RyuiSelect { get; set; }

        /// <summary>
        /// 留意事項フリー
        /// </summary>
        [Column("RYUI_FREE")]
        public string RyuiFree { get; set; }

        /// <summary>
        /// 呈茶実績
        /// </summary>
        [Column("MJ_DRINKACT")]
        public string MjDrinkact { get; set; }

        /// <summary>
        /// 特記事項１
        /// </summary>
        [Column("KJ_KYAYOBI1")]
        public string KjKyayobi1 { get; set; }

        /// <summary>
        /// 特記事項２
        /// </summary>
        [Column("KJ_KYAYOBI2")]
        public string KjKyayobi2 { get; set; }

        /// <summary>
        /// 代車
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 代車陸支
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string KjDrikusim { get; set; }

        /// <summary>
        /// 代車車種
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string KbDnosyasyu { get; set; }

        /// <summary>
        /// 代車業態
        /// </summary>
        [Column("CD_DNOGYOTAID")]
        public string CdDnogyotaid { get; set; }

        /// <summary>
        /// 代車NO
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NoDnoseiri { get; set; }

        /// <summary>
        /// 陸支コード
        /// </summary>
        [Column("CD_NORIKUSI")]
        public string CdNorikusi { get; set; }

        /// <summary>
        /// お客様コード（基幹）
        /// </summary>
        [Column("CD_DCSTMR")]
        public string CdDcstmr { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public string CdYoyaku { get; set; }

        /// <summary>
        /// 誕生日
        /// </summary>
        [Column("DD_SEINEN")]
        public string DdSeinen { get; set; }

        /// <summary>
        /// 重要メモ
        /// </summary>
        [Column("MJ_ZYUYOMEM")]
        public string MjZyuyomem { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("CD_UKEST")]
        public string CdUkest { get; set; }

        /// <summary>
        /// 車種区分
        /// </summary>
        [Column("KB_SYASYU")]
        public string KbSyasyu { get; set; }

        /// <summary>
        /// 初度登録日
        /// </summary>
        [Column("DT_SHODO")]
        public DateTime DtShodo { get; set; }

        /// <summary>
        /// お出迎え応答日時
        /// </summary>
        [Column("DT_WEL")]
        public DateTime DtWel { get; set; }

        /// <summary>
        /// お出迎えスタッフコード
        /// </summary>
        [Column("CD_WELST")]
        public string CdWelst { get; set; }

        /// <summary>
        /// お出迎えスタッフ名称
        /// </summary>
        [Column("MJ_WELST")]
        public string MjWelst { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string DdSgyoed { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string TmSgyoed { get; set; }

        /// <summary>
        /// 前回来店日時
        /// </summary>
        [Column("DT_ZRAITEN")]
        public DateTime DtZraiten { get; set; }

        /// <summary>
        /// 外出戻り日時
        /// </summary>
        [Column("DT_GMODORI")]
        public DateTime DtGmodori { get; set; }

        /// <summary>
        /// 未来来店予定日
        /// </summary>
        [Column("DD_MIRAIYOTEI")]
        public string DdMiraiyotei { get; set; }

        /// <summary>
        /// 未来来店予定時間
        /// </summary>
        [Column("TM_MIRAIYOTEI")]
        public string TmMiraiyotei { get; set; }

        /// <summary>
        /// 未来来店予定目的
        /// </summary>
        [Column("MJ_MIRAIYOTEI")]
        public string MjMiraiyotei { get; set; }

        /// <summary>
        /// 性別
        /// </summary>
        [Column("KB_SEX")]
        public string KbSex { get; set; }

        /// <summary>
        /// LTCフラグ
        /// </summary>
        [Column("KB_LTC")]
        public string KbLtc { get; set; }

        /// <summary>
        /// 車両識別区分
        /// </summary>
        [Column("KB_SYRYSKBT")]
        public string KbSyryskbt { get; set; }
    }
}
