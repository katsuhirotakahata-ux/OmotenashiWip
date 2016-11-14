using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VisitorTableService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitorTableService
    {

        #region コンストラクタ
        public VisitorTableService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        public enum ErrCode {
            OK = 0,
            ERR_ARG = 1000,                    /* 引数エラー                 */
            ERR_VALUE = 4000,                  /* 値チェックエラー           */
            ERR_UPDATE_TENPO_INFO = 9010,      /* 来店者_店内情報更新エラー  */
            ERR_EXCEPTION = 9300               /* 例外エラー                 */
        }

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 店内エリアの情報を登録する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="ChipNo"></param>
        /// <param name="TAreaCd"></param>
        /// <param name="TableNo"></param>
        /// <returns></returns>
        public int Set(string kaisyaCd, string tenpoCd, int RttCd,int ChipNo, string TAreaCd, string TableNo)
        {
            int err = (int)ErrCode.OK;
            string dbaccess = "";

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("SetCopyChip Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, ChipNo:{3}, TAreaCd:{4}, TableNo:{5}"
                                    , kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo));

            // 必須項目エラー
            ErrCode paraErr = IsParameter(kaisyaCd, tenpoCd, RttCd, ChipNo);
            if (paraErr != ErrCode.OK)
                return err = (int)ErrCode.ERR_ARG;
            try
            {
                dbaccess = "-UpdateVisitorTable";
                SqlTraceLog(LogDiv.SQL_START, dbaccess);
                int cnt = this.DbContext.VisitorTable.UpdateVisitorTable(kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo);
                SqlTraceLog(LogDiv.SQL_END, dbaccess);
                if (cnt <= 0)
                    err = (int)ErrCode.ERR_UPDATE_TENPO_INFO;
            }
            catch (Exception ex)
            {
                err = (int)ErrCode.ERR_EXCEPTION;
                ExceptionErrLog(err, dbaccess, ex);
            }
            Log.Info(string.Format("SetCopyChip End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return err;

        }

        /// <summary>
        /// 必須項目のチェック
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="oparationKb"></param>
        /// <returns></returns>
        private ErrCode IsParameter(string kaisyaCd, string tenpoCd, int RttCd, int ChipNo)
        {
            ErrCode err = ErrCode.OK;
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                Log.Error(string.Format("Argment Err (kaisyaCd)"));
                err = ErrCode.ERR_ARG;
            }

            if (String.IsNullOrEmpty(tenpoCd))
            {
                Log.Error(string.Format("Argment Err (tenpoCd)"));
                err = ErrCode.ERR_ARG;
            }

            if (String.IsNullOrEmpty(RttCd.ToString()))
            {
                Log.Error(string.Format("Argment Err (RttCd)"));
                err = ErrCode.ERR_ARG;
            }

            if (String.IsNullOrEmpty(ChipNo.ToString()))
            {
                Log.Error(string.Format("Argment Err (ChipNo)"));
                err = ErrCode.ERR_ARG;
            }

            return err;
        }

        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string SqlName)
        {
            // 共通メッセージ
            string msg = (this.ProgramId == null ? "機能ID:<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + SqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + SqlName + "]");
                    break;
            }
        }

        /// <summary>
        /// 例外ログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="errCode"></param>
        /// <param name="sqlName"></param>
        /// <param name="ex"></param>
        private void ExceptionErrLog(int errCode, string sqlName, Exception ex)
        {
            // 例外発生時のログ
            string msg = String.Format("{0},ErrCode={1}:シーケンスチェックエラー,例外=[{2},{3},{4}]",
                                       (this.ProgramId == null ? "機能ID:<null>" : this.ProgramId) + ", ユーザID:" + UserId,
                                        errCode.ToString("D4"),
                                        ex.GetType().ToString(),
                                        ex.Message,
                                        ex.StackTrace);
            Log.Trace(msg);
        }

        #endregion
        #endregion
    }
}