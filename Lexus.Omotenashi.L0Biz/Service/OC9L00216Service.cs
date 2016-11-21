using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class OC9L00216Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00216Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public OC9L00216Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #region メソッド

        /// <summary>
        /// 呈茶実績画面の画面情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="rchipNo">チップNo</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        public OC9L00216Model GetTeicyaJissekiInfo(string kaisyaCd, string tenpoCd, int rttCd, int rchipNo)
        {
            // ログ

            OC9L00216Model model = new OC9L00216Model();

            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (OC9L00216:GetTeicyaJissekiInfo  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (OC9L00216:GetTeicyaJissekiInfo  CdTenpo)");

            // 呈茶マスタ情報の取得
            // ログ
            List<OC9L00216DTO.OC9L00216_Drink_DTO> teicyaMaster = DbContext.OC9L00216.GetTeicyaMaster(kaisyaCd, tenpoCd);
            // ログ

            // 来店者情報の取得
            // ログ
            List<OC9L00216DTO.OC9L00216_Visitor_DTO> customerData = DbContext.OC9L00216.GetCustomerData(kaisyaCd, tenpoCd, rttCd);
            // ログ

            // テーブルNoの取得
            // ログ
            List<OC9L00216DTO.OC9L00216_TableNo_DTO> tableList = DbContext.OC9L00216.GetTableNo(kaisyaCd, tenpoCd, rttCd);
            // ログ

            model.SetRepository(teicyaMaster, customerData, tableList);
            model.Result = 1; //TODO:

            // ログ

            return model;
        }

        #endregion
    }
}
