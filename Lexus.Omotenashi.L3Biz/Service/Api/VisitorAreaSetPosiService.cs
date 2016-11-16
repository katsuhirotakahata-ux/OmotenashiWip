using System;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IVisitorAreaSetPosiService _visitorAreaSetPosi = null;
        public IVisitorAreaSetPosiService VisitorAreaSetPosi
        {
            get { return _visitorAreaSetPosi ?? (_visitorAreaSetPosi = new VisitorAreaSetPosiService((L3ServiceContext)this)); }
        }
    }
    #endregion

    #region 引数クラス
    public class VisitorAreaInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int RttCd { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public int ChipNo { get; set; }

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        public string TAreaCd { get; set; }

        /// <summary>
        /// 呈茶指示実行フラグ
        /// </summary>
        public bool TSijiFlag { get; set; }
    }
    #endregion

    class VisitorAreaSetPosiService : BaseService<L3ServiceContext, L3DbAccessContext>, IVisitorAreaSetPosiService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30301";
        #endregion

        #region コンストラクタ
        public VisitorAreaSetPosiService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 店内お客様位置登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">来店者位置クラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        public int Set(CommonKey ck, VisitorAreaInfo arg, DbTransaction txn = null)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (ck == null ||
                Util.IsNullOrEmpty(ck.KaisyaCd, true) ||
                Util.IsNullOrEmpty(ck.TenpoCd, true) ||
                arg == null ||
                Util.IsNullOrEmpty(arg.TAreaCd, true))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG, arg));
                return ReturnCode.ERR_ARG;
            }

            DateTime now = DateTime.Now; // 現在時刻

            // DB操作
            bool isTran = true;
            try
            {
                // トランザクションの確認
                if (txn == null)
                {
                    isTran = false;
                    DbContext.Connection.Open();
                    txn = DbContext.Connection.BeginTransaction();
                }

                // 来店者ステータス情報の更新
                int count = UpdateVisitorStatus(ck, arg, now, txn);
                if (count == 0)
                {
                    Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, UserId, ReturnCode.ERR_DB_UPDATE_L310T));
                    if (txn != null && !isTran)
                        txn.Rollback();
                    return ReturnCode.ERR_DB_UPDATE_L310T;
                }

                if (arg.TSijiFlag)
                {
                    // 呈茶指示登録API実行
                    var si = new ServingInstructInfo();
                    si.rttCd = arg.RttCd;
                    si.instructKbn = L3Constant.DB.KB_TSIJIOPR.REGIST;
                    //2016-11-16 一時的にコメントアウト todo[以下の処理は復旧する事 kurahashi]
                    //var ret = this.ServiceContext.teicyaSijiService.Set(ck, new[] { si }, txn);
                    //if (ret != ReturnCode.SUCCESS)
                    //{
                    //    if (txn != null && !isTran)
                    //    {
                    //        txn.Rollback();
                    //    }
                    //    return ret;
                    //}
                    // 呈茶通知
                    var pushResult = ServiceContext.L3PushNotify.SendNotifyTeicya(FUNC_ID, ck, arg.RttCd, arg.ChipNo);
                    if (pushResult.Result != PushNotify.OK)
                    {
                    }
                }

                // TODO: テーブルNo登録API実行
                var l0 = new L0ServiceContext(FUNC_ID);
                //l0.VisitorTable.Set(ck.KaisyaCd, ck.TenpoCd, arg.RttCd, arg.ChipNo, arg.TAreaCd, null);

                if (!isTran)
                {
                    txn.Commit();
                    DbContext.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
                if (txn != null && !isTran)
                    txn.Rollback();
                return ReturnCode.ERR_SEQUENCE; // DB例外エラー
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 来店者ステータス情報の更新
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">来店者位置クラス</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        private int UpdateVisitorStatus(CommonKey ck, VisitorAreaInfo arg, DateTime now, DbTransaction txn)
        {
            var updateData = new VisitorTenpoInfoT_DTO(FUNC_ID, UserId);
            // 更新内容
            updateData.CdTenpoArea = arg.TAreaCd;
            updateData.DtKosin = now;
            // 更新条件
            updateData.CdKaisya = ck.KaisyaCd;
            updateData.CdTenpo = ck.TenpoCd;
            updateData.CdRtt = arg.RttCd;
            updateData.NoRaitenChip = arg.ChipNo;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, updateData.TableName + "-UpdateVisitorStatus"));
            int count = DbContext.visitorAreaSetPosi.UpdateVisitorStatus(updateData, txn);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, updateData.TableName + "-UpdateVisitorStatus"));
            return count;
        }

        #endregion
    }
}
