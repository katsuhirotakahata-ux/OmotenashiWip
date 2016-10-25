using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.Interface;

namespace Lexus.Omotenashi.L1DbAccess
{
    public class L1DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        private IGetReservationBatchRepository _GetReservationBatch;
        private IUpdReservationRepository _UpdReservation;
        private IGetLastestUpdateRepository _GetLastestUpdate;
        private IUpdLastestUpdateRepository _UpdLastestUpdate;
        private IGetRaitenMokutekiConversionRepository _GetRaitenMokutekiConversion;
        #endregion

        #region コンストラクタ
        public L1DbAccessContext(string programId)
            : base(programId)
        {
        }
        #endregion
        #region リポジトリ
        public IGetReservationBatchRepository GetReservationBatch
        {
            get { return _GetReservationBatch ?? (_GetReservationBatch = new GetReservationBatchRepository(this)); }
        }
        public IUpdReservationRepository Updreservation
        {
            get { return _UpdReservation ?? (_UpdReservation = new UpdReservationRepository(this)); }
        }
        public IGetLastestUpdateRepository LastestUpdate
        {
            get { return _GetLastestUpdate ?? (_GetLastestUpdate = new GetLastestUpdateRepository(_programId, UserId, _connection)); }
        }
        public IUpdLastestUpdateRepository UpdLastestUpdate
        {
            get { return _UpdLastestUpdate ?? (_UpdLastestUpdate = new UpdLastestUpdateRepository(_programId, UserId, _connection)); }
        }
        public IGetRaitenMokutekiConversionRepository GetRaitenMokutekiConversion
        {
            get { return _GetRaitenMokutekiConversion ?? (_GetRaitenMokutekiConversion = new GetRaitenMokutekiConversionRepository(_programId, UserId, _connection)); }
        }
        #endregion
    }
}
