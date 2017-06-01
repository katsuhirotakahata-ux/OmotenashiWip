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

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("P_CD_UMOKUTEKI")]
        public string cdUmokutekiP { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [Column("P_DT_YOYAKU")]
        public string DtYoyakuP { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("P_TM_YOTEI")]
        public string TmYoteiP { get; set; }

        /// <summary>
        /// 作業開始年月日
        /// </summary>
        [Column("P_DD_SGYOST")]
        public string DdSgyostP { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        [Column("P_TM_SGYOST")]
        public string TmSgyostP { get; set; }
        
        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column("P_DD_SGYOED")]
        public string DdSgyoedP { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column("P_TM_SGYOED")]
        public string TmSgyoedP { get; set; }

        /// <summary>
        /// 引き渡し予定日
        /// </summary>
        [Column("P_DD_HKYOTEI")]
        public string ddHikiYoteiP { get; set; }

        /// <summary>
        /// 引き渡し予定時間
        /// </summary>
        [Column("P_TM_HKYOTEI")]
        public string tmHikiYoteiP { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("P_DD_WASHPLAN")]
        public string DdWashPlanP { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("P_DT_WORKCOMP")]
        public DateTime DtWorkCompP { get; set; }

        /// <summary>
        /// ゲートカメラ検知時間
        /// </summary>
        [Column("P_DT_KENTI")]
        public DateTime? dtKentiP { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("P_CD_MAINTSTAT")]
        public string CdMaintStatusP { get; set; }

        /// <summary>
        /// 整備開始実績日時
        /// </summary>
        [Column("P_DT_MAINTST")]
        public DateTime? DtMaintStartP { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        [Column("P_DT_MAINTED")]
        public DateTime? DtMaintEndP { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("P_CD_WASHSTAT")]
        public string CdWashStatusP { get; set; }

        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        [Column("P_DT_WASHST")]
        public DateTime? DtWashStartP { get; set; }

        ///// <summary>
        ///// 洗車終了実績日時
        ///// </summary>
        //[Column("DT_WASHED")]
        //public DateTime? DtWashEnd { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        [Column("P_CD_WIPESTAT")]
        public string CdWipeStatusP { get; set; }

        /// <summary>
        /// 拭上開始実績日時
        /// </summary>
        [Column("P_DT_WIPEST")]
        public DateTime? DtWipeStartP { get; set; }

        /// <summary>
        /// 拭上終了実績日時
        /// </summary>
        [Column("P_DT_WIPEED")]
        public DateTime? DtWipeEndP { get; set; }

        /// <summary>
        /// 退店日時
        /// </summary>
        [Column("P_DT_TAITEN")]
        public DateTime? DtTaitenP { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("B_CD_UMOKUTEKI")]
        public string cdUmokutekiB { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [Column("B_DT_YOYAKU")]
        public string DtYoyakuB { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("B_TM_YOTEI")]
        public string TmYoteiB { get; set; }

        /// <summary>
        /// 作業開始年月日
        /// </summary>
        [Column("B_DD_SGYOST")]
        public string DdSgyostB { get; set; }

        /// <summary>
        /// 作業開始時間
        /// </summary>
        [Column("B_TM_SGYOST")]
        public string TmSgyostB { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column("B_DD_SGYOED")]
        public string DdSgyoedB { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column("B_TM_SGYOED")]
        public string TmSgyoedB { get; set; }

        /// <summary>
        /// 引き渡し予定日
        /// </summary>
        [Column("B_DD_HKYOTEI")]
        public string ddHikiYoteiB { get; set; }

        /// <summary>
        /// 引き渡し予定時間
        /// </summary>
        [Column("B_TM_HKYOTEI")]
        public string tmHikiYoteiB { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("B_DD_WASHPLAN")]
        public string DdWashPlanB { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("B_DT_WORKCOMP")]
        public DateTime DtWorkCompB { get; set; }

        /// <summary>
        /// ゲートカメラ検知時間
        /// </summary>
        [Column("B_DT_KENTI")]
        public DateTime? dtKentiB { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("B_CD_MAINTSTAT")]
        public string CdMaintStatusB { get; set; }

        /// <summary>
        /// 整備開始実績日時
        /// </summary>
        [Column("B_DT_MAINTST")]
        public DateTime? DtMaintStartB { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        [Column("B_DT_MAINTED")]
        public DateTime? DtMaintEndB { get; set; }

        /// <summary>
        /// 洗車ステータス
        /// </summary>
        [Column("B_CD_WASHSTAT")]
        public string CdWashStatusB { get; set; }

        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        [Column("B_DT_WASHST")]
        public DateTime? DtWashStartB { get; set; }

        ///// <summary>
        ///// 洗車終了実績日時
        ///// </summary>
        //[Column("DT_WASHED")]
        //public DateTime? DtWashEnd { get; set; }

        /// <summary>
        /// 拭上ステータス
        /// </summary>
        [Column("B_CD_WIPESTAT")]
        public string CdWipeStatusB { get; set; }

        /// <summary>
        /// 拭上開始実績日時
        /// </summary>
        [Column("B_DT_WIPEST")]
        public DateTime? DtWipeStartB { get; set; }

        /// <summary>
        /// 拭上終了実績日時
        /// </summary>
        [Column("B_DT_WIPEED")]
        public DateTime? DtWipeEndB { get; set; }

        /// <summary>
        /// 退店日時
        /// </summary>
        [Column("B_DT_TAITEN")]
        public DateTime? DtTaitenB { get; set; }
    }

}

