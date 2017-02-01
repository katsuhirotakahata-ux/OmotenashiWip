using System;
using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Interface.Api;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;


namespace Lexus.Omotenashi.L3Biz.Service
{

    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IVehiclePosiInfoService _vehiclePosiInfo = null;
        public IVehiclePosiInfoService vehiclePosiInfo
        {
            get { return _vehiclePosiInfo ?? (_vehiclePosiInfo = new VehiclePosiInfoService(this)); }
        }
    }
    #endregion

    #region 引数クラス
    #endregion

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

}


namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    /// <summary>
    /// 車両位置情報取得API
    /// </summary>
    public class VehiclePosiInfoService : BaseService<L3ServiceContext, L3DbAccessContext>, IVehiclePosiInfoService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30409";

        #endregion

        #region コンストラクタ
        public VehiclePosiInfoService(L3ServiceContext serviceContext)
            : base(serviceContext)
        {

        }
        #endregion

        #region メソッド

        /// <summary>
        /// 車両位置情報取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="vehicleId">車両ID</param>
        /// <returns>車両位置情報クラス</returns>
        //public Dictionary<decimal, string> GetVehiclePosiInfo(CommonKey ck, decimal[] vehicleId)
        public Dictionary<string, string> GetVehiclePosiInfo(CommonKey ck, decimal[] vehicleId)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            //入力チェック
            IsParameter(ck, vehicleId);

            //データ取得
            try
            {
                List<VehiclePosiInfoT_DTO> dtoList = new List<VehiclePosiInfoT_DTO>();

                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetVehiclePosiInfo"));
                dtoList = this.DbContext.vehiclePosiInfo.GetVehicleArea(ck.KaisyaCd, ck.TenpoCd, vehicleId);
                Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetVehiclePosiInfo"));

                //dictonary
                //Dictionary<decimal, string> resultList = new Dictionary<decimal, string>();
                Dictionary<string, string> resultList = new Dictionary<string, string>();
                foreach (decimal tmp in vehicleId)
                {
                    resultList.Add(tmp.ToString(), string.Empty);
                }


                foreach (VehiclePosiInfoT_DTO tmp_DTO in dtoList)
                {
                    resultList[tmp_DTO.CdVcl.ToString()] = tmp_DTO.CdPArea;
                }
                
                //List<VehiclePosiInfo> list = new List<VehiclePosiInfo>();
                //DbUtil.SetDTOListValueFromDTOList<VehiclePosiInfo, VehiclePosiInfoT_DTO>(list, dtoList);
                //return list;
                return resultList;         

            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":GetVehiclePosiInfo)");
            }
        }



        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="vehicleId">車両ID配列</param>
        private void IsParameter(CommonKey ck, decimal[] vehicleId)
        {
            // CommonKey
            if (ck == null)
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":GetVehiclePosiInfo CommonKey)");
            }
            // 会社コード
            if (Util.IsNullOrEmpty(ck.KaisyaCd, true))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":GetVehiclePosiInfo KaisyaCd)");
            }
            // 店舗コード
            if (Util.IsNullOrEmpty(ck.TenpoCd, true))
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
