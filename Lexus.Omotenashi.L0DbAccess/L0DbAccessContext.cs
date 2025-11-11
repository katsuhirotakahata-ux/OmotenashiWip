using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.Common.MVCUtil;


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

        private IGetSystemUrlMasterRepository _SystemUrlMaster;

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
        private ISC9L00254Repository _SC9L00254Repository;
        private ISC9L00225Repository _SC9L00225Repository;
        private INotifyVisitRepository _NotifyVisitRepository;
        private ISendNotifyUpdateCustomerInfoRepository _sendNotifyUpdateCustomerInfo;
        private IIC9L00303Repository _IC9L00303Repository;
        private IIC9L00304Repository _IC9L00304Repository;
        private IIC9L00305Repository _IC9L00305Repository;
        private IIC9L00306Repository _IC9L00306Repository;
        private IIC9L00307Repository _IC9L00307Repository;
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
        private IScStaffControlRepository _ScStaffControlRepository;
        private ISC9L09803Repository _SC9L09803Repository;
        private IGetBatchTargetTenpoRepository _GetBatchTargetTenpoRepository;
        //UT895_インフォメーションマーク表示判定 ADD ↓
        private IInformationMarkRepostory _InformationMarkRepository;
        //UT895_インフォメーションマーク表示判定 ADD ↑

        private IVehicleWashMasterRepository _VehicleWashMaster;

        private ISC9L09801Repository _ISC9L09801;
        private ISC9L09802Repository _ISC9L09802;
        private ISC9L09804Repository _ISC9L09804;
        private ISC9L09805Repository _ISC9L09805;
        private ISC9L09806Repository _ISC9L09806;
        private ISC9L09807Repository _ISC9L09807;
        private ISC9L09813Repository _ISC9L09813;
        private ISC9L09815Repository _ISC9L09815;
        private ISC9L09816Repository _ISC9L09816;
        private ISC9L09817Repository _ISC9L09817;
        private ISC9L09818Repository _ISC9L09818;
        private ISC9L09819Repository _ISC9L09819;
        private ISC9L09914Repository _ISC9L09914;
        private ISC9L09915Repository _ISC9L09915;

        private ISC9L00401Repository _ISC9L00401;

        private IIC9L09902Repository _IC9L09902;
        private IRFtagInfoRepository _RFtagInfo;

        private IBC9L09904Repository _BC9L09904Repository;
        private IBC9L09907Repository _BC9L09907Repository;
        private IBC9L09908Repository _BC9L09908Repository;
        private IBC9L09913Repository _BC9L09913Repository;

        private ISC9L09814Repository _ISC9L09814;

        private IOC9L09910Repository _IOC9L09910;

        private IGetCopyBatchTargetTenpoRepository _GetCopyBatchTargetTenpoRepository;
        private ICreateCopyReservationRepository _CreateCopyReservationRepository;
        private IZyuyoMemoRepository _ZyuyoMemoRepository;
        private IHanbaitenCheckerRepository _HanbaitenCheckerRepository;
        private IGetRiyouHanbaitenMasterRepository _GetRiyouHanbaitenMasterRepository;

        #region テーブル
        private ITVWL101TRepository _TVWL101T;
        private ITVWL301TRepository _TVWL301T;
        private ITVWL303TRepository _TVWL303T;
        private ITVWL306TRepository _TVWL306T;
        private ITVWL307TRepository _TVWL307T;
        private ITVWL310TRepository _TVWL310T;
        private ITVWL313TRepository _TVWL313T;
        private ITVWL315TRepository _TVWL315T;
        private ITVWL317TRepository _TVWL317T;
        private ITVWL318TRepository _TVWL318T;
        private ITVWL303MRepository _TVWL303M;
        private ITVWL314MRepository _TVWL314M;
        private ITVWL315MRepository _TVWL315M;
        private ITVWL320MRepository _TVWL320M;
        private ITVWL321MRepository _TVWL321M;
        #endregion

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
            get { return _AtscLogin ?? (_AtscLogin = DbProxy<IAtscLoginRepository>.Create(new AtscLoginRepository(this))); }
        }
        public IDummyLoginRepository DummyLogin
        {
            get { return _DummyLogin ?? (_DummyLogin = DbProxy<IDummyLoginRepository>.Create(new DummyLoginRepository(this))); }
        }
        public IGetMessageRepository GetMessage
        {
            get { return _GetMessage ?? (_GetMessage = DbProxy<IGetMessageRepository>.Create(new GetMessageRepository(this))); }
        }
        public IGeneralNotificationRepository GeneralPurposeNotification
        {
            get { return _GeneralPurposeNotification ?? (_GeneralPurposeNotification = DbProxy<IGeneralNotificationRepository>.Create(new GeneralNotificationRepository(this))); }
        }
        public IGetReservationListRepository GetReservationList
        {
            get { return _ReservationList ?? (_ReservationList = DbProxy<IGetReservationListRepository>.Create(new GetReservationListRepository(this))); }
        }
        public IGetSettingMasterRepository GetSettingMaster
        {
            get { return _SettingMaster ?? (_SettingMaster = DbProxy<IGetSettingMasterRepository>.Create(new GetSettingMasterRepository(this))); }
        }

        public IGetSystemUrlMasterRepository GetSystemUrlMaster
        {
            get { return _SystemUrlMaster ?? (_SystemUrlMaster = DbProxy<IGetSystemUrlMasterRepository>.Create(new GetSystemUrlMasterRepository(this))); }
        }

        public IChangeUtilityRepository ChangeUtility
        {
            get { return _ChangeUtility ?? (_ChangeUtility = DbProxy<IChangeUtilityRepository>.Create(new ChangeUtilityRepository(this))); }
        }
        public ICustomerDetailsRepository CustomerDetails
        {
            get { return _CustomerDetails ?? (_CustomerDetails = DbProxy<ICustomerDetailsRepository>.Create(new CustomerDetailsRepository(this))); }
        }
        public IOC9L00214Repository OC9L00214
        {
            get { return _OC9L00214 ?? (_OC9L00214 = DbProxy<IOC9L00214Repository>.Create(new OC9L00214Repository(this))); }
        }
        public IOC9L00215Repository OC9L00215
        {
            get { return _OC9L00215 ?? (_OC9L00215 = DbProxy<IOC9L00215Repository>.Create(new OC9L00215Repository(this))); }
        }
        public IOC9L00212Repository OC9L00212
        {
            get { return _OC9L00212 ?? (_OC9L00212 = DbProxy<IOC9L00212Repository>.Create(new OC9L00212Repository(this))); }
        }
        public IOC9L00213Repository OC9L00213
        {
            get { return _OC9L00213 ?? (_OC9L00213 = DbProxy<IOC9L00213Repository>.Create(new OC9L00213Repository(this))); }
        }
        public IFaceAuthenticationRepository FaceAuthenticationRepository
        {
            get { return _FaceAuthenticationRepository ?? (_FaceAuthenticationRepository = DbProxy<IFaceAuthenticationRepository>.Create(new FaceAuthenticationRepository(this))); }
        }
        public IReservationsCustomerRepository ReservationsCustomer
        {
            get { return _ReservationsCustomer ?? (_ReservationsCustomer = DbProxy<IReservationsCustomerRepository>.Create(new ReservationsCustomerRepository(this))); }
        }
        public IReservationRepository ReservationRepository
        {
            get { return _ReservationRepository ?? (_ReservationRepository = DbProxy<IReservationRepository>.Create(new ReservationRepository(this))); }
        }
        public IOC9L00216Repository OC9L00216
        {
            get { return _OC9L00216 ?? (_OC9L00216 = DbProxy<IOC9L00216Repository>.Create(new OC9L00216Repository(this))); }
        }
        public ITenpoAreaRepository VisitorTable
        {
            get { return _VisitorTable ?? (_VisitorTable = DbProxy<ITenpoAreaRepository>.Create(new TenpoAreaRepository(this))); }
        }
        public IVisitorRepository VisitorRepository
        {
            get { return _VisitorRepository ?? (_VisitorRepository = DbProxy<IVisitorRepository>.Create(new VisitorRepository(this))); }
        }
        public IVisitorChipRepository VisitorChipRepository
        {
            get { return _VisitorChipRepository ?? (_VisitorChipRepository = DbProxy<IVisitorChipRepository>.Create(new VisitorChipRepository(this))); }
        }
        public ITeicyaRepository TeicyaRepository
        {
            get { return _TeicyaRepository ?? (_TeicyaRepository = DbProxy<ITeicyaRepository>.Create(new TeicyaRepository(this))); }
        }
        public IOmotenashiKokyakuRepository OmotenashiKokyaku
        {
            get { return _OmotenashiKokyakuRepository ?? (_OmotenashiKokyakuRepository = DbProxy<IOmotenashiKokyakuRepository>.Create(new OmotenashiKokyakuRepository(this))); }
        }
        public IOmotenashiSyaryoRepository OmotenashiSyaryo
        {
            get { return _OmotenashiSyaryoRepository ?? (_OmotenashiSyaryoRepository = DbProxy<IOmotenashiSyaryoRepository>.Create(new OmotenashiSyaryoRepository(this))); }
        }
        public INotifyVisitInfomationRepository NotifyVisitInfomation
        {
            get { return _NotifyVisitInfomationRepository ?? (_NotifyVisitInfomationRepository = DbProxy<INotifyVisitInfomationRepository>.Create(new NotifyVisitInfomationRepository(this))); }
        }
        public ISC9L00402Repository SC9L00402
        {
            get { return _SC9L00402Repository ?? (_SC9L00402Repository = DbProxy<ISC9L00402Repository>.Create(new SC9L00402Repository(this))); }
        }
        public ISC9L00242Repository SC9L00242
        {
            get { return _SC9L00242Repository ?? (_SC9L00242Repository = DbProxy<ISC9L00242Repository>.Create(new SC9L00242Repository(this))); }
        }
        public ISC9L00254Repository SC9L00254
        {
            get { return _SC9L00254Repository ?? (_SC9L00254Repository = DbProxy<ISC9L00254Repository>.Create(new SC9L00254Repository(this))); }
        }
        public ISC9L00225Repository SC9L00225
        {
            get { return _SC9L00225Repository ?? (_SC9L00225Repository = DbProxy<ISC9L00225Repository>.Create(new SC9L00225Repository(this))); }
        }
        public INotifyVisitRepository NotifyVisitRepository
        {
            get { return _NotifyVisitRepository ?? (_NotifyVisitRepository = DbProxy<INotifyVisitRepository>.Create(new NotifyVisitRepository(this))); }
        }
        public ISendNotifyUpdateCustomerInfoRepository SendNotifyUpdateCustomerInfoRepository
        {
            get { return _sendNotifyUpdateCustomerInfo ?? (_sendNotifyUpdateCustomerInfo = DbProxy<ISendNotifyUpdateCustomerInfoRepository>.Create(new SendNotifyUpdateCustomerInfoRepository(this))); }
        }
        public IIC9L00303Repository IC9L00303Repository
        {
            get { return _IC9L00303Repository ?? (_IC9L00303Repository = DbProxy<IIC9L00303Repository>.Create(new IC9L00303Repository(this))); }
        }
        public IIC9L00304Repository IC9L00304Repository
        {
            get { return _IC9L00304Repository ?? (_IC9L00304Repository = DbProxy<IIC9L00304Repository>.Create(new IC9L00304Repository(this))); }
        }
        public IIC9L00305Repository IC9L00305Repository
        {
            get { return _IC9L00305Repository ?? (_IC9L00305Repository = DbProxy<IIC9L00305Repository>.Create(new IC9L00305Repository(this))); }
        }
        public IIC9L00306Repository IC9L00306Repository
        {
            get { return _IC9L00306Repository ?? (_IC9L00306Repository = DbProxy<IIC9L00306Repository>.Create(new IC9L00306Repository(this))); }
        }
        public IIC9L00307Repository IC9L00307Repository
        {
            get { return _IC9L00307Repository ?? (_IC9L00307Repository = DbProxy<IIC9L00307Repository>.Create(new IC9L00307Repository(this))); }
        }
        public IVehicleWashRepository VehicleWash
        {
            get { return _VehicleWash ?? (_VehicleWash = DbProxy<IVehicleWashRepository>.Create(new VehicleWashRepository(this))); }
        }
        public IReceptionRepository ReceptionRepository
        {
            get { return _ReceptionRepository ?? (_ReceptionRepository = DbProxy<IReceptionRepository>.Create(new ReceptionRepository(this))); }
        }
        public ICreateReservationRepository CreateReservation
        {
            get { return _CreateReservation ?? (_CreateReservation = DbProxy<ICreateReservationRepository>.Create(new CreateReservationRepository(this))); }
        }
        public INotificationHistoryRepository NotificationHistory
        {
            get { return _NotificationHistory ?? (_NotificationHistory = DbProxy<INotificationHistoryRepository>.Create(new NotificationHistoryRepository(this))); }
        }
        public IGetCustomerDisplayNameRepository GetCustomerDisplayName
        {
            get { return _GetCustomerDisplayName ?? (_GetCustomerDisplayName = DbProxy<IGetCustomerDisplayNameRepository>.Create(new GetCustomerDisplayNameRepository(this))); }
        }
        public ITenpoFloorRepository TenpoFloorRepository
        {
            get { return _TenpoFloorRepository ?? (_TenpoFloorRepository = DbProxy<ITenpoFloorRepository>.Create(new TenpoFloorRepository(this))); }
        }
        public IDetailCommonHeaderRepository DetailCommonHeader
        {
            get { return _DetailCommonHeader ?? (_DetailCommonHeader = DbProxy<IDetailCommonHeaderRepository>.Create(new DetailCommonHeaderRepository(this))); }
        }
        public ISC9L00243Repository SC9L00243Repository
        {
            get { return _SC9L00243Repository ?? (_SC9L00243Repository = DbProxy<ISC9L00243Repository>.Create(new SC9L00243Repository(this))); }
        }
        public IPurposeRepository PurposeRepository
        {
            get { return _PurposeRepository ?? (_PurposeRepository = DbProxy<IPurposeRepository>.Create(new PurposeRepository(this))); }
        }
        public IGoyomeiRepository Goyomei
        {
            get { return _Goyomei ?? (_Goyomei = DbProxy<IGoyomeiRepository>.Create(new GoyomeiRepository(this))); }
        }
        public ICautionRepository Caution
        {
            get { return _Caution ?? (_Caution = DbProxy<ICautionRepository>.Create(new CautionRepository(this))); }
        }
        public ITransferOfRepository TransferOf
        {
            get { return _TransferOf ?? (_TransferOf = DbProxy<ITransferOfRepository>.Create(new TransferOfRepository(this))); }
        }
        public ISyameiRepository Syamei
        {
            get { return _Syamei ?? (_Syamei = DbProxy<ISyameiRepository>.Create(new SyameiRepository(this))); }
        }
        public ICautionMasterRepository CautionMaster
        {
            get { return _CautionMaster ?? (_CautionMaster = DbProxy<ICautionMasterRepository>.Create(new CautionMasterRepository(this))); }
        }
        public IGoyomeiMasterRepository GoyomeiMaster
        {
            get { return _GoyomeiMaster ?? (_GoyomeiMaster = DbProxy<IGoyomeiMasterRepository>.Create(new GoyomeiMasterRepository(this))); }
        }
        public ITransferOfMasterRepository TransferOfMaster
        {
            get { return _TransferOfMaster ?? (_TransferOfMaster = DbProxy<ITransferOfMasterRepository>.Create(new TransferOfMasterRepository(this))); }
        }
        public IVisitPurposeInfoRepository VisitPurposeInfo
        {
            get { return _VisitPurposeInfo ?? (_VisitPurposeInfo = DbProxy<IVisitPurposeInfoRepository>.Create(new VisitPurposeInfoRepository(this))); }
        }
        public IMemoRepository MemoRepository
        {
            get { return _MemoRepository ?? (_MemoRepository = DbProxy<IMemoRepository>.Create(new MemoRepository(this))); }
        }
        public IFacilityReservationRepository FacilityReservation
        {
            get { return _FacilityReservation ?? (_FacilityReservation = DbProxy<IFacilityReservationRepository>.Create(new FacilityReservationRepository(this))); }
        }
        /* UT895_インフォメーションマーク表示判定 */
        public IInformationMarkRepostory GetInformationMarkRepository
        {
            get { return _InformationMarkRepository ?? (_InformationMarkRepository = DbProxy<IInformationMarkRepostory>.Create(new InformationMarkRepository(this))); }
        }
        public IKeyTagLabelRepository KeyTagLabel
        {
            get { return _KeyTagLabel ?? (_KeyTagLabel = DbProxy<IKeyTagLabelRepository>.Create(new KeyTagLabelRepository(this))); }
        }

        public IVehicleConditionRepository VehicleConditionRepository
        {
            get { return _VehicleCondition ?? (_VehicleCondition = DbProxy<IVehicleConditionRepository>.Create(new VehicleConditionRepository(this))); }
        }
        public IScStaffControlRepository ScStaffControlRepository
        {
            get { return _ScStaffControlRepository ?? (_ScStaffControlRepository = DbProxy<IScStaffControlRepository>.Create(new ScStaffControlRepository(this))); }
        }
        public ISC9L09803Repository SC9L09803Repository
        {
            get { return _SC9L09803Repository ?? (_SC9L09803Repository = DbProxy<ISC9L09803Repository>.Create(new SC9L09803Repository(this))); }
        }
        public IGetBatchTargetTenpoRepository GetBatchTargetTenpoRepository
        {
            get { return _GetBatchTargetTenpoRepository ?? (_GetBatchTargetTenpoRepository = DbProxy<IGetBatchTargetTenpoRepository>.Create(new GetBatchTargetTenpoRepository(this))); }
        }

        /* 来店者/同伴者ステータス  */
        public IVehicleWashMasterRepository VehicleWashMaster
        {
            get { return _VehicleWashMaster ?? (_VehicleWashMaster = DbProxy<IVehicleWashMasterRepository>.Create(new VehicleWashMasterRepository(this))); }
        }

        public ISC9L09801Repository SC9L09801
        {
            get { return _ISC9L09801 ?? (_ISC9L09801 = DbProxy<ISC9L09801Repository>.Create(new SC9L09801Repository(this))); }
        }
        public ISC9L09802Repository SC9L09802
        {
            get { return _ISC9L09802 ?? (_ISC9L09802 = DbProxy<ISC9L09802Repository>.Create(new SC9L09802Repository(this))); }
        }
        public ISC9L09804Repository SC9L09804
        {
            get { return _ISC9L09804 ?? (_ISC9L09804 = DbProxy<ISC9L09804Repository>.Create(new SC9L09804Repository(this))); }
        }
        public ISC9L09805Repository SC9L09805
        {
            get { return _ISC9L09805 ?? (_ISC9L09805 = DbProxy<ISC9L09805Repository>.Create(new SC9L09805Repository(this))); }
        }
        public ISC9L09806Repository SC9L09806
        {
            get { return _ISC9L09806 ?? (_ISC9L09806 = DbProxy<ISC9L09806Repository>.Create(new SC9L09806Repository(this))); }
        }
        public ISC9L09807Repository SC9L09807
        {
            get { return _ISC9L09807 ?? (_ISC9L09807 = DbProxy<ISC9L09807Repository>.Create(new SC9L09807Repository(this))); }
        }
        public ISC9L09813Repository SC9L09813
        {
            get { return _ISC9L09813 ?? (_ISC9L09813 = DbProxy<ISC9L09813Repository>.Create(new SC9L09813Repository(this))); }
        }

        public ISC9L09815Repository SC9L09815
        {
            get { return _ISC9L09815 ?? (_ISC9L09815 = DbProxy<ISC9L09815Repository>.Create(new SC9L09815Repository(this))); }
        }

        public ISC9L09816Repository SC9L09816
        {
            get { return _ISC9L09816 ?? (_ISC9L09816 = DbProxy<ISC9L09816Repository>.Create(new SC9L09816Repository(this))); }
        }

        public ISC9L09817Repository SC9L09817
        {
            get { return _ISC9L09817 ?? (_ISC9L09817 = DbProxy<ISC9L09817Repository>.Create(new SC9L09817Repository(this))); }
        }
        public ISC9L09818Repository SC9L09818
        {
            get { return _ISC9L09818 ?? (_ISC9L09818 = DbProxy<ISC9L09818Repository>.Create(new SC9L09818Repository(this))); }
        }
        public ISC9L09819Repository SC9L09819
        {
            get { return _ISC9L09819 ?? (_ISC9L09819 = DbProxy<ISC9L09819Repository>.Create(new SC9L09819Repository(this))); }
        }
        public ISC9L09915Repository SC9L09915
        {
            get { return _ISC9L09915 ?? (_ISC9L09915 = DbProxy<ISC9L09915Repository>.Create(new SC9L09915Repository(this))); }
        }

        public ISC9L09914Repository SC9L09914
        {
            get { return _ISC9L09914 ?? (_ISC9L09914 = DbProxy<ISC9L09914Repository>.Create(new SC9L09914Repository(this))); }
        }

        public ISC9L00401Repository SC9L00401
        {
            get { return _ISC9L00401 ?? (_ISC9L00401 = DbProxy<ISC9L00401Repository>.Create(new SC9L00401Repository(this))); }
        }

        public IIC9L09902Repository IC9L09902
        {
            get { return _IC9L09902 ?? (_IC9L09902 = DbProxy<IIC9L09902Repository>.Create(new IC9L09902Repository(this))); }
        }

        public IRFtagInfoRepository RFtagInfo
        {
            get { return _RFtagInfo ?? (_RFtagInfo = DbProxy<IRFtagInfoRepository>.Create(new RFtagInfoRepository(this))); }
        }

        public IBC9L09904Repository BC9L09904
        {
            get { return _BC9L09904Repository ?? (_BC9L09904Repository = new BC9L09904Repository(this)); }
        }

        public ISC9L09814Repository SC9L09814
        {
            get { return _ISC9L09814 ?? (_ISC9L09814 = DbProxy<ISC9L09814Repository>.Create(new SC9L09814Repository(this))); }
        }

        public IBC9L09907Repository BC9L09907
        {
            get { return _BC9L09907Repository ?? (_BC9L09907Repository = new BC9L09907Repository(this)); }
        }

        public IBC9L09908Repository BC9L09908
        {
            get { return _BC9L09908Repository ?? (_BC9L09908Repository = new BC9L09908Repository(this)); }
        }

        public IBC9L09913Repository BC9L09913
        {
            get { return _BC9L09913Repository ?? (_BC9L09913Repository = new BC9L09913Repository(this)); }
        }

        public IOC9L09910Repository OC9L09910
        {
            get { return _IOC9L09910 ?? (_IOC9L09910 = DbProxy<IOC9L09910Repository>.Create(new OC9L09910Repository(this))); }
        }

        public IGetCopyBatchTargetTenpoRepository GetCopyBatchTargetTenpoRepository
        {
            get { return _GetCopyBatchTargetTenpoRepository ?? (_GetCopyBatchTargetTenpoRepository = DbProxy<IGetCopyBatchTargetTenpoRepository>.Create(new GetCopyBatchTargetTenpoRepository(this))); }
        }

        public ICreateCopyReservationRepository CreateCopyReservationRepository
        {
            get { return _CreateCopyReservationRepository ?? (_CreateCopyReservationRepository = DbProxy<ICreateCopyReservationRepository>.Create(new CreateCopyReservationRepository(this))); }
        }

        public IZyuyoMemoRepository ZyuyoMemoRepository
        {
            get { return _ZyuyoMemoRepository ?? (_ZyuyoMemoRepository = DbProxy<IZyuyoMemoRepository>.Create(new ZyuyoMemoRepository(this))); }
        }

        public IHanbaitenCheckerRepository HanbaitenCheckerRepository
        {
            get { return _HanbaitenCheckerRepository ?? (_HanbaitenCheckerRepository = DbProxy<IHanbaitenCheckerRepository>.Create(new HanbaitenCheckerRepository(this))); }
        }

        public IGetRiyouHanbaitenMasterRepository GetRiyouHanbaitenMasterRepository
        {
            get { return _GetRiyouHanbaitenMasterRepository ?? (_GetRiyouHanbaitenMasterRepository = DbProxy<IGetRiyouHanbaitenMasterRepository>.Create(new GetRiyouHanbaitenMasterRepository(this))); }
        }

        #region テーブルアクセス
        /* 来店予定リストDB */
        public ITVWL101TRepository TVWL101T
        {
            get { return _TVWL101T ?? (_TVWL101T = DbProxy<ITVWL101TRepository>.Create(new TVWL101TRepository(this))); }
        }

        /* 来店者/同伴者ステータス  */
        public ITVWL301TRepository TVWL301T
        {
            get { return _TVWL301T ?? (_TVWL301T = DbProxy<ITVWL301TRepository>.Create(new TVWL301TRepository(this))); }
        }

        /* 呈茶実績履歴  */
        public ITVWL303TRepository TVWL303T
        {
            get { return _TVWL303T ?? (_TVWL303T = DbProxy<ITVWL303TRepository>.Create(new TVWL303TRepository(this))); }
        }

        /* 車両ステータス     */
        public ITVWL306TRepository TVWL306T
        {
            get { return _TVWL306T ?? (_TVWL306T = DbProxy<ITVWL306TRepository>.Create(new TVWL306TRepository(this))); }
        }

        /* 作業報告実績  */
        public ITVWL307TRepository TVWL307T
        {
            get { return _TVWL307T ?? (_TVWL307T = DbProxy<ITVWL307TRepository>.Create(new TVWL307TRepository(this))); }
        }

        /* 店内情報  */
        public ITVWL310TRepository TVWL310T
        {
            get { return _TVWL310T ?? (_TVWL310T = DbProxy<ITVWL310TRepository>.Create(new TVWL310TRepository(this))); }
        }

        /* 作業実績           */
        public ITVWL313TRepository TVWL313T
        {
            get { return _TVWL313T ?? (_TVWL313T = DbProxy<ITVWL313TRepository>.Create(new TVWL313TRepository(this))); }
        }

        /* 洗車リスト         */
        public ITVWL315TRepository TVWL315T
        {
            get { return _TVWL315T ?? (_TVWL315T = DbProxy<ITVWL315TRepository>.Create(new TVWL315TRepository(this))); }
        }

        /* スタッフスケジュール  */
        public ITVWL317TRepository TVWL317T
        {
            get { return _TVWL317T ?? (_TVWL317T = DbProxy<ITVWL317TRepository>.Create(new TVWL317TRepository(this))); }
        }

        /* SC応対リスト  */
        public ITVWL318TRepository TVWL318T
        {
            get { return _TVWL318T ?? (_TVWL318T = DbProxy<ITVWL318TRepository>.Create(new TVWL318TRepository(this))); }
        }

        #region マスタ
        /* ドリンクマスタ(TVWL303M)  */
        public ITVWL303MRepository TVWL303M
        {
            get { return _TVWL303M ?? (_TVWL303M = DbProxy<ITVWL303MRepository>.Create(new TVWL303MRepository(this))); }
        }

        /* 洗車時間枠マスタ(TVWL314M)  */
        public ITVWL314MRepository TVWL314M
        {
            get { return _TVWL314M ?? (_TVWL314M = DbProxy<ITVWL314MRepository>.Create(new TVWL314MRepository(this))); }
        }

        public ITVWL315MRepository TVWL315M
        {
            get { return _TVWL315M ?? (_TVWL315M = DbProxy<ITVWL315MRepository>.Create(new TVWL315MRepository(this))); }
        }

        /* 洗車作業人数マスタ(TVWL320M)  */
        public ITVWL320MRepository TVWL320M
        {
            get { return _TVWL320M ?? (_TVWL320M = DbProxy<ITVWL320MRepository>.Create(new TVWL320MRepository(this))); }
        }

        /* 洗車作業時間マスタ(TVWL321M)  */
        public ITVWL321MRepository TVWL321M
        {
            get { return _TVWL321M ?? (_TVWL321M = DbProxy<ITVWL321MRepository>.Create(new TVWL321MRepository(this))); }
        }
        #endregion

        #endregion

        #endregion

        #region 共通処理

        /// <summary>
        /// 件数取得
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dto"></param>
        /// <param name="isNeedOpen"></param>
        /// <param name="txn"></param>
        /// <returns></returns>
        public int CountRow<T>(T dto, bool isNeedOpen = false, DbTransaction txn = null) where T : CommonDTO
        {
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dto.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null &&
                            p.GetValue(dto) != null);

            // プロパティからカラム名と値を取得する共通処理
            var selector = new Func<PropertyInfo, dynamic>(p =>
            {
                var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                return new { Name = attr.ColumnName, Value = p.GetValue(dto) };
            });

            var columns = props.Select(selector);

            // 主キーカラムを取得
            var primaryKeys = props
                .Where(p => p.IsPrimaryKey())
                .Select(selector);

            var sb = new StringBuilder();
            sb.AppendFormat("SELECT COUNT(*)");
            sb.AppendFormat(" FROM {0}", dto.TableName);
            sb.AppendFormat(" WHERE {0}",
                String.Join(" AND ",
                    primaryKeys.Select(c => c.Name + " = :" + c.Name)));

            var cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            if (txn != null)
                cmd.Transaction = txn;

            foreach (var c in primaryKeys)
            {
                var param = cmd.CreateParameter();
                param.ParameterName = ":" + c.Name;
                param.SourceColumn = c.Name;
                param.SourceVersion = DataRowVersion.Current;
                param.Direction = ParameterDirection.Input;
                param.Value = c.Value;
                cmd.Parameters.Add(param);
            }

            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            var count = Decimal.ToInt32((decimal)cmd.ExecuteScalar());

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }

        /// <summary>
        /// DTOからカラム名を抽出
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private IEnumerable<string> GetColumnNames<T>() where T : CommonDTO
        {
            var dtoType = typeof(T);
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dtoType.GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null);
            // プロパティの対応カラム名を取得
            var insColumns = props
                .Where(p => p.GetCustomAttribute(typeof(CommonSequenceAttribute), true) == null)
                .Select(p =>
                {
                    var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                    return attr.ColumnName;
                });
            return insColumns;
        }

        /// <summary>
        /// DTOからカラム名と値を抽出
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dto"></param>
        /// <returns></returns>
        private IEnumerable<dynamic> GetColumnValues<T>(T dto) where T : CommonDTO
        {
            var dtoType = dto.GetType();

            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dtoType.GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null);
            // プロパティの対応カラム名を取得
            var insColumns = props
            .Where(p => p.GetCustomAttribute(typeof(CommonSequenceAttribute), true) == null)
            .Select(p =>
            {
                var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                return new { Name = attr.ColumnName, Value = p.GetValue(dto) };
            });
            return insColumns;
        }

        /// <summary>
        /// DTOからSEQUENCE対象カラムを抽出
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private IEnumerable<dynamic> GetSequences<T>() where T : CommonDTO
        {
            var dtoType = typeof(T);
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dtoType.GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null);
            // SEQUENCEカラムを取得
            var seqColumns = props
            .Where(p => p.GetCustomAttribute(typeof(CommonSequenceAttribute), true) != null)
            .Select(p =>
            {
                var col = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                var seq = p.GetCustomAttribute(typeof(CommonSequenceAttribute), true) as CommonSequenceAttribute;
                return new { Name = col.ColumnName, Value = seq.SequenceName };
            });
            return seqColumns;
        }

        /// <summary>
        /// インサート処理(複数件)
        /// </summary>
        /// <typeparam name="T">DTOクラス</typeparam>
        /// <param name="dtoList">インサートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        public int Insert<T>(IEnumerable<T> dtoList, bool isNeedOpen = false, DbTransaction txn = null) where T : CommonDTO
        {
            if (dtoList.Count() <= 0)
                return -1;

            var columnNames = GetColumnNames<T>();
            var seqColumns = GetSequences<T>();

            var sb = new StringBuilder();
            sb.Append("INSERT INTO ");
            sb.Append(dtoList.First().TableName);
            sb.AppendFormat(" ({0}) ",
                String.Join(", ",
                    columnNames.Select(c => c).Concat(seqColumns.Select(c => c.Name))));
            sb.Append(" VALUES ");

            sb.Append(string.Join(",",
                dtoList
                .Select((d, i) => new { DTO = d, Index = i })
                .Select(set => sb.AppendFormat("({0})",
                        columnNames
                        .Select(c => ":" + c + set.Index)
                        .Concat(seqColumns.Select(s => s.Value + ".NEXTVAL"))))));

            var cmd = this.Connection.CreateCommand();

            cmd.CommandText = sb.ToString();
            if (txn != null)
                cmd.Transaction = txn;

            foreach (var dto in dtoList.Select((d, i) => new { DTO = d, Index = i }))
            {
                var values = GetColumnValues<T>(dto.DTO);
                foreach (var c in values.Select((v, i) => new { Name = v.Name, Value = v.Value, Index = i }))
                {
                    var param = cmd.CreateParameter();
                    param.ParameterName = ":" + c.Name + c.Index;
                    param.SourceColumn = c.Name;
                    param.SourceVersion = DataRowVersion.Current;
                    param.Direction = ParameterDirection.Input;
                    param.Value = c.Value;
                    cmd.Parameters.Add(param);
                }
            }

            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            var count = cmd.ExecuteNonQuery();

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }

        /// <summary>
        /// インサート処理
        /// </summary>
        /// <typeparam name="T">DTOクラス</typeparam>
        /// <param name="dto">インサートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        public int Insert<T>(T dto, bool isNeedOpen = false, DbTransaction txn = null) where T : CommonDTO
        {
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dto.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null);
            // プロパティの対応カラム名を取得
            var insColumns = props
            .Where(p => p.GetCustomAttribute(typeof(CommonSequenceAttribute), true) == null)
            .Select(p =>
            {
                var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                return new { Name = attr.ColumnName, Value = p.GetValue(dto) };
            });
            // SEQUENCEカラムを取得
            var seqColumns = GetSequences<T>();

            var sb = new StringBuilder();
            sb.Append("INSERT INTO ");
            sb.Append(dto.TableName);
            sb.AppendFormat(" ({0}) ",
                String.Join(", ",
                    insColumns.Select(c => c.Name).Concat(seqColumns.Select(c => c.Name))));
            sb.Append(" VALUES ");
            sb.AppendFormat("({0})",
                String.Join(", ",
                    insColumns.Select(c => ":" + c.Name).Concat(seqColumns.Select(s => s.Value + ".NEXTVAL"))));

            var cmd = this.Connection.CreateCommand();

            cmd.CommandText = sb.ToString();
            if (txn != null)
                cmd.Transaction = txn;

            foreach (var c in insColumns)
            {
                var param = cmd.CreateParameter();
                param.ParameterName = ":" + c.Name;
                param.SourceColumn = c.Name;
                param.SourceVersion = DataRowVersion.Current;
                param.Direction = ParameterDirection.Input;
                param.Value = c.Value == null ? DBNull.Value : c.Value;
                cmd.Parameters.Add(param);
            }

            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            var count = cmd.ExecuteNonQuery();

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }

        /// <summary>
        /// アップデート処理
        /// </summary>
        /// <typeparam name="T">DTOクラス</typeparam>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        public int Update<T>(T dto, bool isNeedOpen = false, DbTransaction txn = null) where T : CommonDTO
        {
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dto.GetType()
                .GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy)
                .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null &&
                            p.GetValue(dto) != null);

            // プロパティからカラム名と値を取得する共通処理
            var selector = new Func<PropertyInfo, dynamic>(p =>
            {
                var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                return new { Name = attr.ColumnName, Value = p.GetValue(dto) };
            });

            // 更新対象カラム名を取得
            var updateColumns = props
                .Where(p => !p.IsPrimaryKey())
                .Select(selector)
                .Where(d => d.Name != CommonDTO.CD_SKSIKINO &&
                            d.Name != CommonDTO.CD_SKSISYA &&
                            d.Name != CommonDTO.DT_SAKUSEI); // 作成者・作成機能・作成日時は更新しない
            // 主キーカラムを取得
            var primaryKeys = props
                .Where(p => p.IsPrimaryKey())
                .Select(selector);

            // UPDATE文を生成
            var sb = new StringBuilder();
            sb.AppendFormat("UPDATE {0} SET", dto.TableName);
            sb.AppendFormat(" {0} ",
                String.Join(", ",
                    updateColumns.Select(c => string.Format("{0} = :{0}", c.Name))));
            sb.AppendFormat("WHERE {0}",
                String.Join(" AND ",
                    primaryKeys.Select(k => string.Format("{0} = :{0}", k.Name))));

            var cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            if (txn != null)
                cmd.Transaction = txn;

            // パラメータ情報を生成
            var parameters = updateColumns.Concat(primaryKeys);
            foreach (var t in parameters)
            {
                var param = cmd.CreateParameter();
                param.ParameterName = string.Format(":{0}", t.Name);
                param.SourceColumn = t.Name;
                param.SourceVersion = DataRowVersion.Current;
                param.Direction = ParameterDirection.Input;
                param.Value = t.Value;
                cmd.Parameters.Add(param);
            }

            // コマンド実行
            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            int count = cmd.ExecuteNonQuery();

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }
        #endregion
    }
}
