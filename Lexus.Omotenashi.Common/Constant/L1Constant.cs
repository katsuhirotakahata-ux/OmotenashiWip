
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

                /// <summary>
                /// 削除済
                /// </summary>
                public static readonly string Delete = "04";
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

            /// <summary>
            /// 洗車区分
            /// </summary>
            public static class KB_SENSHA
            {
                /// <summary>
                /// 洗車なし
                /// </summary>
                public static readonly string SenshaNasi = "0";

                /// <summary>
                /// 洗車あり
                /// </summary>
                public static readonly string SenshaAri = "1";

                /// <summary>
                /// エンジニア洗車
                /// </summary>
                public static readonly string EnjiniaSensha = "2";
            }

            /// <summary>
            /// 登録元区分
            /// </summary>
            public static class KB_TOROKMOT
            {
                /// <summary>
                /// SMB
                /// </summary>
                public static readonly string SMB = "01";

                /// <summary>
                /// 現行i-CROP-J
                /// </summary>
                public static readonly string CurrentICJ = "02";

                /// <summary>
                /// 次期i-CROP-J
                /// </summary>
                public static readonly string NextICJ = "03";

                /// <summary>
                /// おもてなし
                /// </summary>
                public static readonly string Omotenashi = "04";

                /// <summary>
                /// ローカルシステム（CST等）
                /// </summary>
                public static readonly string LocalSystem = "05";
            }
        }

        /// <summary>
        /// 施設予約クラス
        /// </summary>
        public static class TVWL110MConst
        {

            /// <summary>
            /// 施設区分
            /// </summary>
            public static class KB_SISETU
            {
                /// <summary>
                /// 試乗車
                /// </summary>
                public static readonly string TestDrive = "10";

                /// <summary>
                /// 納車
                /// </summary>
                public static readonly string Delivery = "20";

                /// <summary>
                /// L利用
                /// </summary>
                public static readonly string UseLounge = "30";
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

        #region 来店目的名称変換マスタDB(TVWL103M) 定数値
        /// <summary>
        /// 来店目的名称変換マスタDB定数クラス
        /// </summary>
        public static class TVWL103MConst
        {
            /// <summary>
            /// 定点整備コード
            /// </summary>
            public static class CD_TEITENSB
            {
                /// <summary>
                /// 未設定
                /// </summary>
                public static readonly string NotSet = "-    ";
            }

            /// <summary>
            /// ＤＵＯ区分
            /// </summary>
            public static class KB_DUO
            {
                /// <summary>
                /// 未設定
                /// </summary>
                public static readonly string NotSet = "-";
            }

            /// <summary>
            /// ＳＭＢ商品番号
            /// </summary>
            public static class NO_SYOHIN
            {
                /// <summary>
                /// 未設定
                /// </summary>
                public static readonly int NotSet = 0;
            }
        }
        #endregion
    }
}
