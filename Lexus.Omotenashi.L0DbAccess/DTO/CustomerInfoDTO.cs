using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 顧客情報を保持するデータクラス
    /// </summary>
    public class CustomerInfoDTO
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string CustomerID { get; set; }

        /// <summary>
        /// 担当SC名
        /// </summary>
        [Column("KJ_TANSCMEI")]
        public string TantoSCMei { get; set; }

        /// <summary>
        /// 担当TS名
        /// </summary>
        [Column("KJ_MEKA")]
        public string TantoTSMei { get; set; }

        /// <summary>
        /// 担当SCコード
        /// </summary>
        [Column("CD_STAFF")]
        public string TantoSCCd { get; set; }

        /// <summary>
        /// 特記事項
        /// </summary>
        [Column("TOKKIJIKO")]
        public string TokkiJiko { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string Ryui { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        [Column("MJ_SNTAGYME")]
        public string Goyomei { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        [Column("MJ_MOUSI")]
        public string MjMemo { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MokutekiMei { get; set; }

        /// <summary>
        /// 呈茶メモ
        /// </summary>
        [Column("MJ_RTMEMO")]
        public string RTMemo { get; set; }

        /// <summary>
        /// 車両名
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 車両カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("TM_YOTEI")]
        public string TmYoyaku { get; set; }

        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string Mokuteki { get; set; }

        /// <summary>
        /// 作業完了年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string DdSgyoend { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string TmSgyoend { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string KbUmatigaisyutu { get; set; }

        /// <summary>
        /// 休憩外出区分
        /// </summary>
        [Column("FG_KYUKEIGAISYUTU")]
        public string FgKyukeigaisyutu { get; set; }

        /// <summary>
        /// 戻り予定年月日
        /// </summary>
        [Column("DD_UMODORI")]
        public string DdUmodori { get; set; }

        /// <summary>
        /// 戻り予定時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string TmUmodori { get; set; }

        /// <summary>
        /// 引渡日時(受付)
        /// </summary>
        [Column("DD_UHKYOTEI")]
        public string DdUHkyotei { get; set; }

        /// <summary>
        /// 引渡時間(受付)
        /// </summary>
        [Column("TM_UHKYOTEI")]
        public string TmUHkyotei { get; set; }

    }
}
