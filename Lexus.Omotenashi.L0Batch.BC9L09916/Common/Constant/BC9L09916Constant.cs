using System;

namespace Lexus.Omotenashi.BC9L09916Common.Constant
{
    /// <summary>
    /// BC9L09916定数クラス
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
                ParamFormatError = 1000,
                DuplicateDlrError = 2001,
                DuplicateTblError = 2002,
                DuplicateTimeError = 2003,
                NoConfigDlrError = 3001,
                NoConfigDlrgError = 3002,
                NoConfigTblError = 3003,
                NoConfigTblgError = 3004,
                NoConfigMaxTaskError = 3005,
                NoConfigSqlError = 3006,
                NoConfigPkError = 3007,
                NoConfigCdKaisyaError = 3008,
                FuriwakeApiError = 4000,
                WorkTblInsertError = 5000,
                HaramotiTblInsertError = 6000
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
            /// 引数不正エラー
            /// </summary>
            public static readonly Int32 PARAM_FORMAT_ERR =1000;
            
            /// <summary>
            /// 販売店パラメータ重複エラー
            /// </summary>
            public static readonly Int32 DUP_DLR_ERR = 2001;
            
            /// <summary>
            /// テーブルパラメータ重複エラー
            /// </summary>
            public static readonly Int32 DUP_TBL_ERR = 2002;

            /// <summary>
            /// 時間パラメータ重複エラー
            /// </summary>
            public static readonly Int32 DUP_TIME_ERR = 2003;

            /// <summary>
            /// 販売店定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_DIR_ERR = 3001;

            /// <summary>
            /// 販売店グループ定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_DIRG_ERR = 3002;

            /// <summary>
            /// テーブルID定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_TBL_ERR = 3003;

            /// <summary>
            /// テーブルIDグループ定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_TBLG_ERR = 3004;

            /// <summary>
            /// 多重度定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_MAX_TASK_ERR = 3005;

            /// <summary>
            /// 抽出SQL定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_SQL_ERR = 3006;

            /// <summary>
            /// 主キー定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_PK_ERR = 3007;

            /// <summary>
            /// 会社コード取得エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_CD_KAISYA = 3008;

            /// <summary>
            /// 更新日カラム定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_KOSIN= 3009;

            /// <summary>
            /// ふりわけくんAPIエラー
            /// </summary>
            public static readonly Int32 FURIWAKE_API_ERR = 4000;

            /// <summary>
            /// ワークテーブル登録エラー
            /// </summary>
            public static readonly Int32 WORK_TBL_INSERT_ERR = 5000;

            /// <summary>
            /// ワークテーブル登録エラー
            /// </summary>
            public static readonly Int32 HARAMOTI_TBL_INSERT_ERR = 6000;
        }

        
    }
}
