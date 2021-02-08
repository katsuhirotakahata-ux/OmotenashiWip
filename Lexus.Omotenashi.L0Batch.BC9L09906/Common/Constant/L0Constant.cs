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
        /// ログの頭に付ける
        /// </summary>
        public static readonly string LOG_PREFIX = "ai21非稼働状態制御(取込) ";

        /// <summary>
        /// ai21運用情報クラス
        /// </summary>
        public static class TVWL041TConst
        {
            /// <summary>
            /// システム区分ai21
            /// </summary>
            public static readonly string KB_SYSTEM_AI21 = "01";

            /// <summary>
            /// オンライン稼働異常フラグ
            /// </summary>
            public static class FL_ONLN_FAIL
            {
                /// <summary>
                /// ai21疎通OK(0)
                /// </summary>
                public static readonly string OK = "0";

                /// <summary>
                /// ai21疎通NG(1)
                /// </summary>
                public static readonly string NG = "1";
            }
        }

        #endregion

    }
}
