using System;
using System.Diagnostics;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VehicleWashScheduleService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashScheduleService
    {
        #region コンストラクタ
        public VehicleWashScheduleService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        public enum ErrCode
        {
            OK = 0      /* Errなし */
        }
        #endregion

        #region メソッド

        #region 作業完了予定日時取得[洗車＆待ち](AC9L30905)
        /// <summary>
        /// 作業完了予定日時取得[洗車＆待ち](AC9L30905)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns>作業完了予定日時</returns>
        public DateTime GetCarWashWaitSchedule(string kaisyaCd, string tenpoCd, decimal vclCd)
        {
            Log.Trace(string.Format("SetTodayReservation Begin. kaisyaCd:{0}, tenpoCd:{1}"
                , kaisyaCd, tenpoCd));
            var watch = Stopwatch.StartNew();

            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)" + kaisyaCd);

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)" + tenpoCd);

            /* 処理はここ */
            var time = DateTime.Now;

            Log.Trace(string.Format("CreateVisitor End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return time;
        }
        #endregion

        #region 作業完了予定日時取得[洗車＆外出](AC9L30906)
        /// <summary>
        /// 作業完了予定日時取得[洗車＆外出](AC9L30906)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns>作業完了予定日時</returns>
        public DateTime GetCarWashOutSchedule(string kaisyaCd, string tenpoCd, decimal vclCd)
        {
            Log.Trace(string.Format("SetTodayReservation Begin. kaisyaCd:{0}, tenpoCd:{1}"
                , kaisyaCd, tenpoCd));
            var watch = Stopwatch.StartNew();

            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)" + kaisyaCd);

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)" + tenpoCd);

            /* 処理はここ */
            var time = DateTime.Now;

            Log.Trace(string.Format("CreateVisitor End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return time;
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

        #endregion
    }
}
