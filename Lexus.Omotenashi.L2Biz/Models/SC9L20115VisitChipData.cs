using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115の来店通知チップ情報を保持するクラス
    /// </summary>
    public class SC9L20115VisitChipData
    {
        #region 公開プロパティ
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime DtKenti { get; set; }

        /// <summary>
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GCAMERA")]
        public string CdGCamera { get; set; }

        /// <summary>
        /// ゲートカメラ名称
        /// </summary>
        [Column("MJ_GCAMERANM")]
        public string MjGCameranm { get; set; }

        /// <summary>
        /// 徒歩来店フラグ
        /// </summary>
        [Column("FG_TOHO")]
        public string FgToho { get; set; }

        /// <summary>
        /// 車両画像ファイル名
        /// </summary>
        [Column("MJ_VCLPICNM")]
        public string MjVclpicnm { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("CD_UKEST")]
        public string CdUkest { get; set; }

        /// <summary>
        /// お出迎えスタッフ名称
        /// </summary>
        [Column("MJ_WELST")]
        public string MjWelst { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string FgNew { get; set; }

        /// <summary>
        /// お客様名同一フラグ
        /// </summary>
        [Column("KB_ONAJI")]
        public string KbOnaji { get; set; }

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
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 使用者名カナ姓
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KnSiyosei { get; set; }

        /// <summary>
        /// 使用者名カナ名
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KnSiyomei { get; set; }

        /// <summary>
        /// 使用者名漢字
        /// </summary>
        [Column("KJ_SIYOM")]
        public string KjSiyom { get; set; }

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
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// 来店予定有フラグ
        /// </summary>
        [Column("FG_YOTEI")]
        public string FgYotei { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("KJ_MOKUTEKI")]
        public string MjMokuteki { get; set; }

        /// <summary>
        /// 来店通知来店目的名称
        /// </summary>
        [Column("MJ_RTMOKUTEKI")]
        public string MjRtmokuteki { get; set; }

        /// <summary>
        /// 活動
        /// </summary>
        [Column("MJ_KATUDO")]
        public string MjKatudo { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisha { get; set; }

        /// <summary>
        /// 担当SC名
        /// </summary>
        [Column("KJ_TANSCMEI")]
        public string KjTanscmei { get; set; }

        /// <summary>
        /// 担当SCペア名
        /// </summary>
        [Column("KJ_TANSCPMEI")]
        public string KjTanscpmei { get; set; }

        /// <summary>
        /// 担当サービス名
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjMeka { get; set; }

        /// <summary>
        /// 引渡予定日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkyotei { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkyotei { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime DtUketsike { get; set; }

        /// <summary>
        /// 受付ユーザーID
        /// </summary>
        [Column("CD_UKESYA")]
        public string CdUkesya { get; set; }

        /// <summary>
        /// 受付ユーザー名称
        /// </summary>
        [Column("KJ_UKESYA")]
        public string kjUkesya { get; set; }

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        [Column("RYUUI_FLG")]
        public string FlgRyuui { get; set; }

        /// <summary>
        /// 申し送り事項有無フラグ
        /// </summary>
        [Column("MOUSHI_FLG")]
        public string FlgMoushi { get; set; }

        /// <summary>
        /// eケア有無フラグ
        /// </summary>
        [Column("ECARE_FLG")]
        public string FlgEcare { get; set; }

        /// <summary>
        /// ご用命有無フラグ
        /// </summary>
        [Column("GOYOMEI_FLG")]
        public string FlgGoyomei { get; set; }

        /// <summary>
        /// 記念日有無フラグ
        /// </summary>
        [Column("BDAY_FLG")]
        public string FlgBday { get; set; }

        /// <summary>
        /// 代車有無フラグ
        /// </summary>
        [Column("DAISYAME_FLG")]
        public string FlgDaisya { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string CdUmokuteki { get; set; }

        /// <summary>
        /// 受付時来店目的コード(全て)
        /// </summary>
        [Column("CD_UMOKUTEKI_ALL")]
        public string CdUmokutekiAll { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string KbUmatigaisyutu { get; set; }

        /// <summary>
        /// 休憩外出フラグ（0:休憩外出でない、1:休憩外出である）
        /// </summary>
        [Column("FG_KYUKEIGAISYUTU")]
        public string FgKyukeigaisyutu { get; set; }

        /// <summary>
        /// 受付時戻り予定日
        /// </summary>
        [Column("DD_UMODORI")]
        public string DdUmodori { get; set; }

        /// <summary>
        /// 受付時戻り予定時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string TmUmodori { get; set; }

        /// <summary>
        /// 再来店フラグ
        /// </summary>
        [Column("FG_SRAITEN")]
        public string FgSraiten { get; set; }

        /// <summary>
        /// 前回来店日時
        /// </summary>
        [Column("DT_ZRAITEN")]
        public DateTime DtZraiten { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public string NoWash { get; set; }

        /// <summary>
        /// ご本人様写真Path
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoimg { get; set; }

        /// <summary>
        /// 顔紐付け件数
        /// </summary>
        [Column("NO_KYAKU")]
        public decimal NoKyaku { get; set; }

        /// <summary>
        /// 顧客予備区分1
        /// </summary>
        [Column("KJ_KYAYOBI1")]
        public string KjKyayobi1 { get; set; }

        /// <summary>
        /// 顧客予備区分2
        /// </summary>
        [Column("KJ_KYAYOBI2")]
        public string KjKyayobi2 { get; set; }
            
        /// <summary>
        /// 制御区分
        /// </summary>
        [Column("KB_CTL")]
        public string KbCtl { get; set; }

        /// <summary>
        /// Watch用担当者/社名
        /// </summary>
        [Column("MJ_WTANTO")]
        public string MjWtanto { get; set; }

        /// <summary>
        /// 店内フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string CdTFloor { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTArea { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MjSntaGyme { get; set; }

        /// <summary>
        /// 代車_陸支名称
        /// </summary>
        [Column("KJ_DRIKUSIM")]
        public string KjDRikusim { get; set; }

        /// <summary>
        /// 代車_車種区分
        /// </summary>
        [Column("KB_DNOSYASYU")]
        public string KbDNoSyasyu { get; set; }

        /// <summary>
        /// 代車_業態コード
        /// </summary>
        [Column("CD_DNOGYOTAI")]
        public string CdDNoGyotai { get; set; }

        /// <summary>
        /// 代車_業態コード(表示用)
        /// </summary>
        [Column("CD_DNOGYOTAID")]
        public string CdDNoGyotaiD { get; set; }

        /// <summary>
        /// 代車_整理番号
        /// </summary>
        [Column("NO_DNOSEIRI")]
        public string NoDNoSeiri { get; set; }

        /// <summary>
        /// 代車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 代車区分
        /// </summary>
        [Column("KB_DAISYA")]
        public string KbDaisya { get; set; }

        /// <summary>
        /// 未来来店予定日
        /// </summary>
        [Column("DD_MIRAIYOTEI")]
        public string DdMiraiYotei { get; set; }

        /// <summary>
        /// 未来来店予定時
        /// </summary>
        [Column("TM_MIRAIYOTEI")]
        public string TmMiraiYotei { get; set; }

        /// <summary>
        /// 未来来店予定目的
        /// </summary>
        [Column("MJ_MIRAIYOTEI")]
        public string MjMiraiYotei { get; set; }

        /// <summary>
        /// 出庫予定日時
        /// </summary>
        [Column("DT_SYUKOYT")]
        public DateTime? DtSyukoyt { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("KB_TOROKMOT")]
        public string KbTorokmot { get; set; }

        /// <summary>
        /// 仮フラグ
        /// </summary>
        [Column("KB_TEMP")]
        public string KbTemp { get; set; }

        /// <summary>
        /// ltcフラグ
        /// </summary>
        [Column("KB_LTC")]
        public string KbLtc { get; set; }

        /// <summary>
        /// 最新の重要メモ
        /// </summary>
        public string ZyuyoMemo { get; set; }
      
        public string KbYoyakukoho { get; set; }
        #endregion
    }
}
