using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30403Service _SC9L30403 = null;

        public ISC9L30403Service SC9L30403
        {
            get { return _SC9L30403 ?? (_SC9L30403 = new SC9L30403Service(this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    public class SC9L30403Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30403Service
    {
        #region 変数

        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30403";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30403Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 駐車不可台数設定情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>駐車不可台数設定モデルリスト</returns>
        public SC9L30403Model GetPareaInfo(string kaisyaCd, string tenpoCd)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            /* 入力チェック */
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30403:GetPareaInfo  kaisyaCd)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30403:GetPareaInfo  tenpoCd)");
            }

            // 駐車不可台数情報の取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetNuDisableInfo"));
            List<SC9L30403_DTO> dtoList = DbContext.SC9L30403.GetNuDisableInfo(kaisyaCd, tenpoCd);

            SC9L30403Model model = new SC9L30403Model();
            List<L30403_PareaDisable> list = new List<L30403_PareaDisable>();
            DbUtil.SetDTOListValueFromDTOList<L30403_PareaDisable, SC9L30403_DTO>(list, dtoList);
            model.PareaDisable = list.ToArray();
            model.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return model;
        }
        #endregion
    }
}
