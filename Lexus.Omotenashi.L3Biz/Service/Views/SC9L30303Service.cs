using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.IO;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30303;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3DbAccess;


namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext
    {
        private ISC9L30303Service _SC9L30303 = null;

        public ISC9L30303Service SC9L30303
        {
            get { return _SC9L30303 ?? (_SC9L30303 = new SC9L30303Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// お客様詳細画面のサービス
    /// </summary>
    public class SC9L30303Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30303Service
    {

        #region コンストラクタ/初期設定
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public SC9L30303Service(L3ServiceContext serviceContext) : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        public const string FUNC_ID = "SC9L30303";
        #endregion

        #region メソッド

        /// <summary>
        /// 詳細画面で必要なパラメータを取得
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public SC9L30303Model GetParameter(string CdKaisya, string CdTenpo, int rttId) 
        {
            SC9L30303Model ret = new SC9L30303Model();
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(CdKaisya))
                throw new ArgumentException("Argment Err (SC9L30303:GetParameter  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(CdTenpo))
                throw new ArgumentException("Argment Err (SC9L30303:GetParameter  CdTenpo)");

            // 詳細画面で必要なパラメータをDBから取得
            this.DbContext.SC9L30303.GetParameter(CdKaisya, CdKaisya, rttId);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ret;
        }

        #endregion

    }
}
