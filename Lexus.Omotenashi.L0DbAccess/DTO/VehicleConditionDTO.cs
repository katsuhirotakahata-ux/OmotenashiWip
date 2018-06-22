using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 作業進捗予実DTO
    /// </summary>
    public class WorkSequence_DTO
    {
        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string cdUmokuteki { get; set; }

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
        /// 作業開始年月日
        /// </summary>
        [Column("DD_SGYOST")]
        public string DdSgyost { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        [Column("TM_SGYOST")]
        public string TmSgyost { get; set; }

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
        /// 引き渡し予定日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string ddHikiYotei { get; set; }

        /// <summary>
        /// 引き渡し予定時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string tmHikiYotei { get; set; }

        /// <summary>
        /// 戻予定年月日
        /// </summary>
        [Column("DD_UMODORI")]
        public string ddUModori { get; set; }

        /// <summary>
        /// 戻予定時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string tmUModori { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string DdWashPlan { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public DateTime DtWorkComp { get; set; }

        /// <summary>
        /// ゲートカメラ検知時間
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime? dtKenti { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string CdMaintStatus { get; set; }

        /// <summary>
        /// 整備開始実績日時
        /// </summary>
        [Column("DT_MAINTST")]
        public DateTime? DtMaintStart { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        [Column("DT_MAINTED")]
        public DateTime? DtMaintEnd { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("CD_WASHSTAT")]
        public string CdWashStatus { get; set; }

        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime? DtWashStart { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        [Column("CD_WIPESTAT")]
        public string CdWipeStatus { get; set; }

        /// <summary>
        /// 拭上開始実績日時
        /// </summary>
        [Column("DT_WIPEST")]
        public DateTime? DtWipeStart { get; set; }

        /// <summary>
        /// 拭上終了実績日時
        /// </summary>
        [Column("DT_WIPEED")]
        public DateTime? DtWipeEnd { get; set; }

        /// <summary>
        /// 退店日時
        /// </summary>
        [Column("DT_TAITEN")]
        public DateTime? DtTaiten { get; set; }

        /// <summary>
        /// 削除指定日時
        /// </summary>
        [Column("DT_DISABLED")]
        public DateTime? DtDisabled { get; set; }

        /// <summary>
        /// 洗車予約区分
        /// </summary>
        [Column("KB_RESERV")]
        public string kbReserv { get; set; }

        /// <summary>
        /// 洗車連携区分
        /// </summary>
        [Column("KB_LINK")]
        public string kbLink { get; set; }

    }

}

