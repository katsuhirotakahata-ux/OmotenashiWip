using System;
using System.Diagnostics;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VehicleWashReservationService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashReservationService
    {
        #region コンストラクタ
        public VehicleWashReservationService(L0ServiceContext serviceContext)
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

        #region 受付洗車予約登録(AC9L30902)
        /// <summary>
        /// 受付洗車予約登録(AC9L30902)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="reservedDate">予約日時</param>
        /// <returns>登録結果</returns>
        public int SetTodayReservation(string kaisyaCd, string tenpoCd, decimal vclCd, DateTime reservedDate)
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
            int ret = SetCarWashReservation(kaisyaCd, tenpoCd, vclCd, reservedDate);

            Log.Trace(string.Format("CreateVisitor End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }
        #endregion

        #region 前日洗車予約登録(AC9L30903)
        /// <summary>
        /// 前日洗車予約登録(AC9L30903)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="reservedDate">予約日時</param>
        /// <returns>登録結果</returns>
        public int SetYesterdayReservation(string kaisyaCd, string tenpoCd, decimal vclCd, DateTime reservedDate)
        {
            Log.Trace(string.Format("SetYesterdayReservation Begin. kaisyaCd:{0}, tenpoCd:{1}"
                , kaisyaCd, tenpoCd));
            var watch = Stopwatch.StartNew();

            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)" + kaisyaCd);

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)" + tenpoCd);

            /* 処理はここ */
            int ret = SetCarWashReservation(kaisyaCd, tenpoCd, vclCd, reservedDate);

            Log.Trace(string.Format("CreateVisitor End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }
        #endregion

        #region 洗車予約登録関数(AC9L30904)
        /// <summary>
        /// 洗車予約登録関数(AC9L30904)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="reservedDate">予約日時</param>
        /// <returns>登録結果</returns>
        public int SetCarWashReservation(string kaisyaCd, string tenpoCd, decimal vclCd, DateTime reservedDate)
        {
            Log.Trace(string.Format("SetYesterdayReservation Begin. kaisyaCd:{0}, tenpoCd:{1}"
                , kaisyaCd, tenpoCd));
            var watch = Stopwatch.StartNew();

            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)" + kaisyaCd);

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)" + tenpoCd);

            /* 処理はここ */
            int ret = DbContext.VehicleWashReservationRepository.SetCarWashReservation(kaisyaCd, tenpoCd, vclCd, reservedDate);

            Log.Trace(string.Format("CreateVisitor End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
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
