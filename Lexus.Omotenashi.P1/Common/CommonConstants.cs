using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OmotenashiPortalSite.Common
{
    public static class CommonConstants
    {
        /// <summary>
        /// ダウンロードファイル区分
        /// </summary>
        public static class KbDonwloadFile
        {
            /// <summary>帳票</summary>
            public static readonly string TYOUHYOU = "1";

            /// <summary>マニュアル</summary>
            public static readonly string MANUAL = "2";

            /// <summary>通知</summary>
            public static readonly string TUTI = "3";

            /// <summary>その他</summary>
            public static readonly string OTHER = "5";
        }

        /// <summary>
        /// フラグ
        /// </summary>
        public static class FLG
        {
            /// <summary>OFF</summary>
            public static readonly string OFF = "0";

            /// <summary>ON</summary>
            public static readonly string ON = "1";
        }

        /// <summary>
        /// 対象端末フラグ
        /// </summary>
        public static class Taisyo_FLG
        {
            /// <summary>OFF</summary>
            public static readonly string OFF = "‐";

            /// <summary>ON</summary>
            public static readonly string ON = "〇";
        }

        /// <summary>
        /// 画面情報
        /// </summary>
        public static class GamenInfo
        {
            /// <summary>ポータルホーム</summary>
            public static readonly string HOME = "Home";

            /// <summary>申請書類ダウンロード</summary>
            public static readonly string DOWNLOADFILELIST = "DownloadFileList";

            /// <summary>マニュアルダウンロード</summary>
            public static readonly string DOWNLOADMANUAL = "DownloadManual";
        }

    }
}