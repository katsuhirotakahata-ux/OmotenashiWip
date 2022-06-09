using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 引渡予定日時変更
    /// </summary>
    public class ChangedHYoteiModel
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string CdRtt { get; set; }

        /// <summary>
        /// 変更後引渡予定日
        /// </summary>
        [Column("DD_HIKIWATASHI")]
        public string DdHikiwatashi { get; set; }

        /// <summary>
        /// 変更後引渡予定時間
        /// </summary>
        [Column("TM_HIKIWATASHI")]
        public string TmHikiwatashi { get; set; }
    }

    /// <summary>
    /// 作業完了予定日時変更
    /// </summary>
    public class WorkEndDateModel
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public string CdRtt { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        public string noYoyakuID { get; set; }

        /// <summary>
        /// 作業完了予定日(おもてなし)
        /// </summary>
        public string DdWorkEnd { get; set; }

        /// <summary>
        /// 作業完了予定時間(おもてなし)
        /// </summary>
        public string TmWorkEnd { get; set; }

        /// <summary>
        /// 作業完了予定日(SMB)
        /// </summary>
        public string DdWorkEndSMB { get; set; }

        /// <summary>
        /// 作業完了予定時間(SMB)
        /// </summary>
        public string TmWorkEndSMB { get; set; }

        /// <summary>
        /// 更新日時(SMB)
        /// </summary>
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// 受付日時(おもてなし)
        /// </summary>
        public DateTime DtUketsike { get; set; }
    }


    /// <summary>
    /// 作業実績登録対象（おもてなし）
    /// </summary>
    public class WorkStatusOmotenashiModel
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
        /// SMB予約ID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSMBYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string CdRtt { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CdVcl { get; set; }

        /// <summary>
        /// 作業ステータス
        /// </summary>
        [Column("CD_STTSWORK")]
        public string CdSttsWork { get; set; }
    }

    /// <summary>
    /// 作業実績登録対象（SMB）
    /// </summary>
    public class WorkStatusSMBModel
    {
        /// <summary>
        /// SMB工程区分
        /// </summary>
        [Column("NO_YOYAKUID")]
        public string noYoyakuID { get; set; }

        /// <summary>
        /// SMB工程区分
        /// </summary>
        [Column("KB_KOUTEI")]
        public string KbKoutei { get; set; }

        /// <summary>
        /// SMB作業実績
        /// </summary>
        [Column("CD_JISEKIST")]
        public string CdJissekiStatus { get; set; }

        /// <summary>
        /// 更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// 中断日時
        /// </summary>
        [Column("DT_CHUDAN")]
        public string DtChudan { get; set; }
    }


    /// <summary>
    /// ステータス判定後の作業実績
    /// </summary>
    public class JudgedWorkStatusModel
    {
        /// <summary>
        /// SMB予約ID
        /// </summary>
        public string noYoyakuID { get; set; }

        /// <summary>
        /// 来店予定日
        /// </summary>
        public string DtRaitenYotei { get; set; }

        /// <summary>
        /// おもてなし登録用作業ステータス
        /// </summary>
        public string CdSttsWork { get; set; }

        /// <summary>
        /// おもてなし登録用整備ステータス
        /// </summary>
        public string CdMaintStat { get; set; }

        /// <summary>
        /// 実績開始日時
        /// </summary>
        public DateTime? DtJisekiSt { get; set; }

        /// <summary>
        /// 実績終了日時
        /// </summary>
        public DateTime? DtJisekiEnd { get; set; }

        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime DtKosin { get; set; }
    }

    /// <summary>
    /// 作業実績
    /// </summary>
    public class WorkStatusModel
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string CdRtt { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CdVcl { get; set; }

        /// <summary>
        /// 作業ステータス
        /// </summary>
        [Column("CD_STTSWORK")]
        public string CdSttsWorkUpd { get; set; }

        /// <summary>
        /// 作業ステータス(更新前)
        /// </summary>
        public string CdSttsWorkCurrent { get; set; }

        /// <summary>
        /// 登録用整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string CdMaintStatUpd { get; set; }

        /// <summary>
        /// 整備ステータス(更新前)
        /// </summary>
        public string CdMaintStatCurrent { get; set; }
        
        /// <summary>
        /// 登録用整備開始実績日時
        /// </summary>
        [Column("DT_MAINTST")]
        public DateTime? DtJisekiStUpd { get; set; }

        /// <summary>
        /// 整備開始実績日時(更新前)
        /// </summary>
        public DateTime? DtJisekiStCurrent { get; set; }

        /// <summary>
        /// 登録用整備終了実績日時
        /// </summary>
        [Column("DT_MAINTED")]
        public DateTime? DtJisekiEndUpd { get; set; }

        /// <summary>
        /// 整備終了実績日時(更新前)
        /// </summary>
        public DateTime? DtJisekiEndCurrent { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime DtUketsike { get; set; }

        /// <summary>
        /// 更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }
    }

    /// <summary>
    /// 他シス連携日時テーブル
    /// </summary>
    public class RenkeiModel
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("DT_LASTUPDATE")]
        public DateTime? DtLastUpdate { get; set; }

    }

    /// <summary>
    /// SMB最新更新日時
    /// </summary>
    public class SMBRenkeiModel
    {
        /// <summary>
        /// 最新更新日
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime? DtLastUpdateSMB { get; set; }

    }

    /// <summary>
    /// 洗車中の車両情報
    /// </summary>
    public class WashingCarInfoModel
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
        public decimal? CdRtt { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime DtWashST { get; set; }

        /// <summary>
        /// 洗車経過時間(分数)
        /// </summary>
        [Column("TOTAL_LAPSETIME")]
        public int TotalLapseTime { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string strWashPlan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public int? iWashNo { get; set; }
    }
}
