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
    public class Constant
    {

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class EXIT_CODE
        {

            /// <summary>
            /// 正常終了: 0
            /// </summary>
            public static readonly Int32 SUCCESS = 0;

            /// <summary>
            /// 実行ﾊﾟﾗﾒｰﾀ不足: 1000
            /// </summary>
            public static readonly Int32 PARAMETER_NONE_ERR = 1000;

            /// <summary>
            /// 設定値不足: 2000
            /// </summary>
            public static readonly Int32 CONFIG_NONE_ERR = 2000;

            /// <summary>
            /// 設定値不正: 3000
            /// </summary>
            public static readonly Int32 CONFIG_INVALID_ERR = 3000;

            /// <summary>
            /// ai21データ不足: 4000
            /// </summary>
            public static readonly Int32 Ai21_NO_RECORD_ERR = 4000;

            /// <summary>
            /// ai21データ不正: 4010
            /// </summary>
            public static readonly Int32 Ai21_PING_VALUE_ERR = 4010;

            /// <summary>
            /// InternalError: 9999
            /// </summary>
            public static readonly Int32 SYSTEM_ERR = 9999;

        }

        /// <summary>
        /// エラー詳細コード
        /// </summary>
        public static class ERR_DETAIL
        {
            /// <summary>
            /// パラメータ：外部バッチの相対パス
            /// </summary>
            public static readonly Int32 RELATIVE_BATCH_PATH = 1;
        }

        /// <summary>
        /// ai21運用情報クラス
        /// </summary>
        public static class TVWL041TConst
        {

            /// <summary>
            /// システム区分　01：ai21
            /// </summary>
            public static string KB_SYSTEM_AI21 = "01";

            /// <summary>
            /// オンライン稼働異常フラグ
            /// </summary>
            public static class FL_ONLN_FAIL
            {
                /// <summary>
                /// 疎通OK：0
                /// </summary>
                public static readonly string OK = "0";

                /// <summary>
                /// 疎通NG：1
                /// </summary>
                public static readonly string NG = "1";
            }
        }

        /// <summary>
        /// 設定値マスタ
        /// </summary>
        public static class TVWL003MConst
        {

            /// <summary>
            /// 共通設定：会社コード：**
            /// </summary>
            public const string COMMON_CD_KAISYA = "**";

            /// <summary>
            /// 共通設定：店舗コード：***
            /// </summary>
            public const string COMMON_CD_TENPO = "***";

            /// <summary>
            /// 業務ブロック:S0
            /// </summary>
            public const string CD_GMBLOCK_L0 = "L00";

            /// <summary>
            /// 設定値コード
            /// </summary>
            public static class CD_SETTING
            {
                /// <summary>
                /// ai21稼働判定-閾値(分)
                /// </summary>
                public const string AI21_RUNS_THRESHOLD = "0047";
            }
        }
    }
}
