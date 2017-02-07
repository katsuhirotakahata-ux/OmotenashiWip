using System;
using System.Data.Common;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Common;
using Lexus.Omotenashi.L3DbAccess.Repository.Common;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IVisitorRepository _visitor = null;
        public IVisitorRepository Visitor
        {
            get { return _visitor ?? (_visitor = new VisitorRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Common
{
    public class VisitorRepository : L3BaseRepository, IVisitorRepository
    {
         /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VisitorRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region シーケンス情報取得
        /// <summary>
        /// 車両移動履歴テーブルの移動SEQ_NOの最大値を取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="txn"></param>
        /// <returns>移動SEQ_NOの最大値</returns>
        public int GetMaxTeicyaJissekiRirekiSeqNo(string funcId, string kaisyaCd, string tenpoCd, int rttCd, DbTransaction txn)
        {
            var cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                "-- 呈茶実績履歴の実績SEQ_NOの最大値を取得(" + funcId + @")
                SELECT
                  NVL(MAX(NO_JISSEQ), 0)
                FROM
                  TVWL303T L303T
                WHERE
                      L303T.CD_KAISYA = :kaisyaCd
                  AND L303T.CD_TENPO  = :tenpoCd
                  AND L303T.CD_RTT    = :rttCd
                ";
            cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
            cmd.Parameters.Add(new OracleParameter(":rttCd", rttCd));
            if (txn != null)
                cmd.Transaction = txn;

            decimal ret = (decimal)cmd.ExecuteScalar();
            return Decimal.ToInt32(ret);
        }

        /// <summary>
        /// 呈茶指示履歴テーブルの指示SEQ_NOの最大値を取得
        /// </summary>
        /// <param name="funcId"></param> 
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="seqNo"></param>
        /// <param name="txn"></param>
        /// <returns>指示SEQ_NOの最大値</returns>
        public int GetMaxSeqNoSiji(string funcId,
                                   string kaisyaCd,
                                   string tenpoCd,
                                      int rttCd,
                                      int seqNo,
                            DbTransaction txn)
        {
            var cmd = this.Connection.CreateCommand();
            cmd.CommandText = @"
            -- 呈茶指示履歴テーブルの指示SEQ_NOの最大値を取得(" + funcId + @")
            SELECT
                   NVL(MAX(NO_TSIJISEQ), 0)
              FROM
                   TVWL302T L302T
             WHERE
                   L302T.CD_KAISYA   = :CD_KAISYA
               AND L302T.CD_TENPO    = :CD_TENPO
               AND L302T.CD_RTT      = :CD_RTT
               AND L302T.NU_SEQ      = :NU_SEQ
            ";

            cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
            cmd.Parameters.Add(new OracleParameter(":CD_RTT", rttCd));
            cmd.Parameters.Add(new OracleParameter(":NU_SEQ", seqNo));
            if (txn != null)
                cmd.Transaction = txn;

            decimal ret = (decimal)cmd.ExecuteScalar();
            return Decimal.ToInt32(ret);
        }

        /// <summary>
        /// スタッフスケジュールテーブルの指示SEQ_NOの最大値を取得
        /// </summary>
        /// <param name="funcId"></param> 
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="seqNo"></param>
        /// <param name="txn"></param>
        /// <returns>指示SEQ_NOの最大値</returns>
        public int GetMaxSeqNoStaffSchedule(string funcId,
                                            string kaisyaCd,
                                            string tenpoCd,
                                            string syainCd,
                                            DateTime date,
                                            DbTransaction txn)
        {
            var cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- スタッフスケジュールテーブルの指示SEQ_NOの最大値を取得(" + funcId + @")
                SELECT
                    NVL(MAX(NO_SEQ), 0)
                FROM
                    TVWL311T L311T
                WHERE
                        L311T.CD_KAISYA   = :CD_KAISYA
                    AND L311T.CD_TENPO    = :CD_TENPO
                    AND L311T.CD_SYAIN    = :CD_SYAIN
                    AND TRUNC(L311T.DT_SCHEDULE, 'DD') = TRUNC(:DT_SCHEDULE, 'DD')";

            cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
            cmd.Parameters.Add(new OracleParameter(":CD_SYAIN", syainCd));
            cmd.Parameters.Add(new OracleParameter(":DT_SCHEDULE", date));
            if (txn != null)
                cmd.Transaction = txn;

            decimal ret = (decimal)ExecuteScalar(cmd);
            return Decimal.ToInt32(ret);
        }
        #endregion
    }
}
