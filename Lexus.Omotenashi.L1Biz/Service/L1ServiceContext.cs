using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1Biz.Service.Interface;

namespace Lexus.Omotenashi.L1Biz.Service
{
    public class L1ServiceContext : BaseServiceContext
    {
        #region 変数定義
        private IGetReservationBatchService _GetReservationBatchService;
        private IReservationRefreshBatchService _ReservationRefreshBatchService;
        private ISC9L10101Service _SC9L10101Service;
        private ISC9L10108Service _SC9L10108Service;
        private ISmbReservationImportService _SmbReservationImport;
        private IIcjReservationImportService _IcjReservationImport;
        #endregion

        public L1ServiceContext(string programId)
            : base(programId, new L1DbAccessContext(programId))
        {
        }

        public L1ServiceContext(string programId, string hanbaitenCd)
            : base(programId, new L1DbAccessContext(programId))
        {
            this.SetCdHanbaitenFunc(() => hanbaitenCd);
        }

        public L1ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        public IGetReservationBatchService GetReservationBatch
        {
            get { return _GetReservationBatchService ?? (_GetReservationBatchService = BizProxy<IGetReservationBatchService>.Create(new GetReservationBatchService(this))); }
        }
        public IReservationRefreshBatchService ReservationRefreshBatch
        {
            get { return _ReservationRefreshBatchService ?? (_ReservationRefreshBatchService = BizProxy<IReservationRefreshBatchService>.Create(new ReservationRefreshBatchService(this))); }
        }
        public ISC9L10101Service SC9L10101Service
        {
            get { return _SC9L10101Service ?? (_SC9L10101Service = BizProxy<ISC9L10101Service>.Create(new SC9L10101Service((L1ServiceContext)this))); }
        }
        public ISC9L10108Service SC9L10108Service
        {
            get { return _SC9L10108Service ?? (_SC9L10108Service = BizProxy<ISC9L10108Service>.Create(new SC9L10108Service((L1ServiceContext)this))); }
        }
        public ISmbReservationImportService SmbReservationImport
        {
            get { return _SmbReservationImport ?? (_SmbReservationImport = BizProxy<ISmbReservationImportService>.Create(new SmbReservationImportService(this))); }
        }
        public IIcjReservationImportService IcjReservationImport
        {
            get { return _IcjReservationImport ?? (_IcjReservationImport = BizProxy<IIcjReservationImportService>.Create(new IcjReservationImportService(this))); }
        }
        #endregion
    }
}
