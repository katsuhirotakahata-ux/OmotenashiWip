using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Common
{
    /// <summary>
    /// プログラム定数
    /// </summary>
    public static class PgConst
    {
        #region 共通
        /// <summary>
        /// 人・車管理システム
        /// </summary>
        public const string L03 = "L03";

        #endregion

        #region アプリケーション設定
        public static class AppSettings
        {
            /// <summary>
            /// 顔画像パス基準位置設定
            /// </summary>
            public const string FACE_CAMERA_IMAGE_PATH_BASE = "FacePicturePath";

            /// <summary>
            /// 顔画像パス基準位置設定(Apple Watch向け)
            /// </summary>
            public const string FACE_CAMERA_IMAGE_PATH_BASE_AW = "FacePicturePathAppleWatch";
        }
        #endregion

        public static class Vehicle
        {
            public static class StatusString
            {
                /// <summary>
                /// 不明
                /// </summary>
                public static string NONE { get { return "　"; } }
                /// <summary>
                /// 納車
                /// </summary>
                public static string DELIVERY { get { return "納"; } }
                /// <summary>
                /// 外出中
                /// </summary>
                public static string OUTSIDE { get { return "外"; } }
                /// <summary>
                /// 待ち
                /// </summary>
                public static string WAIT { get { return "待"; } }
                /// <summary>
                /// 預かり
                /// </summary>
                public static string KEEP { get { return "預"; } }
            }
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class XmlItemSize
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly int TransmissionDate = 19;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly int NotifyVisitCode = 10;

            /// <summary>
            /// 回送応対区分
            /// </summary>
            public static readonly int OperationKbn = 1;

            /// <summary>
            /// お出迎えスタッフコード
            /// </summary>
            public static readonly int WelcomeStaffCode = 6;

            /// <summary>
            /// 車両ID
            /// </summary>
            public static readonly int VehicleCode = 10;
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class XmlItemID
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly string TransmissionDate = "001";

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly string KaisyaCode = "002";

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string TenpoCode = "003";

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly string NotifyVisitCode = "004";

            /// <summary>
            /// 車両ID
            /// </summary>
            public static readonly string VehicleCode = "005";

            /// <summary>
            /// お出迎えスタッフコード
            /// </summary>
            public static readonly string WelcomeStaffCode = "006";

            /// <summary>
            /// 回送応対区分
            /// </summary>
            public static readonly string OperationKbn = "007";

        }
    }
}
