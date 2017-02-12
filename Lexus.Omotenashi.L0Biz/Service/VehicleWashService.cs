using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VehicleWashService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashService
    {
        #region 変数
        private const string FUNC_ID = "AC9L30914";
        #endregion

        #region 定数
        
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleWashService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        public List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain) 
        { 
            return new List<WashWaitVehicleInfo>();
        }
        #endregion
    }
}
