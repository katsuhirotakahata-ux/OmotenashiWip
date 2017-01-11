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
        private ISC9L30405Service _SC9L30405 = null;

        public ISC9L30405Service SC9L30405
        {
            get { return _SC9L30405 ?? (_SC9L30405 = new SC9L30405Service(this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3Biz.Service.Views
{

    public class SC9L30405Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30405Service
    {
        #region 変数

        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30405";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30405Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 車両検索結果一覧情報の取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="NoNoseiri">登録NO整理番号</param>
        /// <returns>車両検索結果一覧モデル</returns>
        public SC9L30405Model GetViechleInfo(CommonKey ck, string NoNoseiri)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            /* 入力チェック */
            // 会社コード
            if (string.IsNullOrEmpty(ck.KaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30403:GetPareaInfo  kaisyaCd)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(ck.TenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30403:GetPareaInfo  tenpoCd)");
            }
            // 登録NO整理番号
            if (string.IsNullOrEmpty(NoNoseiri))
            {
                throw new ArgumentException("Argment Err (SC9L30403:GetPareaInfo  NoNoseiri)");
            }

            // 車輌検索一覧情報の取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViechleInfo"));
            List<SC9L30405_DTO> dtoList = DbContext.SC9L30405.GetViechleInfo(ck.KaisyaCd, ck.TenpoCd, NoNoseiri);

            SC9L30405Model model = new SC9L30405Model();
            List<L30405_ViechleSerach> list = new List<L30405_ViechleSerach>();
            DbUtil.SetDTOListValueFromDTOList<L30405_ViechleSerach, SC9L30405_DTO>(list, dtoList);
            model.VichleSearch = list.ToArray();

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return model;
        }
        #endregion
    }
}
