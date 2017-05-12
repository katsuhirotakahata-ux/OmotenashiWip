
namespace Lexus.Omotenashi.Common.Constant
{
    /// <summary>
    /// L1定数クラス
    /// </summary>
    public class L1Constant
    {
        #region 予約予定リスト(TVWL101T) 定数値

        /// <summary>
        /// 予約予定リストクラス
        /// </summary>
        public static class TVWL101TConst
        {

            /// <summary>
            /// ステータスコード
            /// </summary>
            public static class CD_STATUS
            {
                /// <summary>
                /// 未来店
                /// </summary>
                public static readonly string NonVisit = "01";

                /// <summary>
                /// 来店中
                /// </summary>
                public static readonly string ComingStore = "02";

                /// <summary>
                /// 退店済
                /// </summary>
                public static readonly string Leaving = "03";
            }

            /// <summary>
            /// 誕生日フラグ
            /// </summary>
            public static class KB_EXTBIRTH
            {
                /// <summary>
                /// 無
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// 有
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// eケアフラグ
            /// </summary>
            public static class KB_EXTECARE
            {
                /// <summary>
                /// 無
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// 有
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// VIPフラグ
            /// </summary>
            public static class KB_EXTVIP
            {
                /// <summary>
                /// 無
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// 有
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// L予約フラグ
            /// </summary>
            public static class KB_LYOYAKU
            {
                /// <summary>
                /// SMB
                /// </summary>
                public static readonly string Smb = "0";

                /// <summary>
                /// おもてなし（予約）
                /// </summary>
                public static readonly string OmotenashiReservation = "1";

                /// <summary>
                /// おもてなし（実績）
                /// </summary>
                public static readonly string OmotenashiResult = "2";
            }

            /// <summary>
            /// 削除フラグ
            /// </summary>
            public static class KB_DELETE
            {
                /// <summary>
                /// 未削除
                /// </summary>
                public static readonly string UnDelete = "0";

                /// <summary>
                /// 削除済み
                /// </summary>
                public static readonly string Delete = "1";
            }
        }

        #endregion

    }
}
