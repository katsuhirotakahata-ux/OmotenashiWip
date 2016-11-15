using System;
using System.Data.Common;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IVisitorSetSCService _visitorSetSC = null;
        public IVisitorSetSCService visitorSetSC
        {
            get { return _visitorSetSC ?? (_visitorSetSC = new VisitorSetSCService((L3ServiceContext)this)); }
        }
    }
    #endregion

    #region 引数クラス
    /// <summary>
    /// 担当SC紐づけ情報クラス
    /// </summary>
    public class CombineSCInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int rttCd { get; set; }

        /// <summary>
        /// 応対SC社員コード
        /// </summary>
        public string syainCd { get; set; }

        /// <summary>
        /// 操作区分（0：紐づけ登録、1：紐づけ解除）
        /// </summary>
        public string operationKbn { get; set; }
    }
    #endregion
    
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    class VisitorSetSCService : BaseService<L3ServiceContext, L3DbAccessContext>, IVisitorSetSCService
    {

        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30704";
        #endregion

        #region 定数
        /// <summary>
        /// 操作区分
        /// </summary>
        public static class SCLink
        {
            /// <summary>
            /// 紐付け設定
            /// </summary>
            public const string REGIST = "0";
            /// <summary>
            /// 紐付け解除
            /// </summary>
            public const string CANCEL = "1";
        }

        #endregion  

        #region コンストラクタ
        public VisitorSetSCService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        public int Set(CommonKey cmnKey, CombineSCInfo cbSCInfo, DbTransaction txn = null) 
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
           
            try
            {
                // 入力チェック
                if (cmnKey == null ||
                    Util.IsNullOrEmpty(cmnKey.KaisyaCd) ||
                    Util.IsNullOrEmpty(cmnKey.TenpoCd) ||
                    cbSCInfo == null ||
                    Util.IsNullOrEmpty(cbSCInfo.syainCd) ||
                    Util.IsNullOrEmpty(cbSCInfo.operationKbn))
                {
                    Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG, cbSCInfo));
                    return ReturnCode.ERR_ARG;
                }
                // トランザクションの確認
                bool isTran = true;
                if (txn == null)
                {
                    isTran = false;
                    DbContext.Connection.Open();
                    txn = DbContext.Connection.BeginTransaction();
                }

                // 更新件数取得
                int ret = UpdateSCLink(cmnKey, cbSCInfo, txn);

                if(ret == 0)
                {
                    Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, UserId, ReturnCode.ERR_DB_UPDATE_L310T));
                    if (txn != null)
                        txn.Rollback();
                    return ReturnCode.ERR_DB_UPDATE_L310T;
                }

                if (!isTran)
                {
                    txn.Commit();
                    DbContext.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
                if (txn != null)
                    txn.Rollback();
                return ReturnCode.ERR_SEQUENCE; // DB例外エラー
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 担当SC紐付けする ：来店者ステータステーブル
        /// </summary>
        private int UpdateSCLink(CommonKey cmnKey, CombineSCInfo cbSCInfo ,DbTransaction txn)
        {
            VisitorTenpoInfoT_DTO updateData = new VisitorTenpoInfoT_DTO(FUNC_ID, UserId);

            // 紐付け設定時
            if (cbSCInfo.operationKbn == SCLink.REGIST)
            {
                //更新内容 社員CD
                //updateData.CdOutaisc = cbSCInfo.syainCd;
            }
            // 紐付け削除時
            if (cbSCInfo.operationKbn == SCLink.CANCEL)
            {
                //更新内容 NULL更新
                //updateData.CdOutaisc = DBNull.Value.ToString();
            }

            //更新時間
            updateData.DtKosin = DateTime.Now;
            // 更新条件
            //updateData.CdKaisya = cmnKey.KaisyaCd;
            //updateData.CdTenpo = cmnKey.TenpoCd;
            updateData.CdRtt = cbSCInfo.rttCd;

            // DB更新開始
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, updateData.TableName + "-Update-UpdateOperation-操作区分 = " + cbSCInfo.operationKbn));
            int ret = DbContext.Update<VisitorTenpoInfoT_DTO>(updateData, false, DbContext.TransactionHolder.Transaction);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, updateData.TableName + "-Update-UpdateOperation-操作区分 = " + cbSCInfo.operationKbn));

            return ret;
        }
        #endregion
    }
}
