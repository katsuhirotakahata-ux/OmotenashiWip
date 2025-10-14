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
    public class OC9L00216Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00216Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public OC9L00216Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region メソッド

        /// <summary>
        /// 呈茶実績画面の画面情報取得
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        public OC9L00216Model GetTeicyaMasterInfo(CommonParameter cp)
        {

            Log.Trace(cp.TraceStart());

            // 会社コード
            if (string.IsNullOrEmpty(cp.cdKaisya))
                throw new ArgumentException("Argment Err (OC9L00216:GetTeicyaMasterInfo  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(cp.cdTenpo))
                throw new ArgumentException("Argment Err (OC9L00216:GetTeicyaMasterInfo  CdTenpo)");

            // 呈茶マスタ情報の取得
            Log.Trace(cp.TraceProgress("GetTeicyaMaster"));
            List<OC9L00216DTO.OC9L00216_Drink_DTO> teicyaMaster = DbContext.OC9L00216.GetTeicyaMaster(cp.cdKaisya, cp.cdTenpo);

            // 結果の格納
            OC9L00216Model model = new OC9L00216Model();
            model.SetRepository(teicyaMaster);

            Log.Trace(cp.TraceEnd());
            return model;
        }
        #endregion
    }
}
