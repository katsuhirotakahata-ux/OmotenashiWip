using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Configuration;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// サービス提供
    /// </summary>
    public partial class L0ServiceContext : BaseServiceContext
    {
        private ISC9L00252Service _SC9L00252Service = null;
        public ISC9L00252Service SC9L00252Service
        {
            get { return _SC9L00252Service ?? (_SC9L00252Service = new SC9L00252Service((L0ServiceContext)this)); }
        }
    }

    /// <summary>
    /// 洗車マスタメンテ
    /// </summary>
    public class SC9L00252Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L00252Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L00252Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 洗車マスタ情報取得
        /// <summary>
        /// 洗車マスタの情報取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public SC9L00252Model GetVehicleMaster(CommonParameter cp)
        {
            SC9L00252Model model = new SC9L00252Model();

            // 必須項目チェック
            if (String.IsNullOrEmpty(cp.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cp.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 時間枠設定取得
            Log.Trace(cp.TraceProgress("GetNumberofWashWorkList"));
            model.rWorkTime = this.ServiceContext.VehicleWashMaster.GetWashTimeMasterList(cp);


            // 台数設定取得
            Log.Trace(cp.TraceProgress("GetWashWorkerNumList"));
            model.lWashWorkerNum = this.ServiceContext.VehicleWashMaster.GetWashWorkerNumList(cp);

            return model;
        }
        #endregion


    }
}
