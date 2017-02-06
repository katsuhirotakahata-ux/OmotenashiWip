using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30604Service _SC9L30604 = null;

        public ISC9L30604Service SC9L30604
        {
            get { return _SC9L30604 ?? (_SC9L30604 = new SC9L30604Service(this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3Biz.Service.Views
{

    public class SC9L30604Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30604Service
    {
        #region 変数
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30604";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30604Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 回送車両の情報を取得する
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="noChip"></param>
        /// <returns></returns>
        public SC9L30604Model GetKaisoVehicleInfo(CommonKey ck, decimal vclId)
        {
            SC9L30604Model ret = new SC9L30604Model();

            string CdKaisya = ck.KaisyaCd;
            string CdTenpo = ck.TenpoCd;

            // 会社コード
            if (string.IsNullOrEmpty(CdKaisya))
                throw new ArgumentException("Argment Err (SC9L30604:GetKaisoVehicleInfo  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(CdTenpo))
                throw new ArgumentException("Argment Err (SC9L30604:GetKaisoVehicleInfo  CdTenpo)");

            // 詳細画面で必要なパラメータをDBから取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetParameter"));

            Log.Trace(ck.StopWatchProgress("GetKaisoViechleInfo", string.Format("vclId:{0}", vclId.ToString())));
            SC9L30604_DTO rData = this.DbContext.SC9L30604.GetKaisoViechleInfo(CdKaisya, CdTenpo, vclId);
            ret.setParameter(rData);

            return ret;
        }

        #endregion
    }
}
