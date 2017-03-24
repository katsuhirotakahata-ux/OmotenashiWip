using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public class SC9L30333_DTO
    {
        #region カラム名
        #region TVWL240V
        public const string CD_RTT = "CD_RTT";
        public const string CD_KAISYA = "CD_KAISYA";
        public const string CD_TENPO = "CD_TENPO";
        public const string DT_KENTI = "DT_KENTI";
        public const string DT_UKETSIKE = "DT_UKETSIKE";
        public const string KJ_RIKUSIM = "KJ_RIKUSIM";
        public const string KB_NOSYASYU = "KB_NOSYASYU";
        public const string CD_NOGYOTAI = "CD_NOGYOTAI";
        public const string NO_NOSEIRI = "NO_NOSEIRI";
        public const string CD_GCAMERA = "CD_GCAMERA";
        public const string KB_SYASYU = "KB_SYASYU";
        public const string KB_INOUT = "KB_INOUT";
        public const string MJ_VCLPICNM = "MJ_VCLPICNM";
        public const string KB_RTT = "KB_RTT";
        public const string CD_CSTMR = "CD_CSTMR";
        public const string KB_ONAJI = "KB_ONAJI";
        public const string KN_OKYAKUSE = "KN_OKYAKUSE";
        public const string KN_OKYAKUME = "KN_OKYAKUME";
        public const string KJ_OKYAKUM = "KJ_OKYAKUM";
        public const string KN_SIYOSEI = "KN_SIYOSEI";
        public const string KN_SIYOMEI = "KN_SIYOMEI";
        public const string KJ_SIYOM = "KJ_SIYOM";
        public const string KJ_TANSCMEI = "KJ_TANSCMEI";
        public const string KJ_TANSCPMEI = "KJ_TANSCPMEI";
        public const string KJ_KYYOBIT1 = "KJ_KYYOBIT1";
        public const string KJ_KYAYOBI1 = "KJ_KYAYOBI1";
        public const string KJ_KYYOBIT2 = "KJ_KYYOBIT2";
        public const string KJ_KYAYOBI2 = "KJ_KYAYOBI2";
        public const string CD_VCL = "CD_VCL";
        public const string MJ_SYASYU = "MJ_SYASYU";
        public const string MJ_COLOR = "MJ_COLOR";
        public const string DT_SHODO = "DT_SHODO";
        public const string MJ_KONYUTENPO = "MJ_KONYUTENPO";
        public const string FG_NEW = "FG_NEW";
        public const string FG_YOTEI = "FG_YOTEI";
        public const string FG_TOHO = "FG_TOHO";
        public const string CD_YOYAKU = "CD_YOYAKU";
        public const string DT_YOYAKU = "DT_YOYAKU";
        public const string TM_YOTEI = "TM_YOTEI";
        public const string CD_MOKUTEKI_YOTEI = "CD_MOKUTEKI_YOTEI";
        public const string MJ_DAISYAME = "MJ_DAISYAME";
        public const string FG_YOYAKU = "FG_YOYAKU";
        public const string MJ_RTMOKUTEKI = "MJ_RTMOKUTEKI";
        public const string CD_TODOID = "CD_TODOID";
        public const string FG_RYUUI = "FG_RYUUI";
        public const string FG_TOKUBETU = "FG_TOKUBETU";
        public const string FG_TANJYOBI = "FG_TANJYOBI";
        public const string FG_EKEA = "FG_EKEA";
        public const string CD_UKEST = "CD_UKEST";
        public const string DT_WEL = "DT_WEL";
        public const string CD_WELST = "CD_WELST";
        public const string MJ_WELST = "MJ_WELST";
        public const string CD_UKESYA = "CD_UKESYA";
        public const string CD_UMOKUTEKI = "CD_UMOKUTEKI";
        public const string MJ_UMOKUTEKI = "MJ_UMOKUTEKI";
        public const string KB_UMATIGAISYUTU = "KB_UMATIGAISYUTU";
        public const string DD_UMODORI = "DD_UMODORI";
        public const string TM_UMODORI = "TM_UMODORI";
        public const string MJ_SNTAGYME = "MJ_SNTAGYME";
        public const string CD_OUTAISC = "CD_OUTAISC";
        public const string FG_SRAITEN = "FG_SRAITEN";
        public const string DT_ZRAITEN = "DT_ZRAITEN";
        public const string MJ_MEM = "MJ_MEM";
        public const string DD_SGYOED = "DD_SGYOED";
        public const string TM_SGYOED = "TM_SGYOED";
        public const string NO_WASH = "NO_WASH";
        public const string KB_WASHMOTO = "KB_WASHMOTO";
        public const string KB_KYAKUZOKUSEI = "KB_KYAKUZOKUSEI";
        public const string MJ_KYAKUZOKUSEI = "MJ_KYAKUZOKUSEI";
        public const string CD_TFLOOR = "CD_TFLOOR";
        public const string DT_TAITEN = "DT_TAITEN";
        public const string CD_HONCSTMR = "CD_HONCSTMR";
        public const string MJ_SKAOIMG = "MJ_SKAOIMG";
        public const string MJ_LKAOIMG = "MJ_LKAOIMG";
        #endregion

        #region TVWL301M
        /// <summary>カラム名：店内エリア名</summary>
        public const string MJ_TANAME = "MJ_TANAME";

        /// <summary>カラム名：店内エリア区分</summary>
        public const string KB_TAREA = "KB_TAREA";

        /// <summary>カラム名：最大収容組数表示区分</summary>
        public const string KB_DISPCAPA = "KB_DISPCAPA";

        /// <summary>カラム名：最大収容組数</summary>
        public const string NU_CAPACITY = "NU_CAPACITY";

        /// <summary>カラム名：満席フラグ</summary>
        public const string KB_MANSEKI = "KB_MANSEKI";
        #endregion TVWL301M

        #region TVWL310T
        /// <summary>カラム名：チップNo</summary>
        public const string NO_RAITEN_CHIP = "NO_RCHIP";

        /// <summary>カラム名：チップ区分/// </summary>
        public const string KB_RAITEN_CHIP = "KB_RCHIP";

        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TENPO_AREA = "CD_TAREA";

        /// <summary>カラム名：テーブルNo</summary>
        public const string CD_TABLE_NO = "CD_TABLENO";

        /// <summary>カラム名：呈茶指示フラグ</summary>
        public const string KB_TEICYA_SIJI = "KB_TSIJI";

        /// <summary>カラム名：次回呈茶予定日時</summary>
        public const string DT_NEXT_TEICYA = "DT_NTEICYA";

        /// <summary>カラム名：削除フラグ</summary>
        public const string KB_DELETE = "KB_DELETE";
        #endregion
        #endregion カラム名

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333_DTO()
        {
        }

        #region 列定義
        #region TVWL240V
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }
        public string CdKaisya { get; set; }
        public string CdTenpo { get; set; }
        public DateTime? DtKenti { get; set; }
        public DateTime DtUketsike { get; set; }
        public string KjRikusim { get; set; }
        public string KbNosyasyu { get; set; }
        public string CdNogyotai { get; set; }
        public string NoNoseiri { get; set; }
        public string CdGcamera { get; set; }
        public string KbSyasyu { get; set; }
        public string KbInout { get; set; }
        public string MjVclpicnm { get; set; }
        public string KbRtt { get; set; }
        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }
        public string KbOnaji { get; set; }
        public string KnOkyakuse { get; set; }
        public string KnOkyakume { get; set; }
        public string KjOkyakum { get; set; }
        public string KnSiyosei { get; set; }
        public string KnSiyomei { get; set; }
        public string KjSiyom { get; set; }
        public string KjTanscmei { get; set; }
        public string KjTanscpmei { get; set; }
        public string KjKyyobit1 { get; set; }
        public string KjKyayobi1 { get; set; }
        public string KjKyyobit2 { get; set; }
        public string KjKyayobi2 { get; set; }
        public decimal CdVcl { get; set; }
        public string MjSyasyu { get; set; }
        public string MjColor { get; set; }
        public DateTime? DtShodo { get; set; }
        public string MjKonyutenpo { get; set; }
        public string FgNew { get; set; }
        public string FgYotei { get; set; }
        public string FgToho { get; set; }
        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }
        public string DtYoyaku { get; set; }
        public string TmYotei { get; set; }
        public string CdMokuteki_yotei { get; set; }
        public string MjDaisyame { get; set; }
        public string FgYoyaku { get; set; }
        public string MjRtmokuteki { get; set; }
        public decimal CdTodoid { get; set; }
        public string FgRyuui { get; set; }
        public string FgTokubetu { get; set; }
        public string FgTanjyobi { get; set; }
        public string FgEkea { get; set; }
        public string CdUkest { get; set; }
        public DateTime? DtWel { get; set; }
        public string CdWelst { get; set; }
        public string MjWelst { get; set; }
        public string CdUkesya { get; set; }
        public string CdUmokuteki { get; set; }
        public string MjUmokuteki { get; set; }
        public string KbUmatigaisyutu { get; set; }
        public string DdUmodori { get; set; }
        public string TmUmodori { get; set; }
        public string MjSntagyme { get; set; }
        public string CdOutaisc { get; set; }
        public string FgSraiten { get; set; }
        /// <summary>
        /// 前回来店日時
        /// </summary>
        public DateTime? DtZraiten { get; set; }
        public string MjMem { get; set; }
        public string DdSgyoed { get; set; }
        public string TmSgyoed { get; set; }
        /// <summary>
        /// 洗車No
        /// </summary>
        public int NoWash { get; set; }
        public string KbWashmoto { get; set; }
        public string KbKyakuzokusei { get; set; }
        public string MjKyakuzokusei { get; set; }
        public string CdTfloor { get; set; }
        public DateTime? DtTaiten { get; set; }
        public string CdHoncstmr { get; set; }
        public string MjSkaoimg { get; set; }
        public string MjLkaoimg { get; set; }
        #endregion TVWL240V

        #region TVWL301M
        /// <summary>
        /// 店内エリア名
        /// </summary>
        [Column(MJ_TANAME)]
        public string MjTaname { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column(KB_TAREA)]
        public string KbTarea { get; set; }

        /// <summary>
        /// 最大収容組数有無区分
        /// </summary>
        [Column(KB_DISPCAPA)]
        public string KbDispCapacity { get; set; }

        /// <summary>
        /// 最大収容組数
        /// </summary>
        [Column(NU_CAPACITY)]
        public int NuCapacity { get; set; }

        /// <summary>
        /// 満席フラグ
        /// </summary>
        [Column(KB_MANSEKI)]
        public string KbManseki { get; set; }
        #endregion

        #region TVWL310T
        /// <summary>
        /// チップNo
        /// </summary>
        [Column(NO_RAITEN_CHIP)]
        public int NoRaitenChip { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column(KB_RAITEN_CHIP)]
        public string KbRaitenChip { get; set; }

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        [Column(CD_TENPO_AREA)]
        public string CdTenpoArea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column(CD_TABLE_NO)]
        public string NoTable { get; set; }

        /// <summary>
        /// 呈茶指示フラグ
        /// </summary>
        [Column(KB_TEICYA_SIJI)]
        public string KbTeicyaSiji { get; set; }

        /// <summary>
        /// 次回呈茶予定日時
        /// </summary>
        [Column(DT_NEXT_TEICYA)]
        public DateTime? DtNextTeicya { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        [Column(KB_DELETE)]
        public string KbDelete { get; set; }
        #endregion TVWL310T
        #endregion 列定義
    }
}
