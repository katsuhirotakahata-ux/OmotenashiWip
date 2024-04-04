using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO.IC9L30331
{
    /// <summary>
    /// 作業通知別ウォッチ表示選択状態を保持するデータクラス
    /// </summary>
    public class IC9L30331WorkNotificationWatchDisplaySelectionDTO
    {
        /// <summary>
        /// 作業通知コード
        /// </summary>
        [Column("CD_WORKNOTI")]
        public string CdWorkNoti { get; set; }

        /// <summary>
        /// 選択フラグ
        /// </summary>
        [Column("FL_SELECT")]
        public string FlSelect { get; set; }

        /// <summary>
        /// SMBサービス通知選択フラグ
        /// </summary>
        [Column("FL_SMBSERV")]
        public string FlSmbServ { get; set; }

        /// <summary>
        /// 洗車通知選択フラグ
        /// </summary>
        [Column("FL_WASH")]
        public string FlWash { get; set; }

        /// <summary>
        /// 担当顧客のみ通知選択フラグ
        /// </summary>
        [Column("FL_OWNASGONLY")]
        public string FlOwnAsgOnly { get; set; }

    }
}