using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 作業進捗予実DTO
    /// </summary>
    public class WorkSequence_DTO
    {
        ///// <summary>
        ///// 会社コード
        ///// </summary>
        //[Column("CD_KAISYA")]
        //public string CdKaisya { get; set; }

        ///// <summary>
        ///// 店舗コード
        ///// </summary>
        //[Column("CD_TENPO")]
        //public string CdTenpo { get; set; }

        ///// <summary>
        ///// 来店通知ID
        ///// </summary>
        //[Column("CD_RTT")]
        //public decimal? CdRtt { get; set; }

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

        //ここに作業開始日
        ///// <summary>
        ///// 作業開始年月日
        ///// </summary>
        //[Column("DD_SGYOST")]
        //public string DdSgyost { get; set; }

        ///// <summary>
        ///// 作業開始時間
        ///// </summary>
        //[Column("TM_SGYOST")]
        //public string TmSgyost { get; set; }
        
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

        ///// <summary>
        ///// 洗車終了実績日時
        ///// </summary>
        //[Column("DT_WASHED")]
        //public DateTime? DtWashEnd { get; set; }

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
    }

}

