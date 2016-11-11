using System;
using System.Data.Common;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Api;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ITeicyaResultRepository _teicyaResult = null;
        public ITeicyaResultRepository teicyaResult
        {
            get { return _teicyaResult ?? (_teicyaResult = new TeicyaResultRepository(_programId, UserId, _connection)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    class TeicyaResultRepository : L3BaseRepository, ITeicyaResultRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="conn"></param>
        public TeicyaResultRepository(string programId, string userId, DbConnection conn)
            : base(programId, userId, conn)
        {
        }

        /// <summary>
        /// 来店者ステータスの更新
        /// </summary>
        /// <param name="dto">呈茶ステータスDTO</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新対象</returns>
        public int UpdateVisitorStatus(VisitorTenpoInfoT_DTO dto, DbTransaction txn) 
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- 呈茶実績登録(AC9L30316)
                UPDATE
                  TVWL310T
                SET
                  NO_TABLE   = :tableNo,
                  DT_KOSIN   = :kosinDt,
                  CD_KSNSYA  = :ksnsyaCd,
                  CD_KSNKINO = :ksnkinoCd
                WHERE
                      CD_KAISYA = :kaisyaCd
                  AND CD_TENPO  = :tenpoCd
                  AND CD_RTT    = :rttCd
                  AND (CD_TAREA <> :tAreaCd
                   OR NO_TABLE  <> :tableNo)";

            //cmd.Add(":kaisyaCd", dto.CdKaisya);
            //cmd.Add(":tenpoCd", dto.CdTenpo);
            cmd.Add(":rttCd", dto.CdRtt);
            //cmd.Add(":tAreaCd", dto.CdTarea);
            cmd.Add(":tableNo", dto.NoTable);
            cmd.Add(":kosinDt", dto.DtKosin);
            cmd.Add(":ksnsyaCd", dto.CdKsnsya);
            cmd.Add(":ksnkinoCd", dto.CdKsnkino);

            if (txn != null)
                cmd.Transaction = txn;

            int count = cmd.ExecuteNonQuery();
            return count;
        }
    }
}
