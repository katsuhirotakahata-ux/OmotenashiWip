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
    }
}
