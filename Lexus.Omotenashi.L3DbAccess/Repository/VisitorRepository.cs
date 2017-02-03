using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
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

        /// <summary>
        /// スタッフ行動マスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public IEnumerable<StaffActionM_DTO> GetStaffActions(string funcId, string cdKaisya, string cdTenpo)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- スタッフ行動マスタ取得
                      SELECT
                        L313M.KB_ACTION,
                        L313M.MJ_ACTION,
                        L313M.KB_COLOR,
                        L313M.KB_DETAIL1,
                        L313M.KB_DETAIL2,
                        L313M.NO_ORDER
                      FROM
                        TVWL313M L313M
                      WHERE
                            L313M.CD_KAISYA = :kaisya
                        AND L313M.CD_TENPO  = :tenpo
                        AND L313M.KB_USED   = :used
                      ORDER BY
                        L313M.NO_ORDER";
                cmd.Parameters.Add(new OracleParameter(":kaisya", cdKaisya));
                cmd.Parameters.Add(new OracleParameter(":tenpo", cdTenpo));
                cmd.Parameters.Add(new OracleParameter(":used", L3Constant.DB.KB_USED.USED));
                Fill(dt, cmd);

                var result = new List<StaffActionM_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// スケジュール登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        public int InsertStaffSchedule(string kaisyaCd, string tenpoCd, StaffScheduleT_DTO dto)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- スケジュール登録
                      INSERT INTO TVWL311T (
                        CD_KAISYA,
                        CD_TENPO,
                        CD_SYAIN,
                        DT_SCHEDULE,
                        NO_SEQ,
                        KB_SCHEDULE,
                        MJ_SCHEDULE,
                        DT_SCHESTAT,
                        DT_SCHEEND,
                        DT_SAKUSEI,
                        DT_KOSIN,
                        CD_SKSISYA,
                        CD_KSNSYA,
                        CD_SKSIKINO,
                        CD_KSNKINO)
                      VALUES (
                        :kaisya,
                        :tenpo,
                        :syain,
                        :sche,
                        :seqNo,
                        :scheKb,
                        :scheStr,
                        :scheStart,
                        :scheEnd,
                        :now,
                        :now,
                        :userId,
                        :userId,
                        :app,
                        :app)";
                var now = DateTime.Now;
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpo", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":syain", dto.CdSyain));
                cmd.Parameters.Add(new OracleParameter(":seqNo", dto.NoSeq));
                cmd.Parameters.Add(new OracleParameter(":sche", dto.DtSchedule));
                cmd.Parameters.Add(new OracleParameter(":scheKb", dto.KbSchedule));
                if (string.IsNullOrEmpty(dto.MjSchedule))
                {
                    cmd.Parameters.Add(new OracleParameter(":scheStr", DBNull.Value));
                }
                else
                {
                    cmd.Parameters.Add(new OracleParameter(":scheStr", dto.MjSchedule));
                }
                cmd.Parameters.Add(new OracleParameter(":scheStart", dto.DtScheduleStart));
                if (dto.DtScheduleEnd.HasValue)
                {
                    cmd.Parameters.Add(new OracleParameter(":scheEnd", dto.DtScheduleEnd));
                }
                else
                {
                    cmd.Parameters.Add(new OracleParameter(":scheEnd", DBNull.Value));
                }

                cmd.Parameters.Add(new OracleParameter(":now", now));
                cmd.Parameters.Add(new OracleParameter(":userId", UserId));
                cmd.Parameters.Add(new OracleParameter(":app", ProgramId));

                return ExecuteNonQuery(cmd);
            }
        }
    }
}
