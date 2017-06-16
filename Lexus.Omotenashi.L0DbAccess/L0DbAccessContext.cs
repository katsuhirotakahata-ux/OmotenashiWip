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
    public partial class L0DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        private IAtscLoginRepository _AtscLogin;
        private IDummyLoginRepository _DummyLogin;
        private IGetMessageRepository _GetMessage;
        private IGeneralNotificationRepository _GeneralPurposeNotification;
        private IGetReservationListRepository _ReservationList;
        private IGetSettingMasterRepository _SettingMaster;
        private IChangeUtilityRepository _ChangeUtility;
        private ICustomerDetailsRepository _CustomerDetails;
        private IOC9L00212Repository _OC9L00212;
        private IOC9L00213Repository _OC9L00213;
        private IFaceAuthenticationRepository _FaceAuthenticationRepository;
        private IReservationsCustomerRepository _ReservationsCustomer;
        private IReservationRepository _ReservationRepository;
        private IOC9L00214Repository _OC9L00214;
        private IOC9L00215Repository _OC9L00215;
        private IOC9L00216Repository _OC9L00216;
        private ITenpoFloorRepository _TenpoFloorRepository;
        private ITenpoAreaRepository _VisitorTable;
        private ITeicyaRepository _TeicyaRepository;
        private IVisitorRepository _VisitorRepository;
        private IVisitorChipRepository _VisitorChipRepository;
        private IOmotenashiKokyakuRepository _OmotenashiKokyakuRepository;
        private IOmotenashiSyaryoRepository _OmotenashiSyaryoRepository;
        private INotifyVisitInfomationRepository _NotifyVisitInfomationRepository;
        private ISC9L00402Repository _SC9L00402Repository;
        private ISC9L00242Repository _SC9L00242Repository;
        private ISC9L00225Repository _SC9L00225Repository;
        private INotifyVisitRepository _NotifyVisitRepository;
        private ISendNotifyUpdateCustomerInfoRepository _sendNotifyUpdateCustomerInfo;
        private IIC9L00303Repository _IC9L00303Repository;
        private IIC9L00304Repository _IC9L00304Repository;
        private IVehicleWashReservationRepository _VehicleWashReservationRepository;
        private IVehicleWashRepository _VehicleWash;
        private IReceptionRepository _ReceptionRepository;
        private ICreateReservationRepository _CreateReservation;
        private INotificationHistoryRepository _NotificationHistory;
        private IGetCustomerDisplayNameRepository _GetCustomerDisplayName;
        private IDetailCommonHeaderRepository _DetailCommonHeader;
        private ISC9L00243Repository _SC9L00243Repository;
        private IPurposeRepository _PurposeRepository;
        private IGoyomeiRepository _Goyomei;
        private ICautionRepository _Caution;
        private ITransferOfRepository _TransferOf;
        private ISyameiRepository _Syamei;
        private ICautionMasterRepository _CautionMaster;
        private IGoyomeiMasterRepository _GoyomeiMaster;
        private ITransferOfMasterRepository _TransferOfMaster;
        private IVisitPurposeInfoRepository _VisitPurposeInfo;
        private IMemoRepository _MemoRepository;
        private IFacilityReservationRepository _FacilityReservation;
        private IKeyTagLabelRepository _KeyTagLabel;
        private IVehicleConditionRepository _VehicleCondition;
        #endregion

        #region コンストラクタ
        public L0DbAccessContext(string programId)
            : base(programId)
        {
        }

        public L0DbAccessContext(string programId, DbConnection dbConnection, TransactionHolder tranHolder)
            : base(programId, dbConnection, tranHolder)
        {
        }
        #endregion

        #region リポジトリ
        public IAtscLoginRepository AtscLogin
        {
            get { return _AtscLogin ?? (_AtscLogin = new AtscLoginRepository(this)); }
        }
        public IDummyLoginRepository DummyLogin
        {
            get { return _DummyLogin ?? (_DummyLogin = new DummyLoginRepository(this)); }
        }
        public IGetMessageRepository GetMessage
        {
            get { return _GetMessage ?? (_GetMessage = new GetMessageRepository(this)); }
        }
        public IGeneralNotificationRepository GeneralPurposeNotification
        {
            get { return _GeneralPurposeNotification ?? (_GeneralPurposeNotification = new GeneralNotificationRepository(this)); }
        }
        public IGetReservationListRepository GetReservationList
        {
            get { return _ReservationList ?? (_ReservationList = new GetReservationListRepository(this)); }
        }
        public IGetSettingMasterRepository GetSettingMaster
        {
            get { return _SettingMaster ?? (_SettingMaster = new GetSettingMasterRepository(this)); }
        }
        public IChangeUtilityRepository ChangeUtility
        {
            get { return _ChangeUtility ?? (_ChangeUtility = new ChangeUtilityRepository(this)); }
        }
        public ICustomerDetailsRepository CustomerDetails
        {
            get { return _CustomerDetails ?? (_CustomerDetails = new CustomerDetailsRepository(this)); }
        }
        public IOC9L00214Repository OC9L00214
        {
            get { return _OC9L00214 ?? (_OC9L00214 = new OC9L00214Repository(this)); }
        }
        public IOC9L00215Repository OC9L00215
        {
            get { return _OC9L00215 ?? (_OC9L00215 = new OC9L00215Repository(this)); }
        }
        public IOC9L00212Repository OC9L00212
        {
            get { return _OC9L00212 ?? (_OC9L00212 = new OC9L00212Repository(this)); }
        }
        public IOC9L00213Repository OC9L00213
        {
            get { return _OC9L00213 ?? (_OC9L00213 = new OC9L00213Repository(this)); }
        }
        public IFaceAuthenticationRepository FaceAuthenticationRepository
        {
            get { return _FaceAuthenticationRepository ?? (_FaceAuthenticationRepository = new FaceAuthenticationRepository(this)); }
        }
        public IReservationsCustomerRepository ReservationsCustomer
        {
            get { return _ReservationsCustomer ?? (_ReservationsCustomer = new ReservationsCustomerRepository(this)); }
        }
        public IReservationRepository ReservationRepository
        {
            get { return _ReservationRepository ?? (_ReservationRepository = new ReservationRepository(this)); }
        }
        public IOC9L00216Repository OC9L00216
        {
            get { return _OC9L00216 ?? (_OC9L00216 = new OC9L00216Repository(this)); }
        }
        public ITenpoAreaRepository VisitorTable
        {
            get { return _VisitorTable ?? (_VisitorTable = new TenpoAreaRepository(this)); }
        }
        public IVisitorRepository VisitorRepository
        {
            get { return _VisitorRepository ?? (_VisitorRepository = new VisitorRepository(this)); }
        }
        public IVisitorChipRepository VisitorChipRepository
        {
            get { return _VisitorChipRepository ?? (_VisitorChipRepository = new VisitorChipRepository(this)); }
        }
        public ITeicyaRepository TeicyaRepository
        {
            get { return _TeicyaRepository ?? (_TeicyaRepository = new TeicyaRepository(this)); }
        }
        public IOmotenashiKokyakuRepository OmotenashiKokyaku
        {
            get { return _OmotenashiKokyakuRepository ?? (_OmotenashiKokyakuRepository = new OmotenashiKokyakuRepository(this)); }
        }
        public IOmotenashiSyaryoRepository OmotenashiSyaryo
        {
            get { return _OmotenashiSyaryoRepository ?? (_OmotenashiSyaryoRepository = new OmotenashiSyaryoRepository(this)); }
        }
        public INotifyVisitInfomationRepository NotifyVisitInfomation
        {
            get { return _NotifyVisitInfomationRepository ?? (_NotifyVisitInfomationRepository = new NotifyVisitInfomationRepository(this)); }
        }
        public ISC9L00402Repository SC9L00402
        {
            get { return _SC9L00402Repository ?? (_SC9L00402Repository = new SC9L00402Repository(this)); }
        }
        public ISC9L00242Repository SC9L00242
        {
            get { return _SC9L00242Repository ?? (_SC9L00242Repository = new SC9L00242Repository(this)); }
        }
        public ISC9L00225Repository SC9L00225
        {
            get { return _SC9L00225Repository ?? (_SC9L00225Repository = new SC9L00225Repository(this)); }
        }
        public INotifyVisitRepository NotifyVisitRepository
        {
            get { return _NotifyVisitRepository ?? (_NotifyVisitRepository = new NotifyVisitRepository(this)); }
        }
        public ISendNotifyUpdateCustomerInfoRepository SendNotifyUpdateCustomerInfoRepository
        {
            get { return _sendNotifyUpdateCustomerInfo ?? (_sendNotifyUpdateCustomerInfo = new SendNotifyUpdateCustomerInfoRepository(this)); }
        }
        public IIC9L00303Repository IC9L00303Repository
        {
            get { return _IC9L00303Repository ?? (_IC9L00303Repository = new IC9L00303Repository(this)); }
        }
        public IIC9L00304Repository IC9L00304Repository
        {
            get { return _IC9L00304Repository ?? (_IC9L00304Repository = new IC9L00304Repository(this)); }
        }
        public IVehicleWashReservationRepository VehicleWashReservationRepository
        {
            get { return _VehicleWashReservationRepository ?? (_VehicleWashReservationRepository = new VehicleWashReservationRepository(this)); }
        }
        public IVehicleWashRepository VehicleWash
        {
            get { return _VehicleWash ?? (_VehicleWash = new VehicleWashRepository(this)); }
        }
        public IReceptionRepository ReceptionRepository
        {
            get { return _ReceptionRepository ?? (_ReceptionRepository = new ReceptionRepository(this)); }
        }
        public ICreateReservationRepository CreateReservation
        {
            get { return _CreateReservation ?? (_CreateReservation = new CreateReservationRepository(this)); }
        }
        public INotificationHistoryRepository NotificationHistory
        {
            get { return _NotificationHistory ?? (_NotificationHistory = new NotificationHistoryRepository(this)); }
        }
        public IGetCustomerDisplayNameRepository GetCustomerDisplayName
        {
            get { return _GetCustomerDisplayName ?? (_GetCustomerDisplayName = new GetCustomerDisplayNameRepository(this)); }
        }
        public ITenpoFloorRepository TenpoFloorRepository
        {
            get { return _TenpoFloorRepository ?? (_TenpoFloorRepository = new TenpoFloorRepository(this)); }
        }        
        public IDetailCommonHeaderRepository DetailCommonHeader
        {
            get { return _DetailCommonHeader ?? (_DetailCommonHeader = new DetailCommonHeaderRepository(this)); }
        }
        public ISC9L00243Repository SC9L00243Repository
        {
            get { return _SC9L00243Repository ?? (_SC9L00243Repository = new SC9L00243Repository(this)); }
        }
        public IPurposeRepository PurposeRepository
        {
            get { return _PurposeRepository ?? (_PurposeRepository = new PurposeRepository(this)); }
        }
        public IGoyomeiRepository Goyomei
        {
            get { return _Goyomei ?? (_Goyomei = new GoyomeiRepository(this)); }
        }
        public ICautionRepository Caution
        {
            get { return _Caution ?? (_Caution = new CautionRepository(this)); }
        }
        public ITransferOfRepository TransferOf
        {
            get { return _TransferOf ?? (_TransferOf = new TransferOfRepository(this)); }
        }
        public ISyameiRepository Syamei
        {
            get { return _Syamei ?? (_Syamei = new SyameiRepository(this)); }
        }
        public ICautionMasterRepository CautionMaster
        {
            get { return _CautionMaster ?? (_CautionMaster = new CautionMasterRepository(this)); }
        }
        public IGoyomeiMasterRepository GoyomeiMaster
        {
            get { return _GoyomeiMaster ?? (_GoyomeiMaster = new GoyomeiMasterRepository(this)); }
        }
        public ITransferOfMasterRepository TransferOfMaster
        {
            get { return _TransferOfMaster ?? (_TransferOfMaster = new TransferOfMasterRepository(this)); }
        }
        public IVisitPurposeInfoRepository VisitPurposeInfo
        {
            get { return _VisitPurposeInfo ?? (_VisitPurposeInfo = new VisitPurposeInfoRepository(this)); }
        }
        public IMemoRepository MemoRepository
        {
            get { return _MemoRepository ?? (_MemoRepository = new MemoRepository(this)); }
        }
        public IFacilityReservationRepository FacilityReservation
        {
            get { return _FacilityReservation ?? (_FacilityReservation = new FacilityReservationRepository(this)); }
        }
        public IKeyTagLabelRepository KeyTagLabel
        {
            get { return _KeyTagLabel ?? (_KeyTagLabel = new KeyTagLabelRepository(this)); }
        }

        public IVehicleConditionRepository VehicleConditionRepository
        {
            get { return _VehicleCondition ?? (_VehicleCondition = new VehicleConditionRepository(this)); }
        }
        #endregion
    }
}
