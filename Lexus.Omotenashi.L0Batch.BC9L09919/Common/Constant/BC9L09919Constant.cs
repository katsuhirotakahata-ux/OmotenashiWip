using System;

namespace Lexus.Omotenashi.BC9L09919Common.Constant
{
    /// <summary>
    /// BC9L09919定数クラス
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
            /// AzureテナントID定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_AZURE_TENANT_ID = 2001;

            /// <summary>
            /// AzureクライアントID定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_AZURE_CLIENT_ID = 2002;

            /// <summary>
            /// Azureストレージアカウント定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_AZURE_STORAGE_ACCOUNT = 2003;

            /// <summary>
            /// Azure証明書定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_AZURE_CERTIFICATE_PATH = 2004;

            /// <summary>
            /// PubSub REST APIのID
            /// </summary>
            public static readonly Int32 NO_CONFIG_REST_API_ID = 2005;

            /// <summary>
            /// PubSub REST APIのURL
            /// </summary>
            public static readonly Int32 NO_CONFIG_REST_API_URL = 2006;

            /// <summary>
            /// 差分重複期間(分)
            /// </summary>
            public static readonly Int32 NO_CONFIG_DUP_FETCH_MINUTES = 2007;

            /// <summary>
            /// 差分重複期間(分)
            /// </summary>
            public static readonly Int32 NO_CONFIG_TIMEOUT_MINTUTES = 2008;

            /// <summary>
            /// 多重度定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_MAX_TASK_ERR = 2009;

            /// <summary>
            /// 販売店定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_DIR_ERR = 2010;

            /// <summary>
            /// 販売店グループ定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_DIRG_ERR = 2011;

            /// <summary>
            /// テーブル定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_TBL_ERR = 2012;

            /// <summary>
            /// テーブルグループ定義エラー
            /// </summary>
            public static readonly Int32 NO_CONFIG_TBLG_ERR = 2013;

            /// <summary>
            /// 前回取込日時未登録
            /// </summary>
            public static readonly Int32 NO_CONFIG_LAST_IMPORT_ERR = 2014;

            /// <summary>
            /// Azure認証エラー
            /// </summary>
            public static readonly Int32 AZURE_AUTH_ERR = 3000;

            /// <summary>
            /// PubSub APIエラー
            /// </summary>
            public static readonly Int32 PUBSUB_API_ERR = 5000;

            /// <summary>
            /// 差分データ取込エラー
            /// </summary>
            public static readonly Int32 IMPORT_DB_ERR = 6000;

            /// <summary>
            /// タイムアウトエラー
            /// </summary>
            public static readonly Int32 TIMEOUT_ERR = 9000;
        } 
    }
}
