using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;


namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private ITeicyaSijiService _teicyaSijiService = null;
        public ITeicyaSijiService teicyaSijiService
        {
            get { return _teicyaSijiService ?? (_teicyaSijiService = new TeicyaSijiService(this)); }
        }
    }
    #endregion

    #region 引数

    /// <summary>
    /// 呈茶指示データクラス
    /// </summary>
    public class ServingInstructInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int rttCd { get; set; }

        /// <summary>
        /// チップNo(1～99)
        /// </summary>
        public int chipNo { get; set; }

        /// <summary>
        /// 呈茶指示区分(0:取り消し 1:登録)
        /// </summary>
        public string instructKbn { get; set; }
    }

    #endregion

    public class TeicyaSijiService : BaseService<L3ServiceContext, L3DbAccessContext>, ITeicyaSijiService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30310";
        #endregion

        #region コンストラクタ
        public TeicyaSijiService(L3ServiceContext serviceContext)
            : base(serviceContext)
        {

        }
        #endregion

        public int Set(CommonKey cmnKey, ServingInstructInfo[] sevInfo, DbTransaction txn = null)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (cmnKey == null ||
                Util.IsNullOrEmpty(cmnKey.KaisyaCd) ||
                Util.IsNullOrEmpty(cmnKey.TenpoCd) ||
                sevInfo == null ||
                checkSev(sevInfo))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG, sevInfo));
                return ReturnCode.ERR_ARG;
            }
            // 現時刻取得
            DateTime now = DateTime.Now;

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

                //更新件数取得
                int count = sevInfo.Count<ServingInstructInfo>();

                // 更新ループ開始
                for (int i = 0; i < count;i++ )
                {
                    // 呈茶ステータス更新
                    int upd_Cnt = UpdateTeicyaSiji(cmnKey, sevInfo[i], txn, now);
                    if (upd_Cnt == 0)
                    {
                        Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, UserId, ReturnCode.ERR_DB_UPDATE_L301T));
                        if (txn != null && !isTran)
                            txn.Rollback();
                        return ReturnCode.ERR_DB_UPDATE_L301T;
                    }
                }

                // 登録ループ開始
                for (int i = 0; i < count;i++ )
                {
                    // 呈茶指示履歴登録
                    int ins_Cnt = InsertTeicyaSiji(cmnKey, sevInfo[i], txn, now);
                    if (ins_Cnt == 0)
                    {
                        Log.Error(LogUtil.CreateDbUpdateErrMsg(FUNC_ID, UserId, ReturnCode.ERR_DB_UPDATE_L302T));
                        if (txn != null && !isTran)
                            txn.Rollback();
                        return ReturnCode.ERR_DB_UPDATE_L302T;
                    }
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
                if (txn != null && !isTran)
                    txn.Rollback();
                return ReturnCode.ERR_SEQUENCE; // DB例外エラー
            }
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;

        }

        /// <summary>
        /// 呈茶指示データクラスNULLチェック
        /// </summary>
        /// <param name="sevInfo"></param>
        /// <returns></returns>
        private bool checkSev(ServingInstructInfo[] sevInfo)
        {
            // チェックフラグ
            bool flag = false;

            // ループ開始
            for (int i = 0; i < sevInfo.Count<ServingInstructInfo>(); i++)
            {
                if (Util.IsNullOrEmpty(sevInfo[i].instructKbn))
                {
                    flag = true;
                    break;
                }
            }
            return flag;
        }

        /// <summary>
        /// 呈茶指示情報を更新する：呈茶ステータス
        /// </summary>
        private int UpdateTeicyaSiji(CommonKey cmnKey, ServingInstructInfo sevInfo, DbTransaction txn, DateTime now)
        {
            //var updateData = new VisitorStatusT_DTO(FUNC_ID, UserId);
            var updateData = new VisitorTenpoInfoT_DTO(FUNC_ID, UserId);

            //// DB登録用変数
            //string flagSetVal = "";
            //// 呈茶指示区分チェック
            //if (sevInfo.instructKbn == L3Constant.DB.KB_TSIJIOPR.REGIST)
            //{
            //    flagSetVal = L3Constant.DB.KB_TSIJI.DOING;
            //}else{
            //    flagSetVal = L3Constant.DB.KB_TSIJI.NONE;
            //}

            // 更新内容
            //updateData.KbTsiji = flagSetVal;
            // 呈茶指示区分
            updateData.KbTeicyaSiji = (sevInfo.instructKbn == L3Constant.DB.KB_TSIJIOPR.REGIST) ? L3Constant.DB.KB_TSIJI.DOING : L3Constant.DB.KB_TSIJI.NONE;
            updateData.DtKosin = now;
            updateData.CdKsnsya = ServiceContext.ProgramId;

            // 更新条件
            updateData.CdKaisya = cmnKey.KaisyaCd;
            updateData.CdTenpo = cmnKey.TenpoCd;
            updateData.CdRtt = sevInfo.rttCd;
            updateData.NoRaitenChip = sevInfo.chipNo;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, updateData.TableName + "-Update-TeicyaSiji"));
            //int ret = DbContext.Update<VisitorStatusT_DTO>(updateData, false, txn);
            int ret = DbContext.Update<VisitorTenpoInfoT_DTO>(updateData, false, txn);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, updateData.TableName + "-Update-TeicyaSiji"));
            return ret;
        }

        /// <summary>
        /// 呈茶指示履歴テーブルを追加する
        /// </summary>
        private int InsertTeicyaSiji(CommonKey cmnKey, ServingInstructInfo sevInfo, DbTransaction txn, DateTime now)
        {
            // インスタンス生成
            var insertData = new TeicyaSijiHistoryT_DTO(FUNC_ID, UserId);
            

            //// 呈茶指示履歴テーブルの実績SEQ_NOの最大値 + 1
            //Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-Select-TeicyaSiji"));
            //int sijiSeqNumber = DbContext.Visitor.GetMaxSeqNoSiji(FUNC_ID,
            //                                                      cmnKey.KaisyaCd,
            //                                                      cmnKey.TenpoCd,
            //                                                      sevInfo.rttCd,
            //                                                      sevInfo.chipNo,
            //                                                      txn) + 1;
            //Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-Select-TeicyaSiji"));

            // 登録処理
            insertData.CdKaisya = cmnKey.KaisyaCd;
            insertData.CdTenpo = cmnKey.TenpoCd;
            insertData.CdRtt = sevInfo.rttCd;
            insertData.NoRaitenChip = sevInfo.chipNo;
            insertData.KbTeicyaSiji = sevInfo.instructKbn;
            insertData.DtTeicyaSiji = now;
            insertData.DtKosin = now;
            insertData.CdKsnkino = ServiceContext.ProgramId;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-Insert-TeicyaSijiRireki"));
            int ret = DbContext.Insert<TeicyaSijiHistoryT_DTO>(insertData, false, txn);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-Insert-TeicyaSijiRireki"));

            return ret;
        }

    }
}
