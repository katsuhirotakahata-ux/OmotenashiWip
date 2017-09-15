using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Reflection;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 予約更新Push共通処理サービス
    /// </summary>
    public class SendNotifyUpdateReservationInfoService : BaseService<L0ServiceContext, L0DbAccessContext>, ISendNotifyUpdateReservationInfoService
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SendNotifyUpdateReservationInfoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            ///<summary>
            /// 正常終了
            ///</summary>
            public static readonly string Success = "0";
        }
        
        /// <summary>
        /// 各処理毎のPush通知IDを保持
        /// </summary>
        private static class TutiId
        {
            public static readonly string Update = "1000";
            public static readonly string Visit = "1100";
            public static readonly string Leave = "1200";
            public static readonly string LeaveCancel = "1300";
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 予約・関連情報更新時Push通知
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>終了コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        public string Update(string cdKaisya, string cdTenpo)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));

            // 引数チェック
            if (string.IsNullOrWhiteSpace(cdKaisya))
            {
                throw new ArgumentException("Invalid value of argument [cdKaisya]");
            }
            if (string.IsNullOrWhiteSpace(cdTenpo))
            {
                throw new ArgumentException("Invalid value of argument [cdTenpo]");
            }

            // Push通知
            SendPush(cdKaisya, cdTenpo, TutiId.Update);

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }

        /// <summary>
        /// 来店時更新時Push通知
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>終了コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        public string Visit(string cdKaisya, string cdTenpo)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));

            // 引数チェック
            if (string.IsNullOrWhiteSpace(cdKaisya))
            {
                throw new ArgumentException("Invalid value of argument [cdKaisya]");
            }
            if (string.IsNullOrWhiteSpace(cdTenpo))
            {
                throw new ArgumentException("Invalid value of argument [cdTenpo]");
            }

            // Push通知
            SendPush(cdKaisya, cdTenpo, TutiId.Visit);

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }

        /// <summary>
        /// 退店時Push通知
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>終了コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        public string Leave(string cdKaisya, string cdTenpo)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));

            // 引数チェック
            if (string.IsNullOrWhiteSpace(cdKaisya))
            {
                throw new ArgumentException("Invalid value of argument [cdKaisya]");
            }
            if (string.IsNullOrWhiteSpace(cdTenpo))
            {
                throw new ArgumentException("Invalid value of argument [cdTenpo]");
            }

            // Push通知
            SendPush(cdKaisya, cdTenpo, TutiId.Leave);

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }

        /// <summary>
        /// 退店キャンセル時Push通知
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>終了コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        public string LeaveCancel(string cdKaisya, string cdTenpo)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));

            // 引数チェック
            if (string.IsNullOrWhiteSpace(cdKaisya))
            {
                throw new ArgumentException("Invalid value of argument [cdKaisya]");
            }
            if (string.IsNullOrWhiteSpace(cdTenpo))
            {
                throw new ArgumentException("Invalid value of argument [cdTenpo]");
            }

            // Push通知
            SendPush(cdKaisya, cdTenpo, TutiId.LeaveCancel);

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 通知処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="idTuti">通知ID</param>
        private void SendPush(string cdKaisya, string cdTenpo, string idTuti)
        {
            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();
            param.Add("cdKaisya", cdKaisya);
            param.Add("cdTenpo", cdTenpo);

            // Push通知
            ServiceContext.GeneralPurposeNotification.Notify(cdKaisya, cdTenpo, idTuti, param);
        }

        #endregion
    }
}
