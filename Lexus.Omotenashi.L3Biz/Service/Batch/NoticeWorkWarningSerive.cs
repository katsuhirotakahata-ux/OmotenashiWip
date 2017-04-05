using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private INoticeWorkWarningSerive _NoticeWorkWarning = null;
        public INoticeWorkWarningSerive NoticeWorkWarning
        {
            get { return _NoticeWorkWarning ?? (_NoticeWorkWarning = new NoticeWorkWarningSerive(this)); }
        }
    }
    #endregion

    #region 引数クラス
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class NoticeWorkWarningSerive : BaseService<L3ServiceContext, L3DbAccessContext>, INoticeWorkWarningSerive
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30340";

        // 作業警告リスト
        private List<string> m_WorkWarningList;

        List<MC9L30340DTO> m_WarningList;

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public NoticeWorkWarningSerive(L3ServiceContext context)
            : base(context)
        {
            m_WorkWarningList = new List<string>();
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 再呈茶対象取得
        /// </summary>
        private void SelectTeicyaWarning(CommonParameter commonParam)
        {
            // 再呈茶対象取得
            List<MC9L30340DTO> teicyaWarningList = DbContext.NoticeWorkWarning.SelectTeicyaWarning("02", "108");

            // 呈茶不要の場合は通知対象外
        }

        /// <summary>
        /// 作業警告通知メイン関数
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public int Notice(CommonParameter commonParam)
        {
            var watch = Stopwatch.StartNew();

            // 再呈茶警告対象を取得する
            this.SelectTeicyaWarning(commonParam);

            // 警告対象を取得する
            this.SelectTeicyaWarning(commonParam);

            return ReturnCode.SUCCESS;
        }


        /// <summary>
        /// 作業警告一覧取得
        /// </summary>
        /// <returns>終了コード</returns>
        public List<string> GetUpdateCdRttList()
        {
            List<string> l = new List<string>(m_WorkWarningList);
            l.Sort();
            string[] data_fix = l.Distinct().ToArray();

            m_WorkWarningList.Clear();
            m_WorkWarningList.AddRange(data_fix);

            return m_WorkWarningList;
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
        #endregion
    }
}
