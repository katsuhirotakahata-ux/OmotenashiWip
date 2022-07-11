using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{

    /// <summary>
    /// 作業完了予定日時変更
    /// </summary>
    public class ChangedWorkEndDateDTO
    {
        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("NO_YOYAKUID")]
        public string noYoyakuID { get; set; }

        /// <summary>
        /// 変更後作業完了予定日
        /// </summary>
        [Column("DD_WORK_END")]
        public string DdWorkEnd { get; set; }

        /// <summary>
        /// 変更後作業完了予定時間
        /// </summary>
        [Column("TM_WORK_END")]
        public string TmWorkEnd { get; set; }

        /// <summary>
        /// 更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

        /// <summary>
        /// 納車区分
        /// </summary>
        [Column("KB_NOUSYA")]
        public string KbNousya { get; set; }

        /// <summary>
        /// 来店予定日
        /// </summary>
        [Column("DT_RAITEN_YOTEI")]
        public string DtRaitenYotei { get; set; }

        /// <summary>
        /// 工程区分
        /// </summary>
        [Column("KB_KOUTEI")]
        public string KbKoutei { get; set; }
    }

    /// <summary>
    /// 作業実績登録対象（おもてなし）
    /// </summary>
    public class InStoreVehicleDTO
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
        /// 予定年月日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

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

        /// <summary>
        /// 整備開始実績日時
        /// </summary>
        [Column("DT_MAINTST")]
        public DateTime DtMaintSt { get; set; }

        /// <summary>
        /// 整備終了実績日時
        /// </summary>
        [Column("DT_MAINTED")]
        public DateTime DtMaintEd { get; set; }

        /// <summary>
        /// 整備ステータス
        /// </summary>
        [Column("CD_MAINTSTAT")]
        public string CdMaintStat { get; set; }

        /// <summary>
        /// 作業完了予定年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string DdSagyoEnd { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string TmSagyoEnd { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime DtUketsike { get; set; }
    }

    /// <summary>
    /// 作業実績登録対象（SMB）
    /// </summary>
    public class WorkStatusSMBDTO
    {
        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("NO_YOYAKUID")]
        public string noYoyakuID { get; set; }

        /// <summary>
        /// 予約明細ID
        /// </summary>
        [Column("CD_YOYKMSAI")]
        public int CdYoykMsai { get; set; }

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
        /// 実績開始日時
        /// </summary>
        [Column("DT_JISEKIST")]
        public DateTime? DtJisekiSt { get; set; }

        /// <summary>
        /// 実績終了日時
        /// </summary>
        [Column("DT_JISEKIEN")]
        public DateTime? DtJisekiEnd { get; set; }

        /// <summary>
        /// 実績番号
        /// </summary>
        [Column("NO_JISEKI")]
        public string NoJiseki { get; set; }

        /// <summary>
        /// 来店予定日
        /// </summary>
        [Column("DT_RAITEN_YOTEI")]
        public string DtRaitenYotei { get; set; }

        /// <summary>
        /// 中断日時(ストール中断補足情報DBのデータ作成日時)
        /// </summary>
        [Column("DT_CHUDAN")]
        public DateTime? DtChudan { get; set; }
    }

    /// <summary>
    /// 他シス連携日時テーブル
    /// </summary>
    public class RenkeiDTO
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
    public class SMBRenkeiDTO
    {
        /// <summary>
        /// 最新更新日
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime? DtLastUpdateSMB { get; set; }

    }

    /// <summary>
    /// 洗車中の車両情報DTO
    /// </summary>
    public class WashingCarInfoDTO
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
        public DateTime? DtWashST { get; set; }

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
        public int iWashNo { get; set; }
    }

}
