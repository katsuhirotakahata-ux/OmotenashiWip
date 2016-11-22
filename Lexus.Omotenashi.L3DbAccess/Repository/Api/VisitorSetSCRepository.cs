using System;
using System.Collections.Generic;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Api;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IVisitorSetSCRepository _visitorSetSC = null;
        public IVisitorSetSCRepository VisitorSetSC
        {
            get { return _visitorSetSC ?? (_visitorSetSC = new VisitorSetSCRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    public class VisitorSetSCRepository : L3BaseRepository, IVisitorSetSCRepository
    {
        private const string FUNC_ID = "AC9L30704";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VisitorSetSCRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        public int UpdateVisitorSC(int rttId, string outaiSc)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- SC9L30704 応対SC紐づけ
                      UPDATE
                        TVWL225T
                      SET
                        TVWL225T.CD_OUTAISC = :outaiSc,
                        TVWL225T.DT_KOSIN   = :now,
                        TVWL225T.CD_KSNSYA  = :userId,
                        TVWL225T.CD_KSNKINO = :funcId
                      WHERE
                        TVWL225T.CD_RTT = :rttId";

                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                if (outaiSc == null)
                    cmd.Parameters.Add(new OracleParameter(":outaiSc", DBNull.Value));
                else
                    cmd.Parameters.Add(new OracleParameter(":outaiSc", outaiSc));
                cmd.Parameters.Add(new OracleParameter(":now", DateTime.Now));
                cmd.Parameters.Add(new OracleParameter(":funcId", FUNC_ID));
                cmd.Parameters.Add(new OracleParameter(":userId", UserId));

                int count = ExecuteNonQuery(cmd);

                return count;
            }
        }
    }
}
