using System;
using System.Data.Common;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;


namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private ITeicyaResultService _registServingDrinkResult = null;
        public ITeicyaResultService RegistServingDrinkResult
        {
            get { return _registServingDrinkResult ?? (_registServingDrinkResult = new TeicyaResultService((L3ServiceContext)this)); }
        }
    }
    #endregion

    #region 引数クラス
    /// <summary>
    /// 呈茶実績データクラス
    /// </summary>
    public class ServingResultInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int RttCd { get; set; }

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        public string TAreaCd { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        public int SeqNo { get; set; }

        /// <summary>
        /// 呈茶不要区分（0：呈茶　1：不要）
        /// </summary>
        public string HuyoKbn { get; set; }

        /// <summary>
        /// 呈茶ドリンクID
        /// </summary>
        public string DrinkId { get; set; }

        /// <summary>
        /// 呈茶日時
        /// </summary>
        public DateTime ServingDateTime { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        public string TableNo { get; set; }
    }
    #endregion
    
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    class TeicyaResultService : BaseService<L3ServiceContext, L3DbAccessContext>, ITeicyaResultService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30316";
        #endregion

        #region コンストラクタ
        public TeicyaResultService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 呈茶実績登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">呈茶実績データクラス</param>
        /// <returns>終了コード</returns>
        public int Set(CommonKey ck, ServingResultInfo arg, DbTransaction txn = null)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (ck == null ||
                Util.IsNullOrEmpty(ck.KaisyaCd) ||
                Util.IsNullOrEmpty(ck.TenpoCd) ||
                arg == null ||
                Util.IsNullOrEmpty(arg.HuyoKbn) ||
                Util.IsNullOrEmpty(arg.DrinkId) ||
                Util.IsNullOrEmpty(arg.ServingDateTime.ToString()) ||
                Util.IsNullOrEmpty(arg.TAreaCd) ||
                Util.IsNullOrEmpty(arg.TableNo))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG, arg));
                return ReturnCode.ERR_ARG;
            }

            DateTime now = DateTime.Now;

            // DB操作
            try
            {
                // トランザクションの確認
                bool isTran = true;               
                if (txn == null)
                {
                    isTran = false;
                    DbContext.Connection.Open();
                    txn = DbContext.Connection.BeginTransaction();
                }

                // 来店者ステータスの更新レコード件数を取得
                //Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, "TVWL310T-UpdateVisitorStatus"));
                //int count = DbContext.teicyaResult.GetCountVistorStatus(ck.KaisyaCd, ck.TenpoCd, arg.RttCd, arg.TAreaCd, arg.TableNo, txn);
                //Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, "TVWL310T-UpdateVisitorStatus"));
                //if (count > 0)
                //{
                // 呈茶実績情報を更新する：来店者ステータス
                UpdateVisitorStatus(ck, arg, txn, now);
                //}

                // 呈茶実績情報を更新する：呈茶ステータス
                int count = UpdateTeicyaStatus(ck, arg, txn, now);
                if (count == 0)
                {
                    Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, ck.TenpoCd, ReturnCode.ERR_DB_UPDATE_L301T));
                    if (txn != null)
                        txn.Rollback();
                    return ReturnCode.ERR_DB_UPDATE_L301T;
                }
                
                // 呈茶実績履歴テーブルを追加する
                InsertTeicyaJissekiRireki(ck, arg, txn, now);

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
        /// 呈茶実績情報を更新する：来店者ステータス
        /// </summary>
        private void UpdateVisitorStatus(CommonKey ck, ServingResultInfo arg, DbTransaction txn, DateTime now)
        {
            var updateData = new VisitorTenpoInfoT_DTO(FUNC_ID, UserId);
            // 更新内容
            updateData.NoTable = int.Parse(arg.TableNo);
            updateData.DtKosin = now;
            // 更新条件
            //updateData.CdKaisya = ck.KaisyaCd;
            //updateData.CdTenpo = ck.TenpoCd;
            updateData.CdRtt = arg.RttCd;
            //updateData.CdTarea = arg.TAreaCd;
            updateData.NoTable = int.Parse(arg.TableNo);

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, updateData.TableName + "-UpdateVisitorStatus"));
            DbContext.teicyaResult.UpdateVisitorStatus(updateData, txn);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, updateData.TableName + "-UpdateVisitorStatus"));
        }

        /// <summary>
        /// 呈茶実績情報を更新する：呈茶ステータス
        /// </summary>
        /// <returns>更新件数</returns>
        private int UpdateTeicyaStatus(CommonKey ck, ServingResultInfo arg, DbTransaction txn, DateTime now)
        {
            var updateTeicyaStatus = new VisitorStatusT_DTO(FUNC_ID, UserId);
            // 更新内容
            //updateTeicyaStatus.KbTsiji = L3Constant.DB.KB_TSIJI.NONE;
            updateTeicyaStatus.KbThuyou = arg.HuyoKbn;
            updateTeicyaStatus.DtKosin = now;
            // 更新条件
            updateTeicyaStatus.CdKaisya = ck.KaisyaCd;
            updateTeicyaStatus.CdTenpo = ck.TenpoCd;
            updateTeicyaStatus.CdRtt = arg.RttCd;
            //updateTeicyaStatus.NuSeq = arg.SeqNo;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, updateTeicyaStatus.TableName + "-UpdateTeicyaStatus"));
            int count = DbContext.Update<VisitorStatusT_DTO>(updateTeicyaStatus, false, txn);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, updateTeicyaStatus.TableName + "-UpdateTeicyaStatus"));
            return count;
        }

        /// <summary>
        /// 呈茶実績履歴テーブルを追加する
        /// </summary>
        private void InsertTeicyaJissekiRireki(CommonKey ck, ServingResultInfo arg, DbTransaction txn, DateTime now)
        {
            // 呈茶実績履歴テーブルの実績SEQ_NOの最大値 + 1
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, "TVWL303T-Select-TeicyaJissekiRireki"));
            int seqNumber = DbContext.Visitor.GetMaxTeicyaJissekiRirekiSeqNo(FUNC_ID, ck.KaisyaCd, ck.TenpoCd, arg.RttCd, txn) + 1;
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, "TVWL303T-Select-TeicyaJissekiRireki"));

            var insertData = new TeicyaActualHistoryT_DTO(FUNC_ID, UserId);
            //insertData.CdKaisya = ck.KaisyaCd;
            //insertData.CdTenpo = ck.TenpoCd;
            insertData.CdRtt = arg.RttCd;
            insertData.NuSeq = arg.SeqNo;
            //insertData.NoJisseq = seqNumber;
            insertData.CdDrink = arg.DrinkId;
            insertData.DtTeicya = arg.ServingDateTime;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-Insert-TeicyaJissekiRireki"));
            DbContext.Insert<TeicyaActualHistoryT_DTO>(insertData, false, txn);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-Insert-TeicyaJissekiRireki"));

        }
        #endregion
    }
}
