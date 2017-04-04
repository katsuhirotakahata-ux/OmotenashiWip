using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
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
        private IWorkWarningNoticeSerive _workWarningNotice = null;
        public IWorkWarningNoticeSerive WorkWarningNotice
        {
            get { return _workWarningNotice ?? (_workWarningNotice = new WorkWarningNoticeSerive(this)); }
        }
    }
    #endregion

    #region 引数クラス
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class WorkWarningNoticeSerive : BaseService<L3ServiceContext, L3DbAccessContext>, IWorkWarningNoticeSerive
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30340";

        // 来店通知IDリスト（更新有）
        private List<string> m_UpdateCdRttList;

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
        public WorkWarningNoticeSerive(L3ServiceContext context)
            : base(context)
        {
            m_UpdateCdRttList = new List<string>();
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 作業状況登録メイン関数
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public int SetWorkStatus(CommonKey ck)
        {
            var watch = Stopwatch.StartNew();

            return ReturnCode.SUCCESS;
        }


        /// <summary>
        /// 作業状況登録メイン関数
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public List<string> GetUpdateCdRttList()
        {
            List<string> l = new List<string>(m_UpdateCdRttList);
            l.Sort();
            string[] data_fix = l.Distinct().ToArray();

            m_UpdateCdRttList.Clear();
            m_UpdateCdRttList.AddRange(data_fix);

            return m_UpdateCdRttList;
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
