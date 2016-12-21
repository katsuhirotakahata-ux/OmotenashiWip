using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L3Biz.Common
{
    /// <summary>
    /// ログ出力ユーティリティ
    /// </summary>
    public static class LogUtil
    {
        public enum ERR_CODE 
        {
            OK = 0,
            XML = -1,
            ARG = 1000,
            TYPE = 2000,
            SIZE = 3000,
            VALUE = 4000,
            MODULE = 5000,
            NOT_EXISTS = 1100,
            DB_UPDATE = 9000,
            DB_DUPLICATE = 9100,
            SEQUENCE = 9300,
            PUSH = 9400
        }

        #region 共通メッセージ
        /// <summary>
        /// 汎用メッセージ
        /// </summary>
        /// <param name="UserId">端末ID</param>
        /// <param name="optMsg">追加メッセージ</param>
        /// <returns></returns>
        public static string CreateCommonMsg(string funcId, string userId, string argMsg)
        {
            return CommonMsg(funcId, userId) + "," + argMsg;
        }

        /// <summary>
        /// 例外時のエラーメッセージ表示(Exception)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="userId"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string CreateCommonErrMsg(string funcId, string userId, Exception ex)
        {
            return String.Format("{0}, ErrMsg:{1}, StackTrace:{2}", CommonMsg(funcId, userId), ex.Message, ex.StackTrace);
        }

        /// <summary>
        /// 例外時のエラーメッセージ表示(ApplicationException)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="userId"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string CreateCommonErrMsg(string funcId, string userId, ApplicationException ex)
        {
            return String.Format("{0}, ErrMsg:{1}, StackTrace:{2}", CommonMsg(funcId, userId), ex.Message, ex.StackTrace);
        }

        /// <summary>
        /// 例外時のエラーメッセージ表示(ArgumentException)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="userId"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string CreateCommonErrMsg(string funcId, string userId, ArgumentException ex)
        {
            return String.Format("{0}, ErrMsg:{1}, StackTrace:{2}", CommonMsg(funcId, userId), ex.Message, ex.StackTrace);
        }

        /// <summary>
        /// コントローラ共通開始メッセージ作成
        /// </summary>
        /// <param name="UserId">端末ID</param>
        /// <param name="optMsg">追加メッセージ</param>
        /// <returns></returns>
        public static string CreateCommonStartMsg(string UserId, params object[] args)
        {
            StringBuilder msg = new StringBuilder(String.Format("Start ,{0}", UserId ?? "<null>"));
            if (args.Length > 0) msg.Append(",arg:{" + String.Join(",", args.Select(o => o == null ? "<null>" : o.ToString())) + "}");
            return msg.ToString();
        }

        /// <summary>
        /// コントローラ共通終了メッセージ作成
        /// </summary>
        /// <param name="UserId">端末ID</param>
        /// <returns></returns>
        public static string CreateCommonEndMsg(string UserId, params object[] args)
        {
            StringBuilder msg = new StringBuilder(String.Format("End ,{0}", UserId ?? "<null>"));
            if (args.Length > 0) msg.Append(",arg:{" + String.Join(",", args.Select(o => o == null ? "<null>" : o.ToString())) + "}");
            return msg.ToString();
        }

        /// <summary>
        /// 共通メッセージ作成
        /// </summary>
        /// <param name="funcId">機能ID</param>
        /// <param name="UserId">端末ID</param>
        /// <returns></returns>
        private static string CommonMsg(string funcId, string UserId) 
        {
            return "" + (funcId == null ? "funcid:<null>" : funcId) + "," 
                      + (UserId == null ? "userid:<null>" : UserId) + "";
        }

        /// <summary>
        /// 共通エラーメッセージ作成
        /// </summary>
        /// <param name="funcId">機能ID</param>
        /// <param name="UserId">端末ID</param>
        /// <returns></returns>
        private static string CommonErrMsg(string funcId, string UserId, int ErrCode, string ErrMessage, params object[] args)
        {
            var msg = new StringBuilder(string.Format(CommonMsg(funcId, UserId) + ",ErrCode=E{0}:{1},arg=[", ErrCode.ToString("0000"), ErrMessage));
            msg.Append(String.Join(",", args.Select(o => o == null ? "<null>" : o.ToString())));
            msg.Append("]");
            return msg.ToString();
        }
        #endregion

        #region SQL処理時間出力
        /// <summary>
        /// SQL処理時間出力処理
        /// </summary>
        public static string SqlTraceTimeStart(string funcId, string UserId, string SqlName = "", string optMsg = "") 
        {
            string msg = CommonMsg(funcId, UserId) + ",Sql Start [" + SqlName + "]";
            if (optMsg != "") { msg = msg + "," + optMsg; }
            return msg;
        }
        public static string SqlTraceTimeEnd(string funcId, string UserId, string SqlName = "", string optMsg = "")
        {
            string msg = CommonMsg(funcId, UserId) + ",Sql End [" + SqlName + "]";
            if (optMsg != "") { msg = msg + "," + optMsg; }
            return msg;
        }
        #endregion

        #region 関数処理時間出力処理
        /// <summary>
        /// 関数処理時間出力処理
        /// </summary>
        public static string FuncTraceTimeStart(string funcId, string UserId, string optMsg = "")
        {
            string msg = CommonMsg(funcId, UserId) + ",Function Start";
            if (optMsg == "") { msg = msg + "," + optMsg; }
            return msg;
        }
        public static string FuncTraceTimeEnd(string funcId, string UserId, string optMsg = "")
        {
            string msg = CommonMsg(funcId, UserId) + ",Function End";
            if (optMsg == "") { msg = msg + "," + optMsg; }
            return msg;
        }
        #endregion

        #region エラーメッセージ
        /// <summary>
        /// 引数エラーメッセージ生成処理 (-1:XML タグ不正)
        /// </summary>
        public static string CreateXMLErrMsg(string funcId, string UserId, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, (int)ERR_CODE.XML, "XML error", args);
        }

        /// <summary>
        /// 引数エラーメッセージ生成処理 (1XXX:項目必須エラー)
        /// </summary>
        public static string CreateArgErrMsg(string funcId, string UserId, int ErrCode, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, ErrCode, "Item required error", args);
        }

        /// <summary>
        /// 引数エラーメッセージ生成処理 (2XXX:項目型エラー)
        /// </summary>
        public static string CreateTypeErrMsg(string funcId, string UserId, int ErrCode, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, ErrCode, "Item type error", args);
        }

        /// <summary>
        /// 引数エラーメッセージ生成処理 (3XXX:項目サイズエラー)
        /// </summary>
        public static string CreateSizeErrMsg(string funcId, string UserId, int ErrCode, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, ErrCode, "Item size error", args);
        }

        /// <summary>
        /// 引数エラーメッセージ生成処理 (4XXX:値チェックエラー)
        /// </summary>
        public static string CreateValueErrMsg(string funcId, string UserId, int ErrCode, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, ErrCode, "Value check error", args);
        }
        
        /// <summary>
        /// 引数エラーメッセージ生成処理 (5XXX:モジュール固有エラー)
        /// </summary>
        public static string CreateModuleErrMsg(string funcId, string UserId, int ErrCode, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, ErrCode, "module unique error", args);
        }

        /// <summary>
        /// 引数エラーメッセージ生成処理 (11XX:データ存在エラー)
        /// </summary>
        public static string CreateNotExistsErrMsg(string funcId, string UserId, int ErrCode, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, ErrCode, "Data not exisit error", args);
        }

        /// <summary>
        /// 引数エラーメッセージ生成処理 (90XX:データ更新エラー)
        /// </summary>
        public static string CreateDbUpdateErrMsg(string funcId, string UserId, int ErrCode, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, ErrCode, "Update error", args);
        }

        /// <summary>
        /// 引数エラーメッセージ生成処理 (91XX:データ重複エラー)
        /// </summary>
        public static string CreateDbDuplicateErrMsg(string funcId, string UserId, int ErrCode, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, ErrCode, "Duplicate error", args);
        }

        /// <summary>
        /// 引数エラーメッセージ生成処理 (93XX:シーケンスチェックエラー(個別))
        /// </summary>
        public static string CreateSequenceErrMsg(string funcId, string UserId, int ErrCode, params object[] args)
        {
            return CommonErrMsg(funcId, UserId, ErrCode, " Sequence check error ", args);
        }

        /// <summary>
        /// 引数エラーメッセージ生成処理 (93XX:シーケンスチェックエラー(例外))
        /// </summary>
        public static string CreateSequenceErrMsg(string funcId, string UserId, int ErrCode, Exception ex)
        {
            return String.Format("{0},ErrCode={1}: Sequence check error , Exception=[{2},{3},{4}]",
                                    CommonMsg(funcId, UserId),
                                    (ErrCode).ToString("D4"), 
                                    ex.GetType().ToString(), 
                                    ex.Message, 
                                    ex.StackTrace);
        }

        /// <summary>
        /// PUSH通知エラーメッセージ生成処理
        /// </summary>
        public static string CraetePushFailErrMsg(string funcId, string UserId)
        {
            var msg = new StringBuilder(string.Format(CommonMsg(funcId, UserId) + ",ErrCode={0}: Push notify error ", ERR_CODE.PUSH, funcId));
            return msg.ToString();
        }

        /// <summary>
        /// PUSH通知エラーメッセージ生成処理
        /// </summary>
        public static string getPushFailErrMsg(string funcId, string userId, PushNotify.ID pushId, ArgumentException ex)
        {
            return CraetePushFailErrMsg(funcId, userId, pushId, ex.GetType().ToString(), ex.Message, ex.StackTrace);
        }
        public static string getPushFailErrMsg(string funcId, string userId, PushNotify.ID pushId, InvalidOperationException ex)
        {
            return CraetePushFailErrMsg(funcId, userId, pushId, ex.GetType().ToString(), ex.Message, ex.StackTrace);
        }
        public static string getPushFailErrMsg(string funcId, string userId, PushNotify.ID pushId, ApplicationException ex)
        {
            return CraetePushFailErrMsg(funcId, userId, pushId, ex.GetType().ToString(), ex.Message, ex.StackTrace);
        }
        /// <summary>
        /// PUSH通知エラーメッセージ生成処理
        /// </summary>
        private static string CraetePushFailErrMsg(string funcId, string userId, PushNotify.ID pushId , string type , string msg , string stacktrace)
        {
            return String.Format("{0},ErrCode={1}: Push notify error , Exception =[{2},{3},{4}]",
                                    CommonMsg(funcId, userId),
                                    ((int)pushId).ToString("D4"),
                                    type,
                                    msg,
                                    stacktrace);
        }


        #endregion
    }
}
