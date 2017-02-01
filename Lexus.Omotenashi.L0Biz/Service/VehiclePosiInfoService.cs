using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
//using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    #region 戻り値クラス

    /// <summary>
    /// 位置情報クラス
    /// </summary>
    public class VehiclePosiInfo
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal VehicleId { get; set; }

        /// <summary>
        /// 駐車エリアCD
        /// </summary>
        [Column("CD_PAREA")]
        public string CdParea { get; set; }
    }

    #endregion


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
        public Dictionary<string, string> GetVehiclePosiInfo(string kaisyaCd, string tenpoCd, decimal[] vehicleId)
        {
            //Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            ////入力チェック
            //IsParameter(kaisyaCd, tenpoCd, vehicleId);

            ////データ取得
            //try
            //{
            //    List<VehiclePosiInfoT_DTO> dtoList = new List<VehiclePosiInfoT_DTO>();

            //    Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetVehiclePosiInfo"));
            //    dtoList = this.DbContext.vehiclePosiInfo.GetVehicleArea(kaisyaCd, tenpoCd, vehicleId);
            //    Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetVehiclePosiInfo"));

            //    //dictonary
            //    Dictionary<string, string> resultList = new Dictionary<string, string>();
            //    foreach (decimal tmp in vehicleId)
            //    {
            //        resultList.Add(tmp.ToString(), string.Empty);
            //    }

            //    foreach (VehiclePosiInfoT_DTO tmp_DTO in dtoList)
            //    {
            //        resultList[tmp_DTO.CdVcl.ToString()] = tmp_DTO.CdPArea;
            //    }

            //    return resultList;

            //}
            //catch (Exception ex)
            //{
            //    Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
            //    throw new ArgumentException("Argment Err (" + FUNC_ID + ":GetVehiclePosiInfo)");
            //}
            return null;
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
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":GetVehiclePosiInfo vehicleId)");
            }
            // 車両ID配列 数量チェック
            if (vehicleId.Length == 0)
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":GetVehiclePosiInfo vehicleId)");
            }
        }

        #endregion

    }
}
