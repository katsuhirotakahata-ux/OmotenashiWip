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

        /// <summary>
        /// 顔写真ない時のImagePath
        /// </summary>
        public const string NO_IMAGE = "Image/Common/FaceNoImage.jpg";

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

            /// <summary>
            /// 車両画像パス基準位置設定(Apple Watch向け)
            /// </summary>
            public const string GATE_CAMERA_IMAGE_PATH_BASE_AW = "VclPicturePathAppleWatch";
        }
        #endregion

        #region WebService用定数
        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly int TRANSMISSION_DATE = 19;

            /// <summary>   
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KAISYA_CODE = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TENPO_CODE = 3;

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly int NOTIFY_VISIT_CODE = 10;

            /// <summary>
            /// 顧客ID
            /// </summary>
            public static readonly int CUSTOMER_ID = 10;

            /// <summary>
            /// 店内エリアコード
            /// </summary>
            public static readonly int TAREA_CODE = 2;

            /// <summary>
            /// 車両ID
            /// </summary>
            public static readonly int VEHICLE_ID = 10;

            /// <summary>
            /// 洗車拭上ステータスコード
            /// </summary>
            public static readonly int WASH_WIPE_STATUS_CODE = 2;

            /// <summary>
            /// 回送応対区分
            /// </summary>
            public static readonly int OPERATION_KBN = 1;

            /// <summary>
            /// スタッフコード
            /// </summary>
            public static readonly int STAFF_CODE = 6;

            /// <summary>
            /// 顧客リストの取得開始位置
            /// </summary>
            public static readonly int CUSTOMER_LIST_INDEX = 10;

            /// <summary>
            /// 顧客リスト要求数
            /// </summary>
            public static readonly int CUSTOMER_LIST_SIZE = 10;
        }

        #region 変更前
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
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 店内エリアコード
            /// </summary>
            public static readonly int TenpoAreaCode = 2;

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

        #endregion

        #region 他社向けAPI定義値
        /// <summary>
        /// 受付用退店キャンセルAPI 定義値
        /// </summary>
        public static class UketsukeTaitenCancel
        {
            //キャンセルフラグ(0:退店、1:退店キャンセル)
            public const string TAITEN = "0";
            public const string TAITEN_CANCEL = "1";
        }
        #endregion

        #endregion

        #region クエリパラメータ
        /// <summary>
        /// メイン画面のパラメータ名
        /// </summary>
        public static class QueryParams {
            /// <summary>
            /// フロアID
            /// </summary>
            public const string Floor = "Floor";
            /// <summary>
            /// レイアウトID
            /// </summary>
            public const string Layout = "Layout";
            /// <summary>
            /// タブID
            /// </summary>
            public const string Tab = "Tab";
        }
        #endregion

        #region ORACLEエラーコード
        /// <summary>
        /// ORACLEエラーコード
        /// </summary>
        public static class OracleErrCode
        {
            /// <summary>
            /// 一意制約違反
            /// </summary>
            public const string UniqueConstraint = "ORA-00001";
        }
        #endregion
    }
}
