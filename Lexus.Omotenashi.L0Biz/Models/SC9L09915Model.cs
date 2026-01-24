using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// iPhone用_通知設定画面モデル
    /// </summary>
    public class SC9L09915Model : BaseModel
    {

        /// <summary>
        /// ログアウトメッセージ
        /// </summary>
        public string LogOutMessage { get; set; }

        /// <summary>
        /// 表示項目リセットメッセージ
        /// </summary>
        public string ResetMessage { get; set; }

        /// <summary>
        /// 通知受信カメラリセットメッセージ
        /// </summary>
        public string ResetCameraMessage { get; set; }

        //ユーザー情報
        public string KjSyainMei { get; set; }

        //蓋フラグ
        public string KbFuta { get; set; }

        // クッキー情報
        public string Cookies { get; set; }


        //Appleデバイス用通知設定情報
        public SC9L09915DisplayModel DisplayModel { get; set; } = new SC9L09915DisplayModel();

        public class SC9L09915DisplayModel
        {

            public string Id { get; set; }

        }

        /// <summary>
        /// 工程情報
        /// </summary>
        public List<SC9L09915ModelProcess> Process { get; set; } = new List<SC9L09915ModelProcess>();

        /// <summary>
        /// 初期表示情報
        /// </summary>
        public List<SC9L09915ModelInitialDisplay> InitialDisplay { get; set; } = new List<SC9L09915ModelInitialDisplay>();

        /// <summary>
        /// エリア情報一覧
        /// </summary>
        public List<SC9L09915AreaInfoData> TAreaInfo { get; set; } = new List<SC9L09915AreaInfoData>();

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態
        /// </summary>
        public List<SC9L09915WorkNotificationWatchDisplaySelectionData> WorkNotificationWatchDisplaySelection { get; set; } = new List<SC9L09915WorkNotificationWatchDisplaySelectionData>();

        /// <summary>
        /// ゲートカメラ情報
        /// </summary>
        public List<SC9L09915GateCameraData> GateCameraData { get; set; } = new List<SC9L09915GateCameraData>();

        /// <summary>
        /// 並び順情報
        /// </summary>
        public List<SC9L09915DetailSortOrderData> DetailSortOrder { get; set; } = new List<SC9L09915DetailSortOrderData>();

        /// <summary>
        /// 工程情報
        /// </summary>
        public class SC9L09915ModelProcess
        {

            /// <summary>
            /// コンストラクタ
            /// </summary>
            public SC9L09915ModelProcess()
            {
            }

            public SC9L09915ModelProcess(SC9L09915_GetProcessList_DTO dto)
            {
                CdProcess = dto.CdProcess;
                MjProcess = dto.MjProcess;
                NoDispodr = dto.NoDispodr;
                KbNotice = dto.KbNotice;
                FlSelection = dto.FlSelection;
                FlNotification = dto.FlNotification;
                FlOwnAssignedOnly = dto.FlOwnAssignedOnly;
                FlService = dto.FlService;
                FlReference = dto.FlReference;
                NoReference = dto.NoReference;
                NoSendoff = dto.NoSendoff;
                FlDefault = dto.FlDefault;
            }


            /// <summary>
            /// 工程コード
            /// </summary>
            public string CdProcess { get; set; }

            /// <summary>
            /// 工程名称
            /// </summary>
            public string MjProcess { get; set; }

            /// <summary>
            /// 表示順
            /// </summary>
            public string NoDispodr { get; set; }

            /// <summary>
            /// 通知フラグ
            /// </summary>
            public string KbNotice { get; set; }

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public string FlSelection { get; set; }

            /// <summary>
            /// 通知選択フラグ
            /// </summary>
            public string FlNotification { get; set; }

            /// <summary>
            /// 担当顧客のみ通知選択フラグ
            /// </summary>
            public string FlOwnAssignedOnly { get; set; }

            /// <summary>
            /// サービスモードフラグ
            /// </summary>
            public string FlService { get; set; }

            /// <summary>
            /// 参照のみフラグ
            /// </summary>
            public string FlReference { get; set; }

            /// <summary>
            /// 参照のみ件数
            /// </summary>
            public string NoReference { get; set; }

            /// <summary>
            /// 表示件数
            /// </summary>
            public string NoSendoff { get; set; }

            /// <summary>
            /// 初期表示設定フラグ
            /// </summary>
            public string FlDefault { get; set; }
        }

        /// <summary>
        /// 初期表示情報
        /// </summary>
        public class SC9L09915ModelInitialDisplay
        {

            /// <summary>
            /// コンストラクタ
            /// </summary>
            public SC9L09915ModelInitialDisplay()
            {
            }

            public SC9L09915ModelInitialDisplay(SC9L09915InitialData dto)
            {
                CdProcess = dto.CdProcess;
                MjProcess = dto.MjProcess;
                NoDispodr = dto.NoDispodr;
                FlDefault = dto.FlDefault;
            }

            /// <summary>
            /// 工程コード
            /// </summary>
            public string CdProcess { get; set; }

            /// <summary>
            /// 工程名称
            /// </summary>
            public string MjProcess { get; set; }

            /// <summary>
            /// 表示順
            /// </summary>
            public string NoDispodr { get; set; }

            /// <summary>
            /// 初期表示設定フラグ
            /// </summary>
            public string FlDefault { get; set; }
        }

        /// <summary>
        /// エリア情報一覧
        /// </summary>
        public class SC9L09915AreaInfoData
        {

            /// <summary>
            /// コンストラクタ
            /// </summary>
            public SC9L09915AreaInfoData()
            {
            }

            public SC9L09915AreaInfoData(SC9L09915AreaInfoDataDTO dto)
            {
                CdTarea = dto.CdTarea;
                KbnTarea = dto.KbnTarea;
                MjTAName = dto.MjTAName;
                NoDispodr = dto.NoDispodr;
                CapacityTable = dto.CapacityTable;
                EmptyTable = dto.EmptyTable;
                KbnManseki = dto.KbnManseki;
                FlSelection = dto.FlSelection;
                FlWorkNotiection = dto.FlWorNotiection;
                FlFlorMove = dto.FlFlorMove;
            }

            /// <summary>
            /// エリアコード
            /// </summary>
            public string CdTarea { get; set; }

            /// <summary>
            /// 店内エリア区分
            /// </summary>
            public string KbnTarea { get; set; }

            /// <summary>
            /// 店内エリア名称
            /// </summary>
            public string MjTAName { get; set; }

            /// <summary>
            /// 表示順序
            /// </summary>
            public decimal NoDispodr { get; set; }

            /// <summary>
            /// 容量
            /// </summary>
            public string CapacityTable { get; set; }

            /// <summary>
            /// 空き数
            /// </summary>
            public string EmptyTable { get; set; }

            /// <summary>
            /// 満席フラグ
            /// </summary>
            public string KbnManseki { get; set; }

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public string FlSelection { get; set; }

            /// <summary>
            /// 作業通知選択フラグ
            /// </summary>
            public string FlWorkNotiection { get; set; }

            /// <summary>
            /// 店内移動通知選択フラグ
            /// </summary>
            public string FlFlorMove { get; set; }
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態
        /// </summary>
        public class SC9L09915WorkNotificationWatchDisplaySelectionData
        {

            /// <summary>
            /// コンストラクタ
            /// </summary>
            public SC9L09915WorkNotificationWatchDisplaySelectionData()
            {
            }

            public SC9L09915WorkNotificationWatchDisplaySelectionData(SC9L09915WorkNotificationWatchDisplaySelectionDTO dto)
            {
                CdWorkNoti = dto.CdWorkNoti;
                FlSelect = dto.FlSelect;
                FlSmbServ = dto.FlSmbServ;
                FlWash = dto.FlWash;
                FlOwnAsgOnly = dto.FlOwnAsgOnly;
            }

            /// <summary>
            /// 作業通知コード
            /// </summary>
            public string CdWorkNoti { get; set; }

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public string FlSelect { get; set; }

            /// <summary>
            /// SMBサービス通知選択フラグ
            /// </summary>
            public string FlSmbServ { get; set; }

            /// <summary>
            /// 洗車通知選択フラグ
            /// </summary>
            public string FlWash { get; set; }

            /// <summary>
            /// 担当顧客のみ通知選択フラグ
            /// </summary>
            public string FlOwnAsgOnly { get; set; }
        }

        /// <summary>
        /// ゲートカメラ情報
        /// </summary>
        public class SC9L09915GateCameraData
        {

            /// <summary>
            /// コンストラクタ
            /// </summary>
            public SC9L09915GateCameraData()
            {
            }

            public SC9L09915GateCameraData(SC9L09915GateCameraDataDTO dto)
            {
                CdGcamera = dto.CdGcamera;
                MjGcameranm = dto.MjGcameranm;
                NoDispodr = dto.NoDispodr;
                CdParea = dto.CdParea;
                FlSelection = dto.FlSelection;
            }

            /// <summary>
            /// ゲートカメラコード
            /// </summary>
            public string CdGcamera { get; set; }

            /// <summary>
            /// ゲートカメラ名称
            /// </summary>
            public string MjGcameranm { get; set; }

            /// <summary>
            /// 表示順
            /// </summary>
            public decimal NoDispodr { get; set; }

            /// <summary>
            /// 駐車場エリアコード
            /// </summary>
            public string CdParea { get; set; }

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public string FlSelection { get; set; }
        }

        /// <summary>
        /// 並び順情報
        /// </summary>
        public class SC9L09915DetailSortOrderData
        {

            /// <summary>
            /// コンストラクタ
            /// </summary>
            public SC9L09915DetailSortOrderData()
            {
            }

            public SC9L09915DetailSortOrderData(SC9L09915DetailDataDTO dto)
            {
                CdDetail = dto.CdDetail;
                MjDetail = dto.MjDetail;
                NuDispordr = dto.NuDispordr;
            }

            /// <summary>
            /// 詳細ID
            /// </summary>
            public string CdDetail { get; set; }

            /// <summary>
            /// 詳細名
            /// </summary>
            public string MjDetail { get; set; }

            /// <summary>
            /// 表示順
            /// </summary>
            public string NuDispordr { get; set; }
        }
    }
}