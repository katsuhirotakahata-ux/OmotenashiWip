using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

/// <summary>
/// お客様行先管理画面(退店客リストタブ)
/// </summary>
namespace Lexus.Omotenashi.L3DbAccess.DTO.ScStaff
{

    #region スタッフ情報
    public class STAFF_DTO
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
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KjSyainMei { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        [Column("SYAINSEIYAKU")]
        public string KjSyainMeiYaku { get; set; }

        /// <summary>
        /// 社員グループ
        /// </summary>
        [Column("SYAIN_GROUP")]
        public string SyainGroupId { get; set; }

        /// <summary>
        /// 行動区分
        /// </summary>
        [Column("KB_ACTION")]
        public string KbAction { get; set; }

        /// <summary>
        /// 戻り区分(0:当日,1:日跨ぎ)
        /// </summary>
        [Column("KB_SCMODORI")]
        public string KbScModori { get; set; }

        /// <summary>
        /// 戻り日時
        /// </summary>
        [Column("DT_SCMODORI")]
        public DateTime? dtScModori { get; set; }

        /// <summary>
        /// 行動名称
        /// </summary>
        [Column("MJ_ACTION")]
        public string MjAction { get; set; }

        /// <summary>
        /// 背景色
        /// </summary>
        [Column("KB_COLOR")]
        public string kbColor { get; set; }

        /// <summary>
        /// 詳細項目2
        /// </summary>
        [Column("KB_DETAIL2")]
        public string kbDetail2 { get; set; }

    }

    /// <summary>
    /// スタッフ行動DTO
    /// </summary>
    public class STAFF_ACTION_DTO
    {
        /// <summary>
        /// 行動区分
        /// </summary>
        [Column("KB_ACTION")]
        public string KbAction { get; set; }

        /// <summary>
        /// 行動名称
        /// </summary>
        [Column("MJ_ACTION")]
        public string MjAction { get; set; }

        /// <summary>
        /// 詳細項目2
        /// </summary>
        [Column("KB_DETAIL2")]
        public string kbDetail2 { get; set; }

    }
    #endregion

    #region 応対スタッフ情報
    public class OUTAI_STAFF_DTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        [Column("NO_SEQ")]
        public int NoSeq { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 社員名役職
        /// </summary>
        [Column("MJ_SYAINYAKU")]
        public string KjSyainMeiYaku { get; set; }
    }
    #endregion

    #region スタッフ行動
    public class STAFF_SCHEDULE_DTO
    {
        /// <summary>
        /// 件数
        /// </summary>
        public int count { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 行動区分
        /// </summary>
        [Column("KB_ACTION")]
        public string KbAction { get; set; }

        /// <summary>
        /// 戻り区分
        /// </summary>
        [Column("KB_SCMODORI")]
        public string KbScModori { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        [Column("DT_SCMODORI")]
        public DateTime? DtScModori { get; set; }
    }
    #endregion

}
