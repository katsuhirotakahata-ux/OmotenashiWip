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
        private IReservationRefreshBatchRepository _ReservationRefreshBatch;
        private IUpdReservationRepository _UpdReservation;
        private IGetLastestUpdateRepository _GetLastestUpdate;
        private IUpdLastestUpdateRepository _UpdLastestUpdate;
        private IGetRaitenMokutekiConversionRepository _GetRaitenMokutekiConversion;
        private ISC9L10101Repository _SC9L10101Repository;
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
        public IReservationRefreshBatchRepository ReservationRefreshBatch
        {
            get { return _ReservationRefreshBatch ?? (_ReservationRefreshBatch = new ReservationRefreshBatchRepository(this)); }
        }
        public IUpdReservationRepository Updreservation
        {
            get { return _UpdReservation ?? (_UpdReservation = new UpdReservationRepository(this)); }
        }
        public IGetLastestUpdateRepository LastestUpdate
        {
            get { return _GetLastestUpdate ?? (_GetLastestUpdate = new GetLastestUpdateRepository(this)); }
        }
        public IUpdLastestUpdateRepository UpdLastestUpdate
        {
            get { return _UpdLastestUpdate ?? (_UpdLastestUpdate = new UpdLastestUpdateRepository(this)); }
        }
        public IGetRaitenMokutekiConversionRepository GetRaitenMokutekiConversion
        {
            get { return _GetRaitenMokutekiConversion ?? (_GetRaitenMokutekiConversion = new GetRaitenMokutekiConversionRepository(this)); }
        }
        public ISC9L10101Repository SC9L10101Repository
        {
            get { return _SC9L10101Repository ?? (_SC9L10101Repository = new SC9L10101Repository(this)); }
        }
        #endregion
    }
}
