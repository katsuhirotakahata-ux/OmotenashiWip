using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9L09906Common.Constant
{
    /// <summary>
    /// L0定数クラス
    /// </summary>
    public class L0Constant
    {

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
