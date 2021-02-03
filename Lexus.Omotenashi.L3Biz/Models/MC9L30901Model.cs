using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// MC9L30901_SMB洗車予約情報モデル
    /// </summary>
    public class MC9L30901Model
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
        /// 車両コード
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? CdRtt { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string DdSgyoEd { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string TmSgyoEd { get; set; }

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
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyuko { get; set; }

        /// <summary>
        /// 引渡予定年月日
        /// </summary>
        [Column("DD_HKYOTEI")]
        public string DdHyotei { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        [Column("TM_HKYOTEI")]
        public string TmHkyoi { get; set; }

        /// <summary>
        /// 実績ステータス
        /// </summary>
        [Column("CD_JISEKIST")]
        public string CdJisekiSt { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public int noWash { get; set; }

        /// <summary>
        /// 実績ステータス(前回)
        /// </summary>
        [Column("CD_JISEKIST_PREV")]
        public string CdJisekiStPrev { get; set; }

        /// <summary>
        /// 洗車フラグ
        /// </summary>
        [Column("FL_VEWASH")]
        public string FlVeWash { get; set; }

        /// <summary>
        /// 洗車フラグ(前回)
        /// </summary>
        [Column("FL_VEWASH_PREV")]
        public string FlVeWashPrev { get; set; }

        //おもてなし-1232対応
        /// <summary>
        /// 削除指定日時
        /// </summary>
        [Column("DT_DISABLED")]
        public DateTime? DtDisable { get; set; }

        /// <summary>
        /// 復元フラグ
        /// </summary>
        [Column("FL_RESTORE")]
        public string FlRestore { get; set; }
        //-------------------

        // おもてなし-1300 add start
        /// <summary>
        /// 洗車区分
        /// </summary>
        [Column("KB_SENSHA")]
        public string KbSensha { get; set; }
        // おもてなし-1300 end start
    }

    /// <summary>
    /// MC9L30901DTO
    /// </summary>
    public class MC9L30901ModelJiseki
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
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public int noWash { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column("W_DD_SGYOED")]
        public string DdSgyoEdWash { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        [Column("Y_DD_SGYOED")]
        public string DdSgyoEdYoyaku { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column("W_TM_SGYOED")]
        public string TmSgyoEdWash { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        [Column("Y_TM_SGYOED")]
        public string TmSgyoEdYoyaku { get; set; }

        /// <summary>
        /// 引渡予定年月日
        /// </summary>
        [Column("W_DD_HKYOTEI")]
        public string DdHyoteiWash { get; set; }

        /// <summary>
        /// 引渡予定年月日
        /// </summary>
        [Column("Y_DD_HKYOTEI")]
        public string DdHyoteiYoyaku { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        [Column("W_TM_HKYOTEI")]
        public string TmHyoteiWash { get; set; }

        /// <summary>
        /// 引渡予定時間
        /// </summary>
        [Column("Y_TM_HKYOTEI")]
        public string TmHyoteiYoyaku { get; set; }

        /// <summary>
        /// 実績ステータス
        /// </summary>
        [Column("CD_JISEKIST")]
        public string CdJisekiSt { get; set; }

        /// <summary>
        /// 実績ステータス(前回)
        /// </summary>
        [Column("CD_JISEKIST_PREV")]
        public string CdJisekiStPrev { get; set; }

        /// <summary>
        /// 洗車フラグ
        /// </summary>
        [Column("FL_VEWASH")]
        public string FlVeWash { get; set; }

        /// <summary>
        /// 洗車フラグ(前回)
        /// </summary>
        [Column("FL_VEWASH_PREV")]
        public string FlVeWashPrev { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyushukko { get; set; }
    }

}
