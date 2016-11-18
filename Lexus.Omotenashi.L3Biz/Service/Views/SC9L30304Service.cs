using System;
using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30304;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext
    {
        private ISC9L30304Service _SC9L30304 = null;

        public ISC9L30304Service SC9L30304
        {
            get { return _SC9L30304 ?? (_SC9L30304 = new SC9L30304Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    class SC9L30304Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30304Service
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30304";
        #endregion

        #region コンストラクタ/初期設定
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public SC9L30304Service(L3ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 呈茶実績画面の画面情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="rchipNo">チップNo</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        public SC9L30304Model GetTeicyaJissekiInfo(string kaisyaCd, string tenpoCd, int rttCd, int rchipNo)
        {
            // ログ

            SC9L30304Model model = new SC9L30304Model();

            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (SC9L30304:GetTeicyaJissekiInfo  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (SC9L30304:GetTeicyaJissekiInfo  CdTenpo)");

            // 呈茶マスタ情報の取得
            // ログ
            List<SC9L30304_Drink_DTO> teicyaMaster = DbContext.SC9L30304.GetTeicyaMaster(kaisyaCd, tenpoCd);
            // ログ

            // 来店者情報の取得
            // ログ
            List<SC9L30304_Visitor_DTO> customerData = DbContext.SC9L30304.GetCustomerData(kaisyaCd, tenpoCd, rttCd);
            // ログ

            // テーブルNoの取得
            // ログ
            List<SC9L30304_TableNo_DTO> tableList = DbContext.SC9L30304.GetTableNo(kaisyaCd, tenpoCd, rttCd);
            // ログ

            model.SetRepository(teicyaMaster, customerData, tableList);
            model.Result = ReturnCode.SUCCESS;

            // ログ

            return model;
        }

        #endregion
    }
}
