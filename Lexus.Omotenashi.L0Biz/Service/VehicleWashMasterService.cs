using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;
using Microsoft.VisualBasic;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VehicleWashMasterService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashMasterService
    {

        #region 変数
        #endregion

        #region 定数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleWashMasterService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 洗車マスタチェック
        /// <summary>
        /// 洗車マスタの排他チェック
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns>true:変更有,false:変更無</returns>
        public bool isChangedWashMaster(CommonParameter commonParam, 
                                        List<NumberofWashWorkInfo> washWorkInfo,
                                        List<WashWorkerNumInfo> washWorkerNum)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            return false;
        }
        #endregion



        #region 洗車マスタ取得
        /// <summary>
        /// 洗車作業人数マスタ情報取得
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public List<WashWorkerNumInfo> GetWashWorkerNumList(CommonParameter commonParam)
        {
            List<WashWorkerNumInfo> model = new List<WashWorkerNumInfo>();

            return model;
        }

        #endregion

        #region 洗車マスタ登録
        /// <summary>
        /// 洗車枠/作業人数登録
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public int SetWashWasterInfo(CommonParameter commonParam, 
                                     List<NumberofWashWorkInfo> washWorkInfo,
                                     List<WashWorkerNumInfo> washWorkerNum)
        {
            return 0;
        }
        #endregion


    }
}
