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
        /// <summary>カラム名：</summary>
        public const string CD_KAISYA = "CD_KAISYA";
        /// <summary>カラム名：</summary>
        public const string CD_TENPO = "CD_TENPO";
        /// <summary>カラム名：</summary>
        public const string CD_RTT = "CD_RTT";
        /// <summary>カラム名：車両ID</summary>
        public const string CD_VCL = "CD_VCL";
        /// <summary>カラム名：名義人顧客ID</summary>
        public const string CD_MCSTMR = "CD_MCSTMR";
        /// <summary>カラム名：顔画像パス</summary>
        public const string MJ_SKAOIMG = "MJ_SKAOIMG";
        /// <summary>カラム名：チップNo</summary>
        public const string KJ_OKYAKUM = "KJ_OKYAKUM";
        /// <summary>カラム名：新規お客様フラグ</summary>
        public const string FG_NEW = "FG_NEW";
        /// <summary>カラム名：車種</summary>
        public const string MJ_SYASYU = "MJ_SYASYU";
        /// <summary>カラム名：</summary>
        public const string NO_NOSEIRI = "NO_NOSEIRI";
        /// <summary>カラム名：応対SC社員コード</summary>
        public const string CD_OUTAISC = "CD_OUTAISC";
        /// <summary>カラム名：応対SC社員名</summary>
        public const string KJ_SYAINMEI = "KJ_SYAINMEI";
        /// <summary>カラム名：特記事項</summary>
        public const string NOTE = "NOTE";
        /// <summary>カラム名：来店目的コード</summary>
        public const string CD_UMOKUTEKI = "CD_UMOKUTEKI";
        /// <summary>カラム名：来店目的名称</summary>
        public const string MJ_UMOKUTEKI = "MJ_UMOKUTEKI";
        /// <summary>カラム名：受付日時</summary>
        public const string DT_UKETSIKE = "DT_UKETSIKE";
        /// <summary>カラム名：外出戻り日時</summary>
        public const string DT_GMODORI = "DT_GMODORI";
        /// <summary>カラム名：外出フラグ</summary>
        public const string FL_RETURN = "FL_RETURN";
        /// <summary>カラム名：受付時待ち外出区分</summary>
        public const string KB_UMATIGAISYUTU = "KB_UMATIGAISYUTU";
        /// <summary>カラム名：戻り予定月日</summary>
        public const string DD_RETURN = "DD_UMODORI";
        /// <summary>カラム名：戻り予定時刻</summary>
        public const string TM_RETURN = "TM_UMODORI";
        /// <summary>カラム名：作業完了予定月日</summary>
        public const string DD_SGYOED = "DD_SGYOED";
        /// <summary>カラム名：作業完了時間</summary>
        public const string TM_SGYOED = "TM_SGYOED";
        /// <summary>カラム名：引渡予定月日</summary>
        public const string DD_HIKIWATSHI = "DD_HKYOTEI";
        /// <summary>カラム名：引渡予定時刻</summary>
        public const string TM_HIKIWATSHI = "TM_HKYOTEI";
        /// <summary>カラム名：作業完了時間</summary>
        public const string DT_WORKCOMP = "DT_WORKCOMP";
        /// <summary>カラム名：作業完了フラグ</summary>
        public const string WORK_COMP = "WORK_COMP";
        /// <summary>カラム名：作業完了フラグ</summary>
        public const string WORK_STATUS = "WORK_STATUS";
        /// <summary>カラム名：顧客名変更フラグ</summary>
        public const string CSTMR_COLOR = "CSTMR_COLOR";
        /// <summary>カラム名：チップの顧客ID</summary>
        public const string CD_CCSTMR = "CD_CCSTMR";
        /// <summary>カラム名：チップNo</summary>
        public const string NO_RAITEN_CHIP = "NO_RCHIP";
        /// <summary>カラム名：チップ区分/// </summary>
        public const string KB_RAITEN_CHIP = "KB_RCHIP";
        /// <summary>カラム名：呈茶指示フラグ</summary>
        public const string KB_TEICYA_SIJI = "KB_TSIJI";
        /// <summary>カラム名：次回呈茶日時</summary>
        public const string DT_NTEICYA = "DT_NTEICYA";
        /// <summary>カラム名：フロアCD</summary>
        public const string CD_TFLOOR = "CD_TFLOOR";
        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TENPO_AREA = "CD_TAREA";
        /// <summary>カラム名：テーブルNo</summary>
        public const string CD_TABLE_NO = "CD_TABLENO";
        /// <summary>カラム名：同伴者人数</summary>
        public const string COMPANION_CNT = "COMPANION_CNT";
        /// <summary>カラム名：呈茶不要</summary>
        public const string TEICYA_HUYO = "TEICYA_HUYO";
        /// <summary>カラム名：作業遅れフラグ</summary>
        public const string KB_YOTEI = "KB_YOTEI";
        /// <summary>カラム名：作業報告完了フラグ</summary>
        public const string KB_KANRYO = "KB_KANRYO";
        /// <summary>カラム名：作業完了フラグ</summary>
        public const string FL_WORK = "FL_WORK";
        public const string FL_TSIJI = "FL_TSIJI";
        public const string CD_TSIJISC = "CD_TSIJISC";
        public const string FL_WDELAY = "FL_WDELAY";
        public const string CD_WDELAYSC = "CD_WDELAYSC";
        public const string FL_WCOMP = "FL_WCOMP";
        public const string CD_WCOMPSC = "CD_WCOMPSC";
        public const string DT_MAINTED = "DT_MAINTED";
        public const string DT_WIPEED = "DT_WIPEED";
        public const string DT_WASHCANCEL = "DT_WASHCANCEL";

        /// <summary>カラム名：申し送り有無</summary>
        public const string CD_TODOID = "CD_TODOID";
        /// <summary>カラム名：申し送り事項</summary>
        public const string MJ_MOUSI = "MJ_MOUSI";
        /// <summary>カラム名：検知時間</summary>
        public const string DT_KENTI = "DT_KENTI";


        public const string CD_MAINTSTAT = "CD_MAINTSTAT";
        public const string CD_WASHSTAT = "CD_WASHSTAT";
        public const string CD_WIPESTAT = "CD_WIPESTAT";

        /// <summary>カラム名：通知禁止フラグ 0:通知許可 1:通知禁止</summary>
        public const string IS_NOTICE = "FG_TUTIKINSI";  
        #endregion カラム名

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333_DTO()
        {
        }

        #region 列定義
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column(CD_RTT)]
        public decimal CdRtt { get; set; }

        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }
        [Column(DT_UKETSIKE)]
        public DateTime DtUketsike { get; set; }
        [Column(DT_GMODORI)]
        public DateTime? DtGmodori { get; set; }
        [Column(NO_NOSEIRI)]
        public string NoNoseiri { get; set; }
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column(CD_VCL)]
        public decimal CdVcl { get; set; }
        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column(CD_MCSTMR)]
        public decimal CdMCstmr { get; set; }
        [Column(KJ_OKYAKUM)]
        public string KjSiyom { get; set; }
        [Column(MJ_SYASYU)]
        public string MjSyasyu { get; set; }
        [Column(FG_NEW)]
        public string FgNew { get; set; }
        [Column(CD_UMOKUTEKI)]
        public string CdUmokuteki { get; set; }
        [Column(MJ_UMOKUTEKI)]
        public string MjUmokuteki { get; set; }
        [Column(KB_UMATIGAISYUTU)]
        public string kbMatiGaisyutu { get; set; }
        [Column(DD_RETURN)]
        public string DdReturn { get; set; }
        [Column(TM_RETURN)]
        public string TmReturn { get; set; }
        [Column(DD_SGYOED)]
        public string DdSagyoEd { get; set; }
        [Column(TM_SGYOED)]
        public string TmSagyoEd { get; set; }
        [Column(DD_HIKIWATSHI)]
        public string DdHikiwatashi { get; set; }
        [Column(TM_HIKIWATSHI)]
        public string TmHikiwatashi { get; set; }
        [Column(DT_WORKCOMP)]
        public DateTime? dtWorkComp { get; set; }
        [Column(CD_OUTAISC)]
        public string CdOutaisc { get; set; }
        [Column(KJ_SYAINMEI)]
        public string KjSyainmei { get; set; }
        [Column(CD_TFLOOR)]
        public string CdTfloor { get; set; }
        [Column(MJ_SKAOIMG)]
        public string MjSkaoimg { get; set; }

        [Column(CSTMR_COLOR)]
        public string  CstmrColor { get; set; }

        [Column(FL_RETURN)]
        public string FlReturn { get; set; }

        /// <summary>
        /// 特記事項
        /// </summary>
        [Column(NOTE)]
        public string Note { get; set; }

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
        /// 呈茶不要
        /// </summary>
        [Column(TEICYA_HUYO)]
        public string TeicyaHuyo { get; set; }

        /// <summary>
        /// 呈茶指示フラグ
        /// </summary>
        [Column(KB_TEICYA_SIJI)]
        public string KbTeicyaSiji { get; set; }

        /// <summary>
        /// 次回呈茶予定日時
        /// </summary>
        [Column(DT_NTEICYA)]
        public DateTime? DtNextTeicya { get; set; }

        [Column(CD_CCSTMR)]
        public decimal CdCCstmr { get; set; }

        [Column(KB_YOTEI)]
        public string KbYotei { get; set; }

        [Column(KB_KANRYO)]
        public string KbKanryo { get; set; }

        [Column(WORK_COMP)]
        public string WorkComp { get; set; }

        [Column(WORK_STATUS)]
        public string WorkStatus { get; set; }

        /// <summary>
        /// 同伴者人数
        /// </summary>
        [Column(COMPANION_CNT)]
        public decimal CompanionCnt { get; set; }

        /// <summary>
        /// サービス/洗車ありフラグ
        /// </summary>
        [Column(FL_WORK)]
        public string FlWork { get; set; }

        /// <summary>
        /// 再呈茶遅延通知フラグ
        /// </summary>
        [Column(FL_TSIJI)]
        public string flTSiji { get; set; }

        /// <summary>
        /// 再呈茶応対社員コード
        /// </summary>
        [Column(CD_TSIJISC)]
        public string cdTSijiSc { get; set; }

        /// <summary>
        /// 作業遅延報告通知フラグ
        /// </summary>
        [Column(FL_WDELAY)]
        public string flWDelay { get; set; }

        /// <summary>
        /// 作業遅延報告社員コード
        /// </summary>
        [Column(CD_WDELAYSC)]
        public string cdWDelaySc { get; set; }

        /// <summary>
        /// 作業完了報告通知フラグ
        /// </summary>
        [Column(FL_WCOMP)]
        public string flWComp { get; set; }

        /// <summary>
        /// 作業完了報告社員コード
        /// </summary>
        [Column(CD_WCOMPSC)]
        public string cdWCompSc { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        [Column(DT_MAINTED)]
        public DateTime? dtMaintEd { get; set; }

        /// <summary>
        /// 洗車終了実績日時
        /// </summary>
        [Column(DT_WIPEED)]
        public DateTime? dtWipeEd { get; set; }

        /// <summary>
        /// 申し送り有無
        /// </summary>
        [Column(CD_TODOID)]
        public string CdTodoId { get; set; }

        /// <summary>
        /// 申し送り事項
        /// </summary>
        [Column(MJ_MOUSI)]
        public string MjMousi { get; set; }

        /// <summary>
        /// 呈茶お好み
        /// </summary>
        [Column("MJ_RTMEMO")]
        public string MjRtMemo { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column(CD_MAINTSTAT)]
        public string cdMainteStatus { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column(CD_WASHSTAT)]
        public string cdWashStatus { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        [Column(CD_WIPESTAT)]
        public string cdWipeStatus { get; set; }

        /// <summary>
        /// 洗車キャンセル日
        /// </summary>
        [Column(DT_WASHCANCEL)]
        public DateTime? dtWashCancel { get; set; }

        /// <summary>
        /// 検知時間
        /// </summary>
        [Column(DT_KENTI)]
        public DateTime dtKenti { get; set; }

        /// <summary>
        /// 通知禁止 
        /// </summary>
        [Column(IS_NOTICE)]
        public int IsNotice { get; set; }

        #endregion 列定義
    }

    public class SC9L30333Companion_DTO
    {
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }
        [Column("CD_CSTMR")]
        public decimal cdCstmr { get; set; }
        [Column("MJ_SKAOIMG")]
        public string MjSkaoImg { get; set; }
    }

    public class WashReserv_DTO
    {
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        [Column("DD_WASHPLAN")]
        public string DdWashPlan { get; set; }

        [Column("NO_WASH")]
        public decimal NoWash { get; set; }
    }

    public class SC9L30333SeatList_DTO
    {
        /// <summary>
        /// 移動時間
        /// </summary>
        [Column("DT_MOVE")]
        public DateTime DtMove { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column("KB_RCHIP")]
        public string KbRchip { get; set; }

        /// <summary>
        /// 担当SC名
        /// </summary>
        [Column("KJ_TANSCMEI")]
        public string KjTanscmei { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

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
        /// 整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_RTMOKUTEKI")]
        public string MjRtmokuteki { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("CD_UKEST")]
        public string CdUkest { get; set; }
    }

    public class CountList_DTO
    {
        /// <summary>
        /// エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }

        /// <summary>
        /// 移動回数
        /// </summary>
        [Column("COUNT")]
        public string Count { get; set; }
    }
}
