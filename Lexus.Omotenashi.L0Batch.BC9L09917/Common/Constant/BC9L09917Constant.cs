using System;

namespace Lexus.Omotenashi.BC9L09917Common.Constant
{
    /// <summary>
    /// BC9L09917定数クラス
    /// </summary>
    public class Constant
    {

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class EXIT_CODE
        {
            internal enum ExitCode
            {
                Success = 0,
                Failed = -1,
                DuplicateDlrError = 1001,
                DuplicatefuncIdError = 1002,
                RequiredfuncIdError = 1003,
                NoConfigfuncIdgError = 2001,
                NoConfigDlrError = 2002,
                NoConfigDlrgError = 2003,
                NoConfigMaxTaskError = 2004,
                NoConfigFuncPathError = 2005,
                FuncAccessError = 3000,
            }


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
            /// 機能IDパラメータ重複エラー
            /// </summary>
            public static readonly Int32 DUP_FUNCID_ERR = 1002;

            /// <summary>
            /// 機能IDパラメータ必須エラー
            /// </summary>
            public static readonly Int32 REQ_FUNCID_ERR = 1003;

            /// <summary>
            /// 機能IDグループ定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_FUNCIDG_ERR = 2001;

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
            /// 実行パス未定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_FUNC_PATH_ERR = 2005;

            /// <summary>
            /// 実行ファイルアクセスエラー
            /// </summary>
            public static readonly Int32 FUNC_ACCESS_ERR = 3000;
        } 
    }
}
