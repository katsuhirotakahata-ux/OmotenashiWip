using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO.Table
{

    #region 来店者/同伴者ステータス(TVWL301T)
    /// <summary>
    /// 来店者/同伴者ステータス
    /// </summary> 
    public class TVWL301TDTO : BasicDTO
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL301TDTO(string user = null, string program = null)
            : base("TVWL301T", user, program)
        {
        }
    }
    #endregion

    #region 呈茶実績履歴(TVWL303T)
    /// <summary>
    /// 呈茶実績履歴
    /// </summary> 
    public class TVWL303TDTO : BasicDTO
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL303TDTO(string user = null, string program = null)
            : base("TVWL303T", user, program)
        {
        }
    }
    #endregion

    #region 車両ステータス(TVWL306T)
    /// <summary>
    /// 車両ステータス
    /// </summary> 
    public class TVWL306T_DTO : BasicDTO
    {

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? rttId { get; set; }

        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string cdPArea { get; set; }

        /// <summary>
        /// 回送ステータス区分
        /// </summary>
        [Column("KB_KAISOST")]
        public string kbKaisoStatus { get; set; }

        /// <summary>
        /// 回送指示日時
        /// </summary>
        [Column("DT_KSIJI")]
        public DateTime? dtKaisoSiji { get; set; }

        /// <summary>
        /// 回送元駐車エリアコード
        /// </summary>
        [Column("CD_ORGPAREA")]
        public string cdOrgKaisoPArea { get; set; }

        /// <summary>
        /// 回送先駐車エリアコード
        /// </summary>
        [Column("CD_DSTPAREA")]
        public string cdDstKaisoPArea { get; set; }

        /// <summary>
        /// 回送応対社員コード
        /// </summary>
        [Column("CD_KASYAIN")]
        public string cdKaisoSyain { get; set; }

        /// <summary>
        /// SMB連携区分
        /// </summary>
        [Column("KB_SMBLINK")]
        public string kbSMBLink { get; set; }

        /// <summary>
        /// 納車時駐車エリアコード
        /// </summary>
        [Column("CD_PANOUSYA")]
        public string cdNousyaPArea { get; set; }

        /// <summary>
        /// 納車日
        /// </summary>
        [Column("DT_DELIVERY")]
        public DateTime? ddDelivery { get; set; }

        /// <summary>
        /// 作業実績番号
        /// </summary>
        [Column("NO_WORKACT")]
        public decimal? noActual { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("NO_WASH")]
        public decimal? noWash { get; set; }

        /// <summary>
        /// 鍵区分
        /// </summary>
        [Column("KB_VEKEY")]
        public string kbVehicleKey { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL306T_DTO(string user = null, string program = null)
            : base("TVWL306T", user, program)
        {
        }
    }
    #endregion

    #region 作業報告実績(TVWL307T)
    /// <summary>
    /// 作業報告実績
    /// </summary> 
    public class TVWL307TDTO : BasicDTO
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL307TDTO(string user = null, string program = null)
            : base("TVWL307T", user, program)
        {
        }
    }
    #endregion

    #region 店内情報(TVWL310T)
    /// <summary>
    /// 店内情報
    /// </summary> 
    public class TVWL310TDTO : BasicDTO
    {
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
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        [Column("NO_RCHIP")]
        public int NoRChip { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCustomer { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column("KB_RCHIP")]
        public string KbRChip { get; set; }

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTArea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }

        /// <summary>
        /// 呈茶指示フラグ
        /// </summary>
        [Column("KB_TSIJI")]
        public string KbTSiji { get; set; }

        /// <summary>
        /// 再呈茶遅延通知フラグ
        /// </summary>
        [Column("FL_TSIJI")]
        public string FlTSiji { get; set; }

        /// <summary>
        /// 再呈茶遅延応対社員コード
        /// </summary>
        [Column("CD_TSIJISC")]
        public string CdTSijiSc { get; set; }

        /// <summary>
        /// 次回呈茶予定日時
        /// </summary>
        [Column("DT_NTEICYA")]
        public DateTime? DtNextTeicya { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        [Column("KB_DELETE")]
        public string KbDelete { get; set; }

        /// <summary>
        /// 退店日
        /// </summary>
        [Column("DD_TAITEN")]
        public DateTime? DdTaiten { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL310TDTO(string user = null, string program = null)
            : base("TVWL310T", user, program)
        {
        }

        public TVWL310TDTO()
            : base("TVWL310T", null, null)
        {
        }
    }
    #endregion

    #region 作業実績(TVWL313T)
    /// <summary> 
    /// 作業実績
    /// </summary> 
    public class TVWL313TDTO : BasicDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal cdVcl { get; set; }

        /// <summary>
        /// 作業実績番号
        /// </summary>
        [Column("NO_WORKACT")]
        public decimal? noActual { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal? cdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? rttId { get; set; }

        /// <summary>
        /// 来店通知ID (旧)
        /// </summary>
        [Column("CD_RTTOLD")]
        public decimal? oldRttId { get; set; }

        /// <summary>
        /// 整備開始時間
        /// </summary>
        [Column("DT_MAINTST")]
        public DateTime? dtMainteStart { get; set; }

        /// <summary>
        /// 整備終了時間
        /// </summary>
        [Column("DT_MAINTED")]
        public DateTime? dtMainteEnd { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string cdMainteStatus { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("NO_WASH")]
        public decimal? noWash { get; set; }

        /// <summary>
        /// 洗車開始時間
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? dtWashStart { get; set; }

        /// <summary>
        /// 洗車終了時間
        /// </summary>
        [Column("DT_WASHED")]
        public DateTime? dtWashEnd { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string cdWashStatus { get; set; }

        /// <summary>
        /// 拭上作業者
        /// </summary>
        [Column("CD_WASHSYAIN")]
        public string cdWashSyain { get; set; }

        /// <summary>
        /// 拭上開始時間
        /// </summary>
        [Column("DT_WIPEST")]
        public DateTime? dtWipeStart { get; set; }

        /// <summary>
        /// 拭上終了時間
        /// </summary>
        [Column("DT_WIPEED")]
        public DateTime? dtWipeEnd { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        [Column("CD_WIPESTAT")]
        public string cdWipeStatus { get; set; }

        /// <summary>
        /// 拭上作業者
        /// </summary>
        [Column("CD_WIPESYAIN")]
        public string cdWipeSyain { get; set; }

        /// <summary>
        /// 作業ステータス
        /// </summary>
        [Column("CD_STTSWORK")]
        public string cdWorkStatus { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL313TDTO(string user = null, string program = null)
            : base("TVWL313T", user, program)
        {
        }

    }
    #endregion

    #region 洗車リスト(TVWL315T)
    /// <summary>
    /// 洗車リスト
    /// </summary> 
    public class TVWL315TDTO : BasicDTO
    {
        #region カラム名
        public const string CD_KAISYA = "CD_KAISYA";
        public const string CD_TENPO = "CD_TENPO";
        public const string DD_WASHPLAN = "DD_WASHPLAN";
        public const string NO_WASH = "NO_WASH";
        public const string CD_VCL = "CD_VCL";
        public const string CD_YOYAKU = "CD_YOYAKU";
        public const string CD_RTT = "CD_RTT";
        public const string KB_RESERV = "KB_RESERV";
        public const string KB_LINK = "KB_LINK";
        public const string KB_SCSUPPORT = "KB_SCSUPPORT";
        public const string DT_WORKCOMP = "DT_WORKCOMP";
        public const string KB_DELETE = "KB_DELETE";
        public const string DD_SGYOED = "DD_SGYOED";
        public const string TM_SGYOED = "TM_SGYOED";
        public const string DT_SETEXPR = "DT_SETEXPR";
        public const string DD_HKYOTEI = "DD_HKYOTEI";
        public const string TM_HKYOTEI = "TM_HKYOTEI";
        public const string CD_JISEKIST = "CD_JISEKIST";
        public const string DT_DISABLED = "DT_DISABLED";
        public const string FL_RESTORE = "FL_RESTORE";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL315TDTO(string user = null, string program = null)
            : base("TVWL315T", user, program)
        {
            FlRestore = L3Constant.DB.FL_RESTORE.NONE;
        }

        public TVWL315TDTO()
            : base("TVWL315T", null, null)
        {
            FlRestore = L3Constant.DB.FL_RESTORE.NONE;
        }

        #region カラム
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column(DD_WASHPLAN)]
        public string DdWashplan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column(NO_WASH)]
        public int NoWash { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column(CD_VCL)]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column(CD_YOYAKU)]
        public decimal? CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column(CD_RTT)]
        public decimal? CdRtt { get; set; }

        /// <summary>
        /// 予約区分
        /// </summary>
        [Column(KB_RESERV)]
        public string KbReserv { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        [Column(KB_LINK)]
        public string KbLink { get; set; }

        /// <summary>
        /// SC応援区分
        /// </summary>
        [Column(KB_SCSUPPORT)]
        public string KbScSupport { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column(DT_WORKCOMP)]
        public DateTime DtWorkComp { get; set; }

        /// <summary>
        /// 削除区分
        /// </summary>
        [Column(KB_DELETE)]
        public string KbDelete { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column(DD_SGYOED)]
        public string DdSgyoEd { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column(TM_SGYOED)]
        public string TmSgyoEd { get; set; }

        /// <summary>
        /// 特急設定時間
        /// </summary>
        [Column(DT_SETEXPR)]
        public DateTime? DtSetExpr { get; set; }

        /// <summary>
        /// SMB引渡年月日
        /// </summary>
        [Column(DD_HKYOTEI)]
        public string DdHkYotei { get; set; }

        /// <summary>
        /// SMB引渡時間
        /// </summary>
        [Column(TM_HKYOTEI)]
        public string TmHkYotei { get; set; }

        /// <summary>
        /// SMB実績ステータス
        /// </summary>
        [Column(CD_JISEKIST)]
        public string CdJissekiSt { get; set; }

        /// <summary>
        /// 削除設定時間
        /// </summary>
        [Column(DT_DISABLED)]
        public DateTime? DtDisabled { get; set; }

        /// <summary>
        /// 復元フラグ
        /// </summary>
        [Column(FL_RESTORE)]
        public String FlRestore { get; set; }
        #endregion
    }
    #endregion

    #region スタッフスケジュール(TVWL317T)
    /// <summary>
    /// スタッフスケジュール
    /// </summary> 
    public class TVWL317TDTO : BasicDTO
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL317TDTO(string user = null, string program = null)
            : base("TVWL317T", user, program)
        {
        }
    }
    #endregion

    #region SC応対リスト(TVWL318T)
    /// <summary>
    /// SC応対リスト
    /// </summary> 
    public class TVWL318TDTO : BasicDTO
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL318TDTO(string user = null, string program = null)
            : base("TVWL318T", user, program)
        {
        }
    }
    #endregion


    #region マスタテーブル


    #region ドリンクマスタ(TVWL303M)
    /// <summary>
    /// 洗車時間枠マスタ
    /// </summary>
    public class TVWL303MDTO : BasicDTO
    {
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
        /// ドリンクコード
        /// </summary>
        [Column("CD_DRINK")]
        public string cdDrink { get; set; }

        /// <summary>
        /// ドリンク名称（PC）
        /// </summary>
        [Column("MJ_DNAME")]
        public string mjDrinkPC { get; set; }

        /// <summary>
        /// ドリンク名称（AW）
        /// </summary>
        [Column("MJ_DNAMEA")]
        public string mjDrinkAW { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NU_DISPORDR")]
        public int nuDisporder { get; set; }

        /// <summary>
        /// 表示区分
        /// </summary>
        [Column("KB_DISP")]
        public string kbDisp { get; set; }

        /// <summary>
        /// 削除区分
        /// </summary>
        [Column("KB_DELETE")]
        public string kbDelete { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL303MDTO()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL303MDTO(string user = null, string program = null)
            : base("TVWL303M", user, program)
        {
        }
    }
    #endregion

    #region 顧客タブ(TVWL315M)
    public class TVWL315MDTO : BasicDTO
    {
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
        /// タブID
        /// </summary>
        [Column("CD_VTAB")]
        public string CdVtab { get; set; }

        /// <summary>
        /// タブ名称
        /// </summary>
        [Column("MJ_VTAB")]
        public string MjVtab { get; set; }

        /// <summary>
        /// タブ順序
        /// </summary>
        [Column("NO_DISPORDR")]
        public string NoDispOrdr { get; set; }

        /// <summary>
        /// タブURL
        /// </summary>
        [Column("MJ_VTABURL")]
        public string MjVtabUrl { get; set; }

        /// <summary>
        /// タイトル詳細
        /// </summary>
        [Column("MJ_VMTITLE")]
        public string MjVmTitle { get; set; }

        /// <summary>
        /// バッジ表示区分
        /// </summary>
        [Column("KB_BADGE")]
        public string KbBadge { get; set; }

        /// <summary>
        /// タブ区分
        /// </summary>
        [Column("KB_VTAB")]
        public string KbVtab { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL315MDTO()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL315MDTO(string user = null, string program = null)
            : base("TVWL315M", user, program)
        {
        }
    }
    #endregion

    #region 洗車時間枠マスタ(TVWL314M)
    /// <summary>
    /// 洗車時間枠マスタ
    /// </summary>
    public class TVWL314MDTO : BasicDTO
    {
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
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string DdWashplan { get; set; }

        /// <summary>
        /// 洗車計画時間
        /// </summary>
        [Column("TM_WASHHOUR")]
        public int TmWashHour { get; set; }

        /// <summary>
        /// 1時間あたりの洗車作業可能台数
        /// </summary>
        [Column("NO_HOURSPEC")]
        public int NoHourSpec { get; set; }

        /// <summary>
        /// 1時間あたりの作業人数
        /// </summary>
        [Column("NO_WPEOPLE")]
        public int NoWPeople { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL314MDTO()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL314MDTO(string user = null, string program = null)
            : base("TVWL314M", user, program)
        {
        }
    }
    #endregion

    #region 洗車作業時間マスタ(TVWL320M)
    /// <summary>
    /// SC応対リスト
    /// </summary> 
    public class TVWL320MDTO : BasicDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 1時間あたりの作業人数
        /// </summary>
        [Column("NO_WPEOPLE")]
        public decimal noWashPeople { get; set; }

        /// <summary>
        /// 1時間あたりの洗車台数
        /// </summary>
        [Column("NO_HOURSPEC")]
        public decimal noHourSpec { get; set; }

        /// <summary>
        /// 基本設定フラグ
        /// </summary>
        [Column("FL_WDEFAULT")]
        public string flWashDefault { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL320MDTO()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL320MDTO(string user = null, string program = null)
            : base("TVWL320M", user, program)
        {
        }
    }
    #endregion

    #region 洗車作業時間マスタ(TVWL321M)
    /// <summary>
    /// 洗車作業時間マスタ
    /// </summary> 
    public class TVWL321MDTO : BasicDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 洗車枠計画日
        /// </summary>
        [Column("DD_WASHSPEC")]
        public string ddWashSpec { get; set; }

        /// <summary>
        /// 洗車枠設定番号
        /// </summary>
        [Column("NO_WSETTING")]
        public decimal noWashSetting { get; set; }

        /// <summary>
        /// 基本設定フラグ
        /// </summary>
        [Column("FL_WDEFAULT")]
        public string flWashDefault { get; set; }

        /// <summary>
        /// 洗車枠開始時時間
        /// </summary>
        [Column("TM_WSPECST")]
        public string tmWashSpecStart { get; set; }

        /// <summary>
        /// 洗車枠終了時間
        /// </summary>
        [Column("TM_WSPECED")]
        public string tmWashSpecEnd { get; set; }

        /// <summary>
        /// 1台当たりの人数
        /// </summary>
        [Column("NO_WPEOPLE")]
        public decimal noWashPeople { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL321MDTO()
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL321MDTO(string user = null, string program = null)
            : base("TVWL321M", user, program)
        {
        }
    }
    #endregion

    #endregion

    #region 共通項目
    public abstract class BasicDTO
    {
        #region カラム名定義
        /// <summary>カラム名：データ作成日時</summary>
        public const string DT_SAKUSEI = "DT_SAKUSEI";

        /// <summary>カラム名：テータ更新日時</summary>
        public const string DT_KOSIN = "DT_KOSIN";

        /// <summary>カラム名：データ作成ユーザーID</summary>
        public const string CD_SKSISYA = "CD_SKSISYA";

        /// <summary>カラム名：データ更新ユーザーID</summary>
        public const string CD_KSNSYA = "CD_KSNSYA";

        /// <summary>カラム名：データ作成アプリＩＤ</summary>
        public const string CD_SKSIKINO = "CD_SKSIKINO";

        /// <summary>カラム名：データ更新アプリＩＤ</summary>
        public const string CD_KSNKINO = "CD_KSNKINO";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public BasicDTO()
        {
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        protected BasicDTO(string tName)
        {
            TableName = tName;
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        protected BasicDTO(string tName, string funcId, string user)
        {
            TableName = tName;
            CdSksikino = funcId;
            CdSksisya = user;
            CdKsnkino = funcId;
            CdKsnsya = user;
        }

        /// <summary>
        /// 取得件数
        /// </summary>
        public decimal rCnt { get; set; }

        /// <summary>
        /// テーブル名称
        /// </summary>
        public string TableName { get; set; }

        #region 列プロパティ定義
        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column(DT_SAKUSEI)]
        public DateTime? DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column(DT_KOSIN)]
        public DateTime? DtKosin { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        [Column(CD_SKSISYA)]
        public string CdSksisya { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        [Column(CD_KSNSYA)]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        [Column(CD_SKSIKINO)]
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリＩＤ
        /// </summary>
        [Column(CD_KSNKINO)]
        public string CdKsnkino { get; set; }
        #endregion
    }
    #endregion

}
