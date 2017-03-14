using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 車両位置情報取得API
    /// </summary>
    public class VehiclePosiInfoService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehiclePosiInfoService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30409";

        /// <summary>
        /// SQL開始終了定数
        /// </summary>
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        #endregion

        #region コンストラクタ
        public VehiclePosiInfoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 車両位置情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleId">車両ID配列</param>
        /// <returns>車両位置情報クラス</returns>
        public List<VehiclePosiInfo> GetVehiclePosiInfo(string kaisyaCd, string tenpoCd, decimal[] vehicleId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("GetVehiclePosiInfo Begin. kaisyaCd:{0}, tenpoCd:{1}", kaisyaCd, tenpoCd));

            // 入力チェック
            IsParameter(kaisyaCd, tenpoCd, vehicleId);

            // データ取得
            var dtoList = new List<VehiclePosiInfoT_DTO>();
            SqlTraceLog(LogDiv.SQL_START, "-GetVehiclePosiInfo");
            dtoList = this.DbContext.VehiclePosiInfoRepository.GetVehicleArea(kaisyaCd, tenpoCd, vehicleId);

            // 取得結果を戻り値クラスに詰め込む
            var list = new List<VehiclePosiInfo>();
            foreach (var dto in dtoList)
            {
                var info = new VehiclePosiInfo()
                {
                    PAreaCd = dto.CdPArea,
                    VehicleId = dto.CdVcl
                };
                list.Add(info);
            }

            Log.Trace(string.Format("GetVehiclePosiInfo End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return list;
        }

        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleId">車両ID配列</param>
        private void IsParameter(string kaisyaCd, string tenpoCd, decimal[] vehicleId)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":GetVehiclePosiInfo KaisyaCd)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":GetVehiclePosiInfo TenpoCd)");
            }

            // 車両ID配列
            if (vehicleId == null)
            {
                throw new ArgumentException("Argment Null Check Err (" + FUNC_ID + ":GetVehiclePosiInfo vehicleId)");
            }
            // 車両ID配列 数量チェック
            if (vehicleId.Length == 0)
            {
                throw new ArgumentException("Argment Count Err (" + FUNC_ID + ":GetVehiclePosiInfo vehicleId)");
            }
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
        #endregion

        #endregion

    }
}
