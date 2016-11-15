using System;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3Biz.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IVehicleInitStatusService _vehicleInitStatus = null;
        public IVehicleInitStatusService vehicleInitStatus
        {
            get { return _vehicleInitStatus ?? (_vehicleInitStatus = new VehicleInitStatusService(this)); }
        }
    }

    #endregion

    #region 引数クラス
    /// <summary>
    /// 受付情報データクラス
    /// </summary>
    public class ReceptionInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int RttCd { get; set; }

        /// <summary>
        /// 来店者クラス
        /// </summary>
        public VisitorInfo VisitorInfo { get; set; }

        /// <summary>
        /// 来店者車両クラス
        /// </summary>
        public VisitVehicleInfo VisitVehicleInfo { get; set; }       
    }

    /// <summary>
    /// 来店者クラス
    /// </summary>
    public class VisitorInfo
    {
        /// <summary>
        /// 来店者人数
        /// </summary>
        public int VisitorCount { get; set; }
    }

    /// <summary>
    /// 来店者車両クラス
    /// </summary>
    public class VisitVehicleInfo
    {
        /// <summary>
        /// 駐車場エリアCD
        /// </summary>
        public string PareaCd { get; set; }

        /// <summary>
        /// 駐車場入場日時
        /// </summary>
        public DateTime AdmissionDateTime { get; set; }
    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    /// <summary>
    /// ステータス初期登録
    /// </summary>
    public class VehicleInitStatusService : BaseService<L3ServiceContext, L3DbAccessContext>, IVehicleInitStatusService
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30312";

        /// <summary>
        /// 車両移動履歴テーブルの移動SEQ_NO初期値 = 1
        /// </summary>
        private readonly int FIRST_SEQ_NO = 1;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleInitStatusService(L3ServiceContext context)
            : base(context)
        {
        }

        #region メソッド
        /// <summary>
        /// 受付後、人・車管理で必要な情報を作成する
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        public int Regist(CommonKey ck, ReceptionInfo arg, DbTransaction txn = null)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (ck == null ||
                Util.IsNullOrEmpty(ck.KaisyaCd) ||
                Util.IsNullOrEmpty(ck.TenpoCd) ||
                arg == null ||
                (arg.VisitVehicleInfo != null && 
                  ( Util.IsNullOrEmpty(arg.VisitVehicleInfo.PareaCd) ||
                    Util.IsNullOrEmpty(arg.VisitVehicleInfo.AdmissionDateTime.ToString()))))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG, arg));
                return ReturnCode.ERR_ARG;
            }

            // DB更新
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

                DateTime now = DateTime.Now; // 現在時刻

                // 来店者情報を作成
                if (arg.VisitorInfo != null)
                {
                    // 来店者ステータスに新規レコード作成
                    InsertVisitorStatus(ck, arg, now, txn);

                    // 呈茶ステータスに来店者の数だけ新規レコード作成
                    for (var seq = 1; seq <= arg.VisitorInfo.VisitorCount; seq++)
                    {
                        InsertTeicyaStatus(ck, arg, seq, now, txn);
                    }
                }

                // 車両情報を作成
                if (arg.VisitVehicleInfo != null)
                {
                    // 車両ステータステーブルに新規レコード作成
                    InsertSyaryoStatus(ck, arg, now, txn);

                    // 車両移動履歴テーブルに新規レコード作成
                    InsertSyaryoIdoRirekiStatus(ck, arg, now, txn);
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
                return ReturnCode.ERR_SEQUENCE;
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 来店者ステータスに新規レコード作成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void InsertVisitorStatus(CommonKey ck, ReceptionInfo arg, DateTime now, DbTransaction txn)
        {
            var insertData = new VisitorTenpoInfoT_DTO(FUNC_ID, UserId);
            //insertData.CdKaisya = ck.KaisyaCd;
            //insertData.CdTenpo = ck.TenpoCd;
            insertData.CdRtt = arg.RttCd;
            //insertData.CdTarea = L3Constant.DB.KB_TAREA.ACCEPT_COMP;
            //insertData.KbZaiten = L3Constant.DB.KB_ZAITEN.STAY;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-InsertVisitorStatus"));
            DbContext.Insert<VisitorTenpoInfoT_DTO>(insertData, false, DbContext.TransactionHolder.Transaction);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-InsertVisitorStatus"));
        }

        /// <summary>
        /// 呈茶ステータスに新規レコード作成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="seq">連番</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void InsertTeicyaStatus(CommonKey ck, ReceptionInfo arg, int seq, DateTime now, DbTransaction txn)
        {
            var insertData = new VisitorStatusT_DTO(FUNC_ID, UserId);
            insertData.CdKaisya = ck.KaisyaCd;
            insertData.CdTenpo = ck.TenpoCd;
            insertData.CdRtt = arg.RttCd;
            //insertData.NuSeq = seq;
            //insertData.KbTsiji = L3Constant.DB.KB_TSIJI.NONE;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-InsertTeicyaStatus"));
            DbContext.Insert<VisitorStatusT_DTO>(insertData, false, DbContext.TransactionHolder.Transaction);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-InsertTeicyaStatus"));
        }

        /// <summary>
        /// 車両ステータステーブルに新規レコード作成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void InsertSyaryoStatus(CommonKey ck, ReceptionInfo arg, DateTime now, DbTransaction txn)
        {
            //var insertData = new TVWL306T_DTO(FUNC_ID, UserId);
            ////insertData.CdKaisya = ck.KaisyaCd;
            ////insertData.CdTenpo = ck.TenpoCd;
            //insertData.CdRtt = arg.RttCd;
            //insertData.CdParkingArea = arg.VisitVehicleInfo.PareaCd;
            //insertData.CdSttsWork = L3Constant.DB.CD_STTSWORK.WAIT;
            ////insertData.KbZaiten = L3Constant.DB.KB_ZAITEN.STAY;
            //insertData.KbSttsKaiso = L3Constant.DB.KB_KAISOST.NONE;

            //Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-InsertSyaryoStatus"));
            //DbContext.Insert<TVWL306T_DTO>(insertData, false, txn);
            //Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-InsertSyaryoStatus"));
        }

        /// <summary>
        /// 車両移動履歴テーブルに新規レコード作成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        private void InsertSyaryoIdoRirekiStatus(CommonKey ck, ReceptionInfo arg, DateTime now, DbTransaction txn)
        {
            //var insertData = new TVWL307T_DTO(FUNC_ID, UserId);
            ////insertData.CdKaisya = ck.KaisyaCd;
            ////insertData.CdTenpo = ck.TenpoCd;
            //insertData.CdRtt = arg.RttCd;
            //insertData.NoIdouSeq = FIRST_SEQ_NO;
            //insertData.CdParkingArea = arg.VisitVehicleInfo.PareaCd;
            //insertData.DtNyujyo = arg.VisitVehicleInfo.AdmissionDateTime;

            //Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-InsertSyaryoIdoRirekiStatus"));
            //DbContext.Insert<TVWL307T_DTO>(insertData, false, txn);
            //Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-InsertSyaryoIdoRirekiStatus"));
        }

        #endregion
    }
}
