using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 工程情報DTO
    /// </summary>
    public class SC9L09915_GetProcessList_DTO
    {
        /// <summary>
        /// 工程コード
        /// </summary>
        [Column("CD_PROCESS")]
        public string CdProcess { get; set; }

        /// <summary>
        /// 工程名称
        /// </summary>
        [Column("MJ_PROCESS")]
        public string MjProcess { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public string NoDispodr { get; set; }

        /// <summary>
        /// 通知フラグ
        /// </summary>
        [Column("KB_NOTICE")]
        public string KbNotice { get; set; }

        /// <summary>
        /// 選択フラグ
        /// </summary>
        [Column("FL_SELECT")]
        public string FlSelection { get; set; }

        /// <summary>
        /// 通知選択フラグ
        /// </summary>
        [Column("FL_NOTI")]
        public string FlNotification { get; set; }

        /// <summary>
        /// 担当顧客のみ通知選択フラグ
        /// </summary>
        [Column("FL_OWNASGONLY")]
        public string FlOwnAssignedOnly { get; set; }

        /// <summary>
        /// サービスモードフラグ
        /// </summary>
        [Column("FL_SERVICE")]
        public string FlService { get; set; }

        /// <summary>
        /// 参照のみフラグ
        /// </summary>
        [Column("FL_REFERENCE")]
        public string FlReference { get; set; }

        /// <summary>
        /// 参照のみ件数
        /// </summary>
        [Column("NO_REFERENCE")]
        public string NoReference { get; set; }

        /// <summary>
        /// 表示件数
        /// </summary>
        [Column("NO_SENDOFF")]
        public string NoSendoff { get; set; }

        /// <summary>
        /// 初期表示設定フラグ
        /// </summary>
        [Column("FL_DEFAULT")]
        public string FlDefault { get; set; }
    }

    /// <summary>
    /// 初期表示情報DTO
    /// </summary>
    public class SC9L09915InitialData
    {
        /// <summary>
        /// 工程コード
        /// </summary>
        [Column("CD_PROCESS")]
        public string CdProcess { get; set; }

        /// <summary>
        /// 工程名称
        /// </summary>
        [Column("MJ_PROCESS")]
        public string MjProcess { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public string NoDispodr { get; set; }

        /// <summary>
        /// 初期表示設定フラグ
        /// </summary>
        [Column("FL_DEFAULT")]
        public string FlDefault { get; set; }
    }

    /// <summary>
    /// エリア情報一覧DTO
    /// </summary>
    public class SC9L09915AreaInfoDataDTO
    {
        /// <summary>
        /// エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string KbnTarea { get; set; }

        /// <summary>
        /// 店内エリア名称
        /// </summary>
        [Column("MJ_TANAME")]
        public string MjTAName { get; set; }

        /// <summary>
        /// 表示順序
        /// </summary>
        [Column("NU_DSPORDRA")]
        public decimal NoDispodr { get; set; }

        /// <summary>
        /// 容量
        /// </summary>
        [Column("CAPACITY_TABLE")]
        public string CapacityTable { get; set; }

        /// <summary>
        /// 空き数
        /// </summary>
        [Column("EMPTY_TABLE")]
        public string EmptyTable { get; set; }

        /// <summary>
        /// 満席フラグ
        /// </summary>
        [Column("KB_MANSEKI")]
        public string KbnManseki { get; set; }

        /// <summary>
        /// 選択フラグ
        /// </summary>
        [Column("FL_SELECT")]
        public string FlSelection { get; set; }

        /// <summary>
        /// 作業通知選択フラグ
        /// </summary>
        [Column("FL_WORKNOTI")]
        public string FlWorNotiection { get; set; }

        /// <summary>
        /// 店内移動通知選択フラグ
        /// </summary>
        [Column("FL_FLOORMOVE")]
        public string FlFlorMove { get; set; }

    }

    /// <summary>
    /// 作業通知別ウォッチ表示選択状態DTO
    /// </summary>
    public class SC9L09915WorkNotificationWatchDisplaySelectionDTO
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

    /// <summary>
    /// ゲートカメラ情報DTO
    /// </summary>
    public class SC9L09915GateCameraDataDTO
    {
        /// <summary>
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GCAMERA")]
        public string CdGcamera { get; set; }

        /// <summary>
        /// ゲートカメラ名称
        /// </summary>
        [Column("MJ_GCAMERANM")]
        public string MjGcameranm { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public decimal NoDispodr { get; set; }

        /// <summary>
        /// 駐車場エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdParea { get; set; }

        /// <summary>
        /// 選択フラグ
        /// </summary>
        [Column("FL_SELECT")]
        public string FlSelection { get; set; }
    }

    /// <summary>
    /// 詳細並び順情DTO
    /// </summary>
    public class SC9L09915DetailDataDTO
    {
        /// <summary>
        /// 詳細ID
        /// </summary>
        [Column("CD_DETAIL")]
        public string CdDetail { get; set; }

        /// <summary>
        /// 詳細名
        /// </summary>
        [Column("MJ_DETAIL")]
        public string MjDetail { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NU_DISPORDR")]
        public string NuDispordr { get; set; }
    }
}
