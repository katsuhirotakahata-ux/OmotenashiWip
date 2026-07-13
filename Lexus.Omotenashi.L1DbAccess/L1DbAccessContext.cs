using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.Interface;
using Lexus.Omotenashi.Common.MVCUtil;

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
        private ISC9L10108Repository _SC9L10108Repository;
        private ISmbReservationImportRepository _SmbReservationImport;
        private IIcjReservationImportRepository _IcjReservationImport;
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
            get { return _GetReservationBatch ?? (_GetReservationBatch = DbProxy<IGetReservationBatchRepository>.Create(new GetReservationBatchRepository(this))); }
        }
        public IReservationRefreshBatchRepository ReservationRefreshBatch
        {
            get { return _ReservationRefreshBatch ?? (_ReservationRefreshBatch = DbProxy<IReservationRefreshBatchRepository>.Create(new ReservationRefreshBatchRepository(this))); }
        }
        public IUpdReservationRepository Updreservation
        {
            get { return _UpdReservation ?? (_UpdReservation = DbProxy<IUpdReservationRepository>.Create(new UpdReservationRepository(this))); }
        }
        public IGetLastestUpdateRepository LastestUpdate
        {
            get { return _GetLastestUpdate ?? (_GetLastestUpdate = DbProxy<IGetLastestUpdateRepository>.Create(new GetLastestUpdateRepository(this))); }
        }
        public IUpdLastestUpdateRepository UpdLastestUpdate
        {
            get { return _UpdLastestUpdate ?? (_UpdLastestUpdate = DbProxy<IUpdLastestUpdateRepository>.Create(new UpdLastestUpdateRepository(this))); }
        }
        public IGetRaitenMokutekiConversionRepository GetRaitenMokutekiConversion
        {
            get { return _GetRaitenMokutekiConversion ?? (_GetRaitenMokutekiConversion = DbProxy<IGetRaitenMokutekiConversionRepository>.Create(new GetRaitenMokutekiConversionRepository(this))); }
        }
        public ISC9L10101Repository SC9L10101Repository
        {
            get { return _SC9L10101Repository ?? (_SC9L10101Repository = DbProxy<ISC9L10101Repository>.Create(new SC9L10101Repository(this))); }
        }
        public ISC9L10108Repository SC9L10108Repository
        {
            get { return _SC9L10108Repository ?? (_SC9L10108Repository = DbProxy<ISC9L10108Repository>.Create(new SC9L10108Repository(this))); }
        }
        public ISmbReservationImportRepository SmbReservationImport
        {
            get { return _SmbReservationImport ?? (_SmbReservationImport = DbProxy<ISmbReservationImportRepository>.Create(new SmbReservationImportRepository(this))); }
        }
        public IIcjReservationImportRepository IcjReservationImport
        {
            get { return _IcjReservationImport ?? (_IcjReservationImport = DbProxy<IIcjReservationImportRepository>.Create(new IcjReservationImportRepository(this))); }
        }
        #endregion
    }
}
