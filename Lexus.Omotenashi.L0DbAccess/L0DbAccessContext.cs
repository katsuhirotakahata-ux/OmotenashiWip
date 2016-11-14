using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class L0DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        private IAtscLoginRepository _AtscLogin;
        private IDummyLoginRepository _DummyLogin;
        private IGetMessageRepository _GetMessage;
        private IGeneralNotificationRepository _GeneralPurposeNotification;
        private IGetReservationListRepository _ReservationList;
        private IGetSettingMasterRepository _SettingMaster;
        private IOC9L00212Repository _OC9L00212;
        private IOC9L00213Repository _OC9L00213;
        private IFaceAuthenticationRepository _FaceAuthenticationRepository;
        #endregion

        #region コンストラクタ
        public L0DbAccessContext(string programId)
            : base(programId)
        {
        }

        public L0DbAccessContext(string programId, DbConnection dbConnection)
            : base(programId, dbConnection)
        {
        }
        #endregion

        #region リポジトリ
        public IAtscLoginRepository AtscLogin
        {
            get { return _AtscLogin ?? (_AtscLogin = new AtscLoginRepository(_programId, UserId, _connection)); }
        }
        public IDummyLoginRepository DummyLogin
        {
            get { return _DummyLogin ?? (_DummyLogin = new DummyLoginRepository(_programId, UserId, _connection)); }
        }
        public IGetMessageRepository GetMessage
        {
            get { return _GetMessage ?? (_GetMessage = new GetMessageRepository(_programId, UserId, _connection)); }
        }
        public IGeneralNotificationRepository GeneralPurposeNotification
        {
            get { return _GeneralPurposeNotification ?? (_GeneralPurposeNotification = new GeneralNotificationRepository(_programId, UserId, _connection)); }
        }
        public IGetReservationListRepository GetReservationList
        {
            get { return _ReservationList ?? (_ReservationList = new GetReservationListRepository(_programId, UserId, _connection)); }
        }
        public IGetSettingMasterRepository GetSettingMaster
        {
            get { return _SettingMaster ?? (_SettingMaster = new GetSettingMasterRepository(_programId, UserId, _connection)); }
        }
        public IOC9L00212Repository OC9L00212
        {
            get { return _OC9L00212 ?? (_OC9L00212 = new OC9L00212Repository(_programId, UserId, _connection)); }
        }
        public IOC9L00213Repository OC9L00213
        {
            get { return _OC9L00213 ?? (_OC9L00213 = new OC9L00213Repository(_programId, UserId, _connection)); }
        }
        public IFaceAuthenticationRepository FaceAuthenticationRepository
        {
            get { return _FaceAuthenticationRepository ?? (_FaceAuthenticationRepository = new FaceAuthenticationRepository(_programId, UserId, _connection)); }
        }
        #endregion
    }
}
