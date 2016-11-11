using System;
using System.Data.Common;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;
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
        /// 在店区分
        /// （0：退店、1：在店）
        /// </summary>
        public string ExistKbn { get; set; }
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
        /// 引数チェック
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        private int CheckArgs(CommonKey commonKey, RegistOutside registOutside)
        {
            if (commonKey == null ||
                Util.IsNullOrEmpty(commonKey.KaisyaCd) ||
                Util.IsNullOrEmpty(commonKey.TenpoCd) ||
                registOutside == null ||
                Util.IsNullOrEmpty(registOutside.ExistKbn))
                return ReturnCode.ERR_ARG;
            else
                return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns></returns>
        public int Set(CommonKey commonKey, RegistOutside registOutside)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // NULLチェック
            int error = CheckArgs(commonKey, registOutside);
            if (error != ReturnCode.SUCCESS)
            {
                Log.Error(
                    LogUtil.CreateArgErrMsg(
                    FUNC_ID,
                    UserId,
                    error,
                    commonKey,
                    registOutside));
                return error;
            }

            DbTransaction txn = null;
            try
            {
                var now = DateTime.Now;

                // 来店者ステータス
                var visitor = new VisitorTenpoInfoT_DTO(FUNC_ID, UserId);

                //visitor.KbZaiten = registOutside.ExistKbn;
                //visitor.CdKaisya = commonKey.KaisyaCd;
                //visitor.CdTenpo = commonKey.TenpoCd;
                visitor.CdRtt = registOutside.RttCd;
                visitor.DtKosin = now;

                DbContext.Connection.Open();
                txn = DbContext.Connection.BeginTransaction();

                int count = 0;

                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, visitor.TableName + String.Format("-Update(在店区分={0})", registOutside.ExistKbn)));
                //if (registOutside.ExistKbn == L3Constant.DB.KB_ZAITEN.OUT)
                //{
                //    // 来店者ステータステーブル更新(退店)
                //    count = this.DbContext.visitorTenpoOut.UpdateTaiten(visitor, false, txn);
                //}
                //else if (registOutside.ExistKbn == L3Constant.DB.KB_ZAITEN.STAY)
                //{
                //    // 来店者ステータステーブル更新(在店)
                //    count = this.DbContext.visitorTenpoOut.UpdateZaiten(visitor, false, txn);
                //}
                Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, visitor.TableName + String.Format("-Update(在店区分={0})", registOutside.ExistKbn)));

                if (count == 0)
                {
                    Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, UserId, ReturnCode.ERR_DB_UPDATE, visitor));
                    if (txn != null)
                        txn.Rollback();
                    return ReturnCode.ERR_DB_UPDATE_L310T;
                }
                
                txn.Commit();
                DbContext.Connection.Close();
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
                if (txn != null)
                    txn.Rollback();
                return ReturnCode.ERR_SEQUENCE;
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }
        #endregion
    }
}
