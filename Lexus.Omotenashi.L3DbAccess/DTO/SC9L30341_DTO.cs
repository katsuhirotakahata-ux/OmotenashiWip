using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

/// <summary>
/// お客様行先管理画面(退店客リストタブ)
/// </summary>
namespace Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341
{
    /// <summary>
    /// 退店客情報DTO
    /// </summary>
    public class SC9L30341_Visitor_DTO
    {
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
        /// チップNo
        /// </summary>
        [Column("NO_RCHIP")]
        public decimal NoRchip { get; set; }

        /// <summary>
        /// 来店時間（ゲートカメラ検知時間）
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime DtKenti { get; set; }

        /// <summary>
        /// 戻り年月日
        /// </summary>
        [Column("DD_UMODORI")]
        public string DdUModori { get; set; }

        /// <summary>
        /// 戻り日時
        /// </summary>
        [Column("TM_UMODORI")]
        public string TMUmodori { get; set; }

        /// <summary>
        /// 引渡予定年月日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHYotei { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHYotei { get; set; }

        /// <summary>
        /// お客様名カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakusei { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakumei { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyaku { get; set; }

        /// <summary>
        /// 担当SC社員名
        /// </summary>
        [Column("MJ_WTANTO")]
        public string MjWtanto { get; set; }

        /// <summary>
        /// 担当TS社員名
        /// </summary>
        [Column("KJ_MEKA")]
        public string MjTStanto { get; set; }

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
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbnNouSyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNoGyotai { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string CdUmokuteki { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string CdMntStts { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string CdWashStts { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        [Column("CD_WIPESTAT")]
        public string CdWipeStts { get; set; }

        /// <summary>
        /// 鍵区分(00: なし、　01: 預かり)
        /// </summary>
        [Column("KB_VEKEY")]
        public string KbVekey { get; set; }

        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdPArea { get; set; }

        /// <summary>
        /// 駐車場名称(PC表示名称)
        /// </summary>
        [Column("MJ_PANAMEP")]
        public string MjPArea { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        [Column("MJ_BIKO")]
        public string MjBiko { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CdVcl { get; set; }

        /// <summary>
        /// 削除指定日
        /// </summary>
        [Column("DT_DISABLED")]
        public DateTime? DtDisabled { get; set; }

        /// <summary>
        /// ご本人顔画像（S）
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoImg { get; set; }
    }


    /// <summary>
    /// 外出エリア情報
    /// </summary>
    public class SC9L30341_TENPO_OUT_DTO
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTArea { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string CdTFloor { get; set; }
    }

    /// <summary>
    /// 駐車エリアマスタ
    /// </summary>
    public class SC9L30341_PAREA_DTO
    {
        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdPArea { get; set; }

        /// <summary>
        /// 駐車エリア名称
        /// </summary>
        [Column("MJ_PANAMEP")]
        public string MjPArea { get; set; }
    }

    public class WashReservRtt_DTO
    {
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        [Column("DD_WASHPLAN")]
        public string DdWashPlan { get; set; }

        [Column("NO_WASH")]
        public decimal NoWash { get; set; }
    }

}
