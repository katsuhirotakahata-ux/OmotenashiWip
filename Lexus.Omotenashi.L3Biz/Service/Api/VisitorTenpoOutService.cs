using System;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IVisitorTenpoOutService _visitorTenpoOut = null;
        public IVisitorTenpoOutService visitorTenpoOut
        {
            get { return _visitorTenpoOut ?? (_visitorTenpoOut = new VisitorTenpoOutService(this)); }
        }
    }
    #endregion

    #region 引数クラス
    /// <summary>
    /// 退店登録クラス
    /// </summary>
    public class RegistOutside
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int RttCd { get; set; }

        /// <summary>
        /// 退店区分
        /// （0：取消、1：登録）
        /// </summary>
        public string ExistKbn { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public int[] CstmrCd { get; set; }
    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class VisitorTenpoOutService : BaseService<L3ServiceContext, L3DbAccessContext>, IVisitorTenpoOutService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30703";

        /// <summary>
        /// 退店区分
        /// </summary>
        public static class KB_TAITEN
        {
            /// <summary>
            /// 取消
            /// </summary>
            public const string CANCEL = "0";

            /// <summary>
            /// 登録
            /// </summary>
            public const string REGISTER = "1";
        }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VisitorTenpoOutService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public int Set(CommonKey ck, RegistOutside registOutside)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (ck == null ||
                Util.IsNullOrEmpty(ck.KaisyaCd) ||
                Util.IsNullOrEmpty(ck.TenpoCd) ||
                registOutside == null ||
                Util.IsNullOrEmpty(registOutside.ExistKbn))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG, registOutside));
                return ReturnCode.ERR_ARG;
            }

            // 来店者/同伴者ステータスの生成、情報設定
            var visitor = new VisitorStatusT_DTO(FUNC_ID, UserId);
            visitor.CdKaisya = ck.KaisyaCd;
            visitor.CdTenpo = ck.TenpoCd;
            visitor.CdRtt = registOutside.RttCd;

            int count = 0;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, visitor.TableName + String.Format("-Update(退店区分={0})", registOutside.ExistKbn)));
            // 退店区分が　0　の場合
            if (registOutside.ExistKbn == KB_TAITEN.CANCEL)
            {
                // 退店取消
                count = this.DbContext.visitorTenpoOut.CancelTaiten(visitor, registOutside.CstmrCd);
            }
            // 退店区分が　1　の場合
            else if (registOutside.ExistKbn == KB_TAITEN.REGISTER)
            {
                // 退店登録
                count = this.DbContext.visitorTenpoOut.RegisterTaiten(visitor, registOutside.CstmrCd);
            }
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, visitor.TableName + String.Format("-Update(退店区分={0})", registOutside.ExistKbn)));

            // 更新チェック
            if (count == 0)
            {
                Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, UserId, ReturnCode.ERR_DB_UPDATE_L301T, visitor));
                return ReturnCode.ERR_DB_UPDATE_L301T;
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }
        #endregion
    }
}
