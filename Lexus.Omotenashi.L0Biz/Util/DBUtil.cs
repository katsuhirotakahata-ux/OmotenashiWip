using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Util
{
    /// <summary>
    /// DB系ユーティリティクラス
    /// </summary>
    public static class DBUtil
    {
        #region 非公開定数

        /// <summary>
        /// トランザクションのロックによるタイムアウトで発生するエラーコード
        /// </summary>
        private const string ERR_CD_TRANSACTION_TIMEOUT = "ORA-02049";

        #endregion

        #region 公開関数

        /// <summary>
        /// 例外がトランザクションのロックによるタイムアウトであるかをチェックする
        /// </summary>
        /// <param name="exMessage">チェック対象の例外メッセージ</param>
        /// <returns>チェック結果(true：トランザクションのロックによるタイムアウトである)</returns>
        /// <remarks>Exceptionメッセージに"ORA-02049"が含まれているかでチェックする</remarks>
        public static bool IsTransactionTimeoutException(string exMessage)
        {
            if (exMessage != null && exMessage.Contains(ERR_CD_TRANSACTION_TIMEOUT))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 例外がトランザクションのロックによるタイムアウトであるかをチェックする
        /// </summary>
        /// <param name="ex">チェック対象の例外</param>
        /// <returns>チェック結果(true：トランザクションのロックによるタイムアウトである)</returns>
        /// <remarks>Exceptionメッセージに"ORA-02049"が含まれているかでチェックする</remarks>
        public static bool IsTransactionTimeoutException(Exception ex)
        {
            string exMessage;
            return IsTransactionTimeoutException(ex, out exMessage);
        }

        /// <summary>
        /// 例外がトランザクションのロックによるタイムアウトであるかをチェックする
        /// </summary>
        /// <param name="ex">チェック対象の例外</param>
        /// <param name="exMessage">
        ///     戻り値がtrueである場合：トランザクションのロックによるタイムアウトのエラーメッセージ
        ///     戻り値がfalseである場合：null
        /// </param>
        /// <returns>チェック結果(true：トランザクションのロックによるタイムアウトである)</returns>
        /// <remarks>Exceptionメッセージに"ORA-02049"が含まれているかでチェックする</remarks>
        public static bool IsTransactionTimeoutException(Exception ex, out string exMessage)
        {
            // 引数チェック
            if (ex == null)
            {
                exMessage = null;
                return false;
            }

            // Exceptionメッセージのチェック
            if (IsTransactionTimeoutException(ex.Message))
            {
                exMessage = ex.Message;
                return true;
            }

            var innerEx = ex.InnerException;

            if (innerEx != null)
            {
                // Exceptionを格納している場合は再帰的にチェック
                return IsTransactionTimeoutException(innerEx, out exMessage);
            }

            exMessage = null;
            return false;
        }

        #endregion
    }
}
