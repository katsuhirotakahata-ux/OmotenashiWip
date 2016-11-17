using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0Biz.Service
{

    #region 引数

    /// <summary>
    /// 呈茶指示データクラス
    /// </summary>
    public class ServingInstructInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int rttCd { get; set; }

        /// <summary>
        /// チップNo(1～99)
        /// </summary>
        public int chipNo { get; set; }

        /// <summary>
        /// 呈茶指示区分(0:取り消し 1:登録)
        /// </summary>
        public string instructKbn { get; set; }
    }

    #endregion

    public class TeicyaService : BaseService<L0ServiceContext, L0DbAccessContext>, ITeicyaService
    {

        #region 定数
        public enum ErrCode
        {
            OK = 0                            /* Errなし                    */
        }

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }


        #endregion

        #region コンストラクタ
        public TeicyaService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {

        }
        #endregion


        #region メソッド


        #region 呈茶指示登録 メソッド
        /// <summary>
        /// 呈茶指示
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <returns></returns>
        public int SetSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo)
        {
            int err = (int)ErrCode.OK;
            var watch = Stopwatch.StartNew();

            Log.Info(string.Format("Set TeicyaSijiService Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            // 必須項目チェック
            IsParameter(kaisyaCd, tenpoCd, sevInfo);

            // 現時刻取得
            DateTime now = DateTime.Now;

            //更新件数取得
            int count = sevInfo.Count<ServingInstructInfo>();

            // 更新+登録ループ開始
            for (int i = 0; i < count;i++ )
            {
                // 呈茶ステータス更新
                if (UpdateTeicyaSiji(kaisyaCd, tenpoCd, sevInfo[i], now) == 0)
                    //更新0件の場合はError
                    throw new ApplicationException("DB  Update Err (SC9L30310 UpdateTeicyaSiji " 
                                                        + " kaisyaCd:"            + kaisyaCd 
                                                        + " tenpoCd:"             + tenpoCd
                                                        + " sevinfo.rttCd:"       + sevInfo[i].rttCd
                                                        + " sevinfo.chipNo:"      + sevInfo[i].chipNo
                                                        + " sevinfo.instructKbn:" + sevInfo[i].instructKbn);

                // 呈茶指示履歴登録
                if (InsertTeicyaSiji(kaisyaCd, tenpoCd, sevInfo[i], now) == 0)
                    //登録0件の場合はError
                    throw new ApplicationException("DB  Insert Err (SC9L30310 InsertTeicyaSiji "
                                                        + " kaisyaCd:"            + kaisyaCd
                                                        + " tenpoCd:"             + tenpoCd
                                                        + " sevinfo.rttCd:"       + sevInfo[i].rttCd
                                                        + " sevinfo.chipNo:"      + sevInfo[i].chipNo
                                                        + " sevinfo.instructKbn:" + sevInfo[i].instructKbn);
            }

            Log.Info(string.Format("Set TeicyaSijiService End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return err;
        }


        /// <summary>
        /// 呈茶指示情報を更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        private int UpdateTeicyaSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo sevInfo, DateTime now)
        {
            // 呈茶指示区分
            string KbTeicyaSiji = (sevInfo.instructKbn == L3Constant.DB.KB_TSIJIOPR.REGIST) ? L3Constant.DB.KB_TSIJI.DOING : L3Constant.DB.KB_TSIJI.NONE;

            string dbaccess = "UpdateTeicyaSiji";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            int ret = this.DbContext.TeicyaRepository.UpdateTeicyaSiji(kaisyaCd, tenpoCd, sevInfo.rttCd, sevInfo.chipNo, KbTeicyaSiji, now);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            return ret;
        }


        /// <summary>
        /// 呈茶指示履歴テーブルを追加する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        private int InsertTeicyaSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo sevInfo, DateTime now)
        {
            string dbaccess = "InsertTeicyaSiji";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            int ret = this.DbContext.TeicyaRepository.InsertTeicyaSiji(kaisyaCd, tenpoCd, sevInfo.rttCd, sevInfo.chipNo, sevInfo.instructKbn, now);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            return ret;
        }

        #endregion

        #region 呈茶実績登録　メソッド
        #endregion

        /// <summary>
        /// 必須項目のチェック
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="oparationKb"></param>
        private void IsParameter(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo)
        {
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30310 kaisyaCd)");
            }

            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30310 tenpoCd)");
            }

            if (sevInfo == null || checkSev(sevInfo))
            {
                throw new ArgumentException("Argment Err (SC9L30310 sevInfo)");
            }
        }

        /// <summary>
        /// 呈茶指示データクラスNULLチェック
        /// </summary>
        /// <param name="sevInfo"></param>
        /// <returns></returns>
        private bool checkSev(ServingInstructInfo[] sevInfo)
        {
            // チェックフラグ
            bool flag = false;
            try
            {
                // ループ開始
                for (int i = 0; i < sevInfo.Count<ServingInstructInfo>(); i++)
                {
                    if (UtilIsNullOrEmpty(sevInfo[i].instructKbn))
                    {
                        flag = true;
                        break;
                    }
                }
                return flag;
            }
            catch (Exception)
            {
                return false;
            }
        }


        /// <summary>
        /// Null、空文字チェック
        /// </summary>
        /// <param name="str">対象文字列</param>
        /// <param name="isTrim">対象文字列をトリムしてからチェックするかどうか</param>
        /// <returns>Null、空文字の場合：true／それ以外：false</returns>
        public static bool UtilIsNullOrEmpty(string str, bool isTrim = false)
        {
            var target = str;
            if (target == null)
            {
                return true;
            }

            if (isTrim)
            {
                target = target.Trim();
            }
            return (target == string.Empty);
        }


        #endregion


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
            switch (logdiv)
            {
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
    }
}
