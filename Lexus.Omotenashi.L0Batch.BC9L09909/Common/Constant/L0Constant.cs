using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9L09909Common.Constant
{
    /// <summary>
    /// L0定数クラス
    /// </summary>
    public class L0Constant
    {
        #region 設定値マスタ(TVWL003M) 定数値

        /// <summary>
        /// 設定値マスタクラス
        /// </summary>
        public static class TVWL003MConst
        {
            /// <summary>
            /// 共通の店舗コード
            /// </summary>
            public static string CommonCdTenpo = "***";

            /// <summary>
            /// L0関連設定値
            /// </summary>
            public static class L0
            {
                /// <summary>
                /// 業務ブロックコード
                /// </summary>
                public static readonly string CdGmBlock = "L00";

                /// <summary>
                /// ai21稼働開始時間
                /// </summary>
                public static class Ai21StartTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0044";
                }
            }
        }

        #endregion

        #region ai21運用情報(TVWL041T) 定数値

        /// <summary>
        /// ai21運用情報クラス
        /// </summary>
        public static class TVWL041TConst
        {
            /// <summary>
            /// オンライン稼働異常フラグ
            /// </summary>
            public static class FL_ONLN_FAIL
            {
                /// <summary>
                /// オンライン稼働異常なし(0)
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// オンライン稼働異常あり(1)
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// オンライン終日停止フラグ
            /// </summary>
            public static class FL_ONLN_STOP
            {
                /// <summary>
                /// オンライン終日停止なし(0)
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// オンライン終日停止あり(1)
                /// </summary>
                public static readonly string On = "1";
            }
        }

        #endregion

    }
}
