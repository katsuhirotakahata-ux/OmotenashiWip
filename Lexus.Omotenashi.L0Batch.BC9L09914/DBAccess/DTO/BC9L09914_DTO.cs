using System;
using Lexus.Omotenashi.BC9L09914Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.BC9L09914DBAccess.DTO
{
    public class BC9L09914_DTO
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
        /// お客様コード
        /// </summary>
        [Column("CD_OKYAKU")]
        public string CdOkyaku { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSmbyoyaku { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支コード
        /// </summary>
        [Column("CD_NORIKUSI")]
        public string CdNorikusi { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録元区分
        /// </summary>
        [Column("KB_TOROKMOT")]
        public string KbTorokmot { get; set; }

        /// <summary>
        /// 来店予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public string CdYoyaku { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード(表示)
        /// </summary>
        [Column("CD_NOGYOTAID")]
        public string CdNogyotaid { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 入出庫区分コード
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string CdNyusyukko { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// 予約データ更新日時
        /// </summary>
        [Column("T101_DT_KOSIN")]
        public DateTime DtKosin101 { get; set; }

        /// <summary>
        /// 予約データ作成日時
        /// </summary>
        [Column("T101_DT_SAKUSEI")]
        public DateTime DtSakusei101 { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        [Column("KB_DELETE")]
        public string KbDelete { get; set; }

        /// <summary>
        /// 出庫予定日時
        /// </summary>
        [Column("DT_SYUKOYT")]
        public DateTime DtSyukoyt { get; set; }


        /// <summary>
        /// 仮フラグ
        /// </summary>
        [Column("KB_TEMP")]
        public string KbTemp { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string CdRtt { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime DtUketsike { get; set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime DtKenti { get; set; }

        /// <summary>
        /// 退店日時
        /// </summary>
        [Column("DT_TAITEN")]
        public DateTime DtTaiten { get; set; }

        /// <summary>
        /// 来店通知データ更新日時
        /// </summary>
        [Column("T225_DT_KOSIN")]
        public DateTime DtKosin225 { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("T225_DT_SAKUSEI")]
        public DateTime DtSakusei225 { get; set; }

    }
}