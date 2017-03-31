using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary> 
    /// 来店リストViewDTO
    /// </summary> 
    public class TVW240VDTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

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
        /// 検知日時
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime DtKenti { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime DtUketsike { get; set; }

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
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GCAMERA")]
        public string CdGcamera { get; set; }

        /// <summary>
        /// 車種区分
        /// </summary>
        [Column("KB_SYASYU")]
        public string KbSyasyu { get; set; }

        /// <summary>
        /// 入出区分
        /// </summary>
        [Column("KB_INOUT")]
        public string KbInout { get; set; }

        /// <summary>
        /// 車両画像ファイル名
        /// </summary>
        [Column("MJ_VCLPICNM")]
        public string MjVclpicnm { get; set; }

        /// <summary>
        /// 通知区分
        /// </summary>
        [Column("KB_RTT")]
        public string KbRtt { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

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
        /// 顧客予備区分タイトル1
        /// </summary>
        [Column("KJ_KYYOBIT1")]
        public string KjKyyobit1 { get; set; }

        /// <summary>
        /// 顧客予備区分値1
        /// </summary>
        [Column("KJ_KYAYOBI1")]
        public string KjKyayobi1 { get; set; }

        /// <summary>
        /// 顧客予備区分タイトル2
        /// </summary>
        [Column("KJ_KYYOBIT2")]
        public string KjKyyobit2 { get; set; }

        /// <summary>
        /// 顧客予備区分値2
        /// </summary>
        [Column("KJ_KYAYOBI2")]
        public string KjKyayobi2 { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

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
        /// 初度登録日
        /// </summary>
        [Column("DT_SHODO")]
        public DateTime DtShodo { get; set; }

        /// <summary>
        /// 購入店舗名
        /// </summary>
        [Column("MJ_KONYUTENPO")]
        public string MjKonyutenpo { get; set; }

        /// <summary>
        /// 新規フラグ
        /// </summary>
        [Column("FG_NEW")]
        public string FgNew { get; set; }

        /// <summary>
        /// 来店予定有フラグ
        /// </summary>
        [Column("FG_YOTEI")]
        public string FgYotei { get; set; }

        /// <summary>
        /// 徒歩来店フラグ
        /// </summary>
        [Column("FG_TOHO")]
        public string FgToho { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("TM_YOTEI")]
        public string TmYotei { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        [Column("MJ_DAISYAME")]
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 当日メカ
        /// </summary>
        [Column("KJ_MEKA")]
        public string KjMeka { get; set; }

        /// <summary>
        /// 引渡年月日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHkyotei { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkyotei { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// 通知用来店目的名称(PCモニタ)
        /// </summary>
        [Column("MJ_MOKUP")]
        public string MjMokup { get; set; }

        /// <summary>
        /// 複数予約フラグ
        /// </summary>
        [Column("FG_YOYAKU")]
        public string FgYoyaku { get; set; }

        /// <summary>
        /// 来店通知来店目的名称
        /// </summary>
        [Column("MJ_RTMOKUTEKI")]
        public string MjRtmokuteki { get; set; }

        /// <summary>
        /// ToDoリストID
        /// </summary>
        [Column("CD_TODOID")]
        public decimal CdTodoid { get; set; }

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        [Column("FG_RYUUI")]
        public string FgRyuui { get; set; }

        /// <summary>
        /// 特別関係有無フラグ
        /// </summary>
        [Column("FG_TOKUBETU")]
        public string FgTokubetu { get; set; }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        [Column("FG_TANJYOBI")]
        public string FgTanjyobi { get; set; }

        /// <summary>
        /// eケア有無フラグ
        /// </summary>
        [Column("FG_EKEA")]
        public string FgEkea { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("CD_UKEST")]
        public string CdUkest { get; set; }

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
        /// 受付ユーザーID
        /// </summary>
        [Column("CD_UKESYA")]
        public string CdUkesya { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string CdUmokuteki { get; set; }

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
        /// 受付時その他ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string MjSntagyme { get; set; }

        /// <summary>
        /// 応対SC社員コード
        /// </summary>
        [Column("CD_OUTAISC")]
        public string CdOutaisc { get; set; }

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
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリＩＤ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        [Column("MJ_MEM")]
        public string MjMem { get; set; }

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
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public decimal NoWash { get; set; }

        /// <summary>
        /// 洗車予約取得元区分
        /// </summary>
        [Column("KB_WASHMOTO")]
        public string KbWashmoto { get; set; }

        /// <summary>
        /// 客属性
        /// </summary>
        [Column("KB_KYAKUZOKUSEI")]
        public string KbKyakuzokusei { get; set; }

        /// <summary>
        /// 客属性名
        /// </summary>
        [Column("MJ_KYAKUZOKUSEI")]
        public string MjKyakuzokusei { get; set; }

        /// <summary>
        /// 行先フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string CdTfloor { get; set; }

        /// <summary>
        /// 退店日時
        /// </summary>
        [Column("DT_TAITEN")]
        public DateTime DtTaiten { get; set; }

        /// <summary>
        /// ご本人顧客ID
        /// </summary>
        [Column("CD_HONCSTMR")]
        public string CdHoncstmr { get; set; }

        /// <summary>
        /// ご本人顔画像（S）
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoimg { get; set; }

        /// <summary>
        /// ご本人顔画像（L）
        /// </summary>
        [Column("MJ_LKAOIMG")]
        public string MjLkaoimg { get; set; }

        /// <summary>
        /// ご本人顔画像（SS）
        /// </summary>
        [Column("MJ_SSKAOIMG")]
        public string MjSskaoimg { get; set; }

        /// <summary>
        /// 顔紐付件数
        /// </summary>
        [Column("NO_KYAKU")]
        public string NoKyaku { get; set; }
    }
}

