using System;

namespace Lexus.Omotenashi.BC9L09918Common.Constant
{
    /// <summary>
    /// BC9L09918定数クラス
    /// </summary>
    public class Constant
    {

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class EXIT_CODE
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            public static readonly Int32 SUCCESS = 0;

            /// <summary>
            /// 異常終了
            /// </summary>
            public static readonly Int32 SYSTEM_ERR = -1;
            
            /// <summary>
            /// 販売店パラメータ重複エラー
            /// </summary>
            public static readonly Int32 DUP_DLR_ERR = 1001;
            
            /// <summary>
            /// テーブルパラメータ重複エラー
            /// </summary>
            public static readonly Int32 DUP_TBL_ERR = 1002;

            /// <summary>
            /// テーブルグループ定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_TBLG_ERR = 2001;

            /// <summary>
            /// 販売店定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_DIR_ERR = 2002;

            /// <summary>
            /// 販売店グループ定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_DIRG_ERR = 2003;

            /// <summary>
            /// 多重度定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_MAX_TASK_ERR = 2004;

            /// <summary>
            /// テーブル定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_TBL_ERR = 2005;

            /// <summary>
            /// 実行ファイルアクセスエラー
            /// </summary>
            public static readonly Int32 FUNC_ACCESS_ERR = 3000;
        } 
    }
}
