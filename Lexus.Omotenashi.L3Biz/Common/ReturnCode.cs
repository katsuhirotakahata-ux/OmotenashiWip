using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Common
{
    /// <summary>
    /// リターンコード定義
    /// </summary>
    public class ReturnCode
    {
        /// <summary>
        /// 正常終了
        /// </summary>
        public const int SUCCESS = 0;

        /// <summary>
        /// XMLエラー
        /// </summary>
        public const int ERR_XML = -1;

        /// <summary>
        /// 項目必須エラー 
        /// </summary>
        public const int ERR_ARG = 1000;

        /// <summary>
        /// 設定値未設定エラー
        /// </summary>
        public const int ERR_SETTING = 1001;

        /// <summary>
        /// 項目型エラー 
        /// </summary>
        public const int ERR_TYPE = 2000;

        /// <summary>
        /// 項目サイズエラー
        /// </summary>
        public const int ERR_SIZE = 3000;

        /// <summary>
        /// 値チェックエラー
        /// </summary>
        public const int ERR_VALUE = 4000;

        /// <summary>
        /// モジュール固有エラー
        /// </summary>
        public const int ERR_MODULE = 5000;

        /// <summary>
        /// データ存在エラー 
        /// </summary>
        public const int ERR_NOT_EXISTS = 1100;

        /// <summary>
        /// データ更新エラー
        /// </summary>
        public const int ERR_DB_UPDATE = 9000;  //TODO 廃止？
        public const int ERR_DB_UPDATE_L301M = 9061;
        public const int ERR_DB_UPDATE_L303M = 9062;
        public const int ERR_DB_UPDATE_L306M = 9063;

        public const int ERR_DB_UPDATE_L310T = 9001;
        public const int ERR_DB_UPDATE_L301T = 9002;
        public const int ERR_DB_UPDATE_L311T = 9003;
        public const int ERR_DB_UPDATE_L302T = 9004;
        public const int ERR_DB_UPDATE_L303T = 9005;
        public const int ERR_DB_UPDATE_L306T = 9008;
        public const int ERR_DB_UPDATE_L307T = 9009;
        public const int ERR_DB_UPDATE_L308T = 9010;
        public const int ERR_DB_UPDATE_L309T = 9011;

        /// <summary>
        /// データ重複エラー
        /// </summary>
        public const int ERR_DB_DUPLICATE = 9100;

        /// <summary>
        /// シーケンスチェックエラー
        /// </summary>
        public const int ERR_SEQUENCE = 9300;
    }
}
