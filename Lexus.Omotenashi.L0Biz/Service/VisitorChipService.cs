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
    public class VisitorChipService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitorChipService
    {

        #region コンストラクタ
        public VisitorChipService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        public enum ErrCode
        {
            OK = 0,
            ERR_ARG = 1000,                    /* 引数エラー                 */
            ERR_VALUE = 4000,                  /* 値チェックエラー           */
            ERR_CHIP_OVER = 5000,              /* チップ登録可能限度オーバー */
            ERR_UPDATE_TENPO_INFO = 9010,      /* 来店者_店内情報更新エラー  */
            ERR_INSERT_TENPO_INFO = 9110,      /*      〃        登録エラー  */
            ERR_EXCEPTION = 9300               /* 例外エラー                 */
        }
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        /// <summary>
        /// 登録可能なチップの最大数
        /// </summary>
        public const int MAX_CHIP_NO = 99;
        /// <summary>
        /// チップ区分：複製
        /// </summary>
        public const string OPERATION_COPY = "0";
        /// <summary>
        /// チップ区分：統合
        /// </summary>
        public const string OPERATION_MARGE = "1";

        #endregion

        #region メソッド

        /// <summary>
        /// お客様チップを複製、統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <param name="ChipNo"></param>
        /// <param name="oparationKb"></param>
        /// <returns></returns>
        public int SetCopyChip(string kaisyaCd, string tenpoCd, int rttCd, int CstmrCd, int ChipNo, string oparationKb)
        {
            int err = (int)ErrCode.OK;

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("SetCopyChip Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}, ChipNo:{4}, oparationKb:{5}"
                                    , kaisyaCd, tenpoCd, rttCd, CstmrCd, ChipNo, oparationKb));

            // 必須項目チェック
            ErrCode paraErr = IsParameter(kaisyaCd, tenpoCd, oparationKb);
            if (paraErr != ErrCode.OK)
                return err = (int)ErrCode.ERR_ARG;

            // 各処理へ
            switch (oparationKb) 
            {
                case OPERATION_COPY:      // 複製
                    err = SetChipDataCopy(kaisyaCd, tenpoCd, rttCd, CstmrCd, ChipNo);
                    break;
                case OPERATION_MARGE:     // 統合
                    err = SetChipDataMarge(kaisyaCd, tenpoCd, rttCd, CstmrCd, ChipNo);
                    break;
                default:
                    // 設定エラー
                    Log.Error(string.Format("Argment Value Err (oparationKb:" + oparationKb + ")"));
                    err = (int)ErrCode.ERR_VALUE;
                    break;
            }

            Log.Info(string.Format("SetCopyChip End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return err;
        }

        /// <summary>
        /// コピーチップを作成する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <param name="ChipNo"></param>
        /// <returns></returns>
        private int SetChipDataCopy(string kaisyaCd, string tenpoCd, int rttCd, int cstmrCd, int chipNo)
        {
            int err = (int)ErrCode.OK;
            string dbaccess = "";

            try
            {
                int ChipMaxNo = 2;         /* No1はメインチップで使用のため、2から採番 */

                // チップの最大数を取得
                dbaccess = "GetVisitorMaxChipNo";
                SqlTraceLog(LogDiv.SQL_START, dbaccess);
                DataTable maxchip = this.DbContext.VisitorChip.GetVisitorMaxChipNo(kaisyaCd, tenpoCd, rttCd);
                SqlTraceLog(LogDiv.SQL_END, dbaccess);
                if (maxchip != null && maxchip.Rows.Count > 0)
                {
                    int.TryParse(maxchip.Rows[0]["MAX_NOCHIP"].ToString(), out ChipMaxNo);
                    if (ChipMaxNo >= MAX_CHIP_NO)
                        return err = (int)ErrCode.ERR_CHIP_OVER;

                    // チップ番号を採番
                    ChipMaxNo++;
                }

                // コピーチップを作成
                dbaccess = "SetCopyChip";
                SqlTraceLog(LogDiv.SQL_START, dbaccess);
                int cnt = this.DbContext.VisitorChip.SetChipDataCopy(kaisyaCd, tenpoCd, rttCd, chipNo, ChipMaxNo);
                SqlTraceLog(LogDiv.SQL_END, dbaccess);
                if (cnt <= 0)
                    err = (int)ErrCode.ERR_INSERT_TENPO_INFO;

            }
            catch (Exception ex)
            {
                err = (int)ErrCode.ERR_EXCEPTION;
                ExceptionErrLog(err, dbaccess, ex);
            }

            return err;
        }

        /// <summary>
        /// コピーチップを統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <param name="ChipNo"></param>
        /// <returns></returns>
        private int SetChipDataMarge(string kaisyaCd, string tenpoCd, int rttCd, int cstmrCd, int chipNo)
        {
            int err = (int)ErrCode.OK;
            string dbaccess = "";
            try
            {
                // チップデータに削除フラグを立てる
                dbaccess = "DelMargeChip";
                SqlTraceLog(LogDiv.SQL_START, dbaccess);
                int cnt = this.DbContext.VisitorChip.SetChipDataMarge(kaisyaCd, tenpoCd, rttCd, chipNo);
                SqlTraceLog(LogDiv.SQL_END, dbaccess);
                if (cnt <= 0)
                    err = (int)ErrCode.ERR_UPDATE_TENPO_INFO;

            }
            catch (Exception ex)
            {
                err = (int)ErrCode.ERR_EXCEPTION;
                ExceptionErrLog(err, dbaccess, ex);
            }
            return err;
        }

        /// <summary>
        /// 必須項目のチェック
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="oparationKb"></param>
        /// <returns></returns>
        private ErrCode IsParameter(string kaisyaCd, string tenpoCd, string oparationKb)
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

            if (String.IsNullOrEmpty(oparationKb))
            {
                Log.Error(string.Format("Argment Err (oparationKb)"));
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
        private void SqlTraceLog(LogDiv logdiv, string sqlName)
        {
            // 共通メッセージ
            string msg = "機能ID:" + (this.ProgramId == null ? "<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv) {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + sqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + sqlName + "]");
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
