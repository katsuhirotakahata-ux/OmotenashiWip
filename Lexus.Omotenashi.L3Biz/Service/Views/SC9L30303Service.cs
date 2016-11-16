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


    }
}
