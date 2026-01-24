using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class L0ServiceContext : BaseServiceContext
    {
        #region 変数定義
        private ILoginService _loginService;
        private IGetMessageService _getMessageService;
        private IGeneralNotificationService _generalPurposeNotificationService;
        private IGetReservationListService _getReservationListService;
        private IGetSettingMasterService _getSettingMasterService;

        private IGetSystemUrlMasterService _getSystemUrlMasterService;

        private ICustomerDetailsService _customerDetailsService;
        private IOC9L00212Service _OC9L00212Service;
        private IOC9L00213Service _OC9L00213Service;
        private IOC9L00214Service _OC9L00214Service;
        private IOC9L00215Service _OC9L00215Service;
        private IOC9L00216Service _OC9L00216Service;
        private ITeicyaService _teicyaSijiService;
        private ITenpoAreaService _tenpoAreaService;
        private IReservationsCustomerService _ReservationsCustomerService;
        private IReservationService _ReservationService;
        private IVisitorService _visitorService;
        private IVisitorChipService _visitorChipService;
        private IFaceAuthenticationService _FaceAuthenticationService;
        private IOmotenashiKokyakuService _OmotenashiKokyakuService;
        private IOmotenashiSyaryoService _OmotenashiSyaryoService;
        private INotifyVisitInfomationService _NotifyVisitInfomationService;
        private ISC9L00242Service _SC9L00242Service;
        private ISC9L00402Service _SC9L00402Service;
        private ISC9L00225Service _SC9L00225Service;
        private INotifyVisitService _NotifyVisitService;
        private ISendNotifyUpdateCustomerInfoService _sendNotifyUpdateCustomerInfo;
        private IECareService _ECareService;
        private IIC9L00303Service _IC9L00303Service;
        private IIC9L00304Service _IC9L00304Service;
        private IIC9L00305Service _IC9L00305Service;
        private IIC9L00306Service _IC9L00306Service;
        private IIC9L00307Service _IC9L00307Service;
        private IIC9L09901Service _IC9L09901Service;
        private IVehicleWashService _VehicleWash = null;
        private IReceptionService _ReceptionService;
        private ICreateReservationService _CreateReservationService;
        private INotificationHistoryService _NotificationHistoryService;
        private IGetCustomerDisplayNameService _GetCustomerDisplayNameService;
        private ITenpoFloorService _TenpoFloorService;
        private IDetailCommonHeaderService _DetailCommonHeaderService;
        private IPurposeService _PurposeService;
        private ISC9L00243Service _SC9L00243Service;
        private IGoyomeiService _GoyomeiService;
        private ICautionService _CautionService;
        private ITransferOfService _TransferOfService;
        private ISyameiService _SyameiService;
        private IVisitPurposeInfoService _VisitPurposeInfo;
        private IMemoService _MemoService;
        private IFacilityReservationService _FacilityReservationService;
        private IKeyTagLabelService _KeyTagLabelService;
        private IVehicleConditionService _VehicleConditionService;
        private IVehicleWashMasterService _VehicleWashMaster;
        private ISendNotifyUpdateReservationInfoService _SendNotifyUpdateReservationInfo;
        private ISC9L00252Service _SC9L00252Service = null;
        private ISC9L00254Service _SC9L00254Service;
        private IScStaffControlService _ScStaffControlService;
        private ISC9L09803Service _SC9L09803Service;
        private IGetBatchTargetTenpoService _GetBatchTargetTenpoService;
        private IRFtagInfoService _RFtagInfoService;

        private ISC9L09801Service _SC9L09801;
        private ISC9L09802Service _SC9L09802;
        private ISC9L09804Service _SC9L09804;
        private ISC9L09805Service _SC9L09805;
        private ISC9L09806Service _SC9L09806;
        private ISC9L09807Service _SC9L09807;
        private ISC9L09813Service _SC9L09813;
        private ISC9L09815Service _SC9L09815;
        private ISC9L09816Service _SC9L09816;
        private ISC9L09817Service _SC9L09817;
        private ISC9L09818Service _SC9L09818;
        private ISC9L09819Service _SC9L09819;
        private ISC9L09914Service _SC9L09914;
        private ISC9L09915Service _SC9L09915;

        private ISC9L00401Service _SC9L00401;

        private IIC9L09902Service _IC9L09902;

        private IBC9L09904Service _BC9L09904Service;
        private IBC9L09907Service _BC9L09907Service;

        private IBC9L09908Service _BC9L09908Service;

        private IBC9L09913Service _BC9L09913Service;

        private IInformationMarkService _InformationMarkService;

        // おもてなし-1004 y.abe 2019/06/04 START
        private IStoreTypeService _StoreTypeService;
        // おもてなし-1004 y.abe 2019/06/04 END

        private ISC9L09814Service _SC9L09814;

        private IIC9L09911Service _IC9L09911Service;

        private IGetCopyBatchTargetTenpoService _GetCopyBatchTargetTenpoService;
        private ICreateCopyReservationService _CreateCopyReservationService;
        private IZyuyoMemoService _ZyuyoMemoService;
        private IHanbaitenCheckerService _HanbaitenCheckerService;
        private IGetRiyouHanbaitenMasterService _GetRiyouHanbaitenMasterService;
        private ITokenService _TokenService;
        private IStartupService _StartupService;
        private IIphoneCookiesService _IphoneCookiesService;

        #region テーブル
        private ITVWL310TService _TVWL310TService = null;
        private ITVWL303MService _TVWL303MService = null;
        #endregion


        #endregion

        public L0ServiceContext(string programId)
            : base(programId, new L0DbAccessContext(programId))
        {
        }

        public L0ServiceContext(string programId, string hanbaitenCd)
            : base(programId, new L0DbAccessContext(programId))
        {
            this.SetCdHanbaitenFunc(() => hanbaitenCd);
        }

        public L0ServiceContext(string programId, BaseServiceContext serviceContext)
            : base(programId, new L0DbAccessContext(programId, serviceContext.DbContext.Connection,
                serviceContext.DbContext.TransactionHolder))
        {
            this.SetUserIdFunc(serviceContext.UserIdFunc);
            this.SetCdHanbaitenFunc(serviceContext.CdHanbaitenFunc);
        }

        #region サービスコンテキスト取得

        /// <summary>
        /// ログインサービスを取得する
        /// </summary>
        public ILoginService Login
        {
            get { return _loginService ?? (_loginService = BizProxy<ILoginService>.Create(new LoginService((L0ServiceContext)this))); }
        }

        public IGetMessageService GetMessage
        {
            get { return _getMessageService ?? (_getMessageService = BizProxy<IGetMessageService>.Create(new GetMessageService((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 汎用通知サービスを取得する
        /// </summary>
        public IGeneralNotificationService GeneralPurposeNotification
        {
            get { return _generalPurposeNotificationService ?? (_generalPurposeNotificationService = BizProxy<IGeneralNotificationService>.Create(new GeneralNotificationService(this))); }
        }

        /// <summary>
        /// 来店予定リストサービスを取得する
        /// </summary>
        public IGetReservationListService Reservation
        {
            get { return _getReservationListService ?? (_getReservationListService = BizProxy<IGetReservationListService>.Create(new GetReservationListService(this))); }
        }
        /// <summary>
        /// 設定値マスタサービスを取得する
        /// </summary>
        public IGetSettingMasterService SettingMaster
        {
            get { return _getSettingMasterService ?? (_getSettingMasterService = BizProxy<IGetSettingMasterService>.Create(new GetSettingMasterService(this))); }
        }

        /// <summary>
        /// システムURLマスタを取得
        /// </summary>
        public IGetSystemUrlMasterService SystemUrlMaster
        {
            get { return _getSystemUrlMasterService ?? (_getSystemUrlMasterService = BizProxy<IGetSystemUrlMasterService>.Create(new GetSystemUrlMasterService(this))); }
        }

        /// <summary>
        /// 顧客詳細情報サービスを取得する
        /// </summary>
        public ICustomerDetailsService CustomerDetailsService
        {
            get { return _customerDetailsService ?? (_customerDetailsService = BizProxy<ICustomerDetailsService>.Create(new CustomerDetailsService(this))); }
        }
        /// <summary>
        /// 受付情報サービスを取得する
        /// </summary>
        public IOC9L00212Service OC9L00212
        {
            get { return _OC9L00212Service ?? (_OC9L00212Service = BizProxy<IOC9L00212Service>.Create(new OC9L00212Service(this))); }
        }

        /// <summary>
        /// 来店者情報サービスを取得する
        /// </summary>
        public IOC9L00213Service OC9L00213
        {
            get { return _OC9L00213Service ?? (_OC9L00213Service = BizProxy<IOC9L00213Service>.Create(new OC9L00213Service(this))); }
        }
        public IReservationsCustomerService ReservationsCustomer
        {
            get { return _ReservationsCustomerService ?? (_ReservationsCustomerService = BizProxy<IReservationsCustomerService>.Create(new ReservationsCustomerService(this))); }
        }

        public IReservationService ReservationService
        {
            get { return _ReservationService ?? (_ReservationService = BizProxy<IReservationService>.Create(new ReservationService(this))); }
        }

        /// <summary>
        /// 来店者サービスを取得する
        /// </summary>
        public IVisitorService VisitorService
        {
            get { return _visitorService ?? (_visitorService = BizProxy<IVisitorService>.Create(new VisitorService(this))); }
        }

        public IOC9L00216Service OC9L00216
        {
            get { return _OC9L00216Service ?? (_OC9L00216Service = BizProxy<IOC9L00216Service>.Create(new OC9L00216Service(this))); }
        }

        /// <summary>
        /// 来店者チップサービスを取得する
        /// </summary>
        public IVisitorChipService VisitorChipService
        {
            get { return _visitorChipService ?? (_visitorChipService = BizProxy<IVisitorChipService>.Create(new VisitorChipService(this))); }
        }


        /// <summary>
        /// 顧客基本操作サービスを取得する
        /// </summary>
        public IOmotenashiKokyakuService OmotenashiKokyakuService
        {
            get { return _OmotenashiKokyakuService ?? (_OmotenashiKokyakuService = BizProxy<IOmotenashiKokyakuService>.Create(new OmotenashiKokyakuService(this))); }
        }

        /// <summary>
        /// 車両基本操作サービスを取得する
        /// </summary>
        public IOmotenashiSyaryoService OmotenashiSyaryoService
        {
            get { return _OmotenashiSyaryoService ?? (_OmotenashiSyaryoService = BizProxy<IOmotenashiSyaryoService>.Create(new OmotenashiSyaryoService(this))); }
        }

        /// <summary>
        /// 来店通知情報操作サービスを取得する
        /// </summary>
        public INotifyVisitInfomationService NotifyVisitInfomationService
        {
            get { return _NotifyVisitInfomationService ?? (_NotifyVisitInfomationService = BizProxy<INotifyVisitInfomationService>.Create(new NotifyVisitInfomationService(this))); }
        }
        /// <summary>
        /// 特徴、行先登録サービスを取得する
        /// </summary>
        public ISC9L00242Service SC9L00242Service
        {
            get { return _SC9L00242Service ?? (_SC9L00242Service = BizProxy<ISC9L00242Service>.Create(new SC9L00242Service(this))); }
        }
        /// <summary>
        /// 顧客車両情報検索サービスを取得する
        /// </summary>
        public ISC9L00402Service SC9L00402Service
        {
            get { return _SC9L00402Service ?? (_SC9L00402Service = BizProxy<ISC9L00402Service>.Create(new SC9L00402Service(this))); }
        }
        /// <summary>
        /// 新規登録・お客様検索サービスを取得する
        /// </summary>
        public ISC9L00225Service SC9L00225Service
        {
            get { return _SC9L00225Service ?? (_SC9L00225Service = BizProxy<ISC9L00225Service>.Create(new SC9L00225Service(this))); }
        }
        /// <summary>
        /// 来店通知共通処理サービスを取得する
        /// </summary>
        public INotifyVisitService NotifyVisitService
        {
            get { return _NotifyVisitService ?? (_NotifyVisitService = BizProxy<INotifyVisitService>.Create(new NotifyVisitService(this))); }
        }

        /// <summary>
        /// 顔認証関連共通処理サービスを取得する
        /// </summary>
        public IFaceAuthenticationService FaceAuthenticationService
        {
            get { return _FaceAuthenticationService ?? (_FaceAuthenticationService = BizProxy<IFaceAuthenticationService>.Create(new FaceAuthenticationService(this))); }
        }
        /// <summary>
        /// 呈茶指示登録サービスを取得する
        /// </summary>
        public ITeicyaService TeicyaService
        {
            get { return _teicyaSijiService ?? (_teicyaSijiService = BizProxy<ITeicyaService>.Create(new TeicyaService(this))); }
        }

        /// <summary>
        /// 店内エリア情報サービスを取得する
        /// </summary>
        public ITenpoAreaService TenpoAreaService
        {
            get { return _tenpoAreaService ?? (_tenpoAreaService = BizProxy<ITenpoAreaService>.Create(new TenpoAreaService(this))); }
        }

        /// <summary>
        /// 顧客詳細情報 - 作業状況サービスを取得する
        /// </summary>
        public IOC9L00214Service OC9L00214Service
        {
            get { return _OC9L00214Service ?? (_OC9L00214Service = BizProxy<IOC9L00214Service>.Create(new OC9L00214Service(this))); }
        }

        /// <summary>
        /// 顧客詳細情報 - 来店者メモサービスを取得する
        /// </summary>
        public IOC9L00215Service OC9L00215Service
        {
            get { return _OC9L00215Service ?? (_OC9L00215Service = BizProxy<IOC9L00215Service>.Create(new OC9L00215Service(this))); }
        }

        /// <summary>
        /// 顧客情報更新通知を送信する
        /// </summary>
        public ISendNotifyUpdateCustomerInfoService SendNotifyUpdateCustomerInfoService
        {
            get { return _sendNotifyUpdateCustomerInfo ?? (_sendNotifyUpdateCustomerInfo = BizProxy<ISendNotifyUpdateCustomerInfoService>.Create(new SendNotifyUpdateCustomerInfoService(this))); }
        }

        /// <summary>
        /// eケア情報サービスを取得する
        /// </summary>
        public IECareService ECareService
        {
            get { return _ECareService ?? (_ECareService = BizProxy<IECareService>.Create(new ECareService(this))); }
        }

        /// <summary>
        /// iBeacon設定取得サービスを取得する
        /// </summary>
        public IIC9L00303Service IC9L00303Service
        {
            get { return _IC9L00303Service ?? (_IC9L00303Service = BizProxy<IIC9L00303Service>.Create(new IC9L00303Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 工程情報取得サービスを取得する
        /// </summary>
        public IIC9L00304Service IC9L00304Service
        {
            get { return _IC9L00304Service ?? (_IC9L00304Service = BizProxy<IIC9L00304Service>.Create(new IC9L00304Service((L0ServiceContext)this))); }
        }


        /// <summary>
        /// 工程別ウォッチ表示選択状態登録サービスを取得する
        /// </summary>
        public IIC9L00305Service IC9L00305Service
        {
            get { return _IC9L00305Service ?? (_IC9L00305Service = BizProxy<IIC9L00305Service>.Create(new IC9L00305Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 工程情報取得サービスを取得する
        /// </summary>
        public IIC9L00306Service IC9L00306Service
        {
            get { return _IC9L00306Service ?? (_IC9L00306Service = BizProxy<IIC9L00306Service>.Create(new IC9L00306Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 工程情報取得サービスを取得する
        /// </summary>
        public IIC9L00307Service IC9L00307Service
        {
            get { return _IC9L00307Service ?? (_IC9L00307Service = BizProxy<IIC9L00307Service>.Create(new IC9L00307Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// T-Connect開通ステイタス取得サービスを取得する
        /// </summary>
        public IIC9L09901Service IC9L09901Service
        {
            get { return _IC9L09901Service ?? (_IC9L09901Service = BizProxy<IIC9L09901Service>.Create(new IC9L09901Service((L0ServiceContext)this))); }
        }


        /// <summary>
        /// 洗車計画および洗車待ち時間の算出をする
        /// </summary>
        public IVehicleWashService VehicleWash
        {
            get { return _VehicleWash ?? (_VehicleWash = BizProxy<IVehicleWashService>.Create(new VehicleWashService(this))); }
        }

        /// <summary>
        /// 受付共通
        /// </summary>
        public IReceptionService ReceptionService
        {
            get { return _ReceptionService ?? (_ReceptionService = BizProxy<IReceptionService>.Create(new ReceptionService(this))); }
        }

        /// <summary>
        /// 来店予定を作成する
        /// </summary>
        public ICreateReservationService CreateReservationService
        {
            get { return _CreateReservationService ?? (_CreateReservationService = BizProxy<ICreateReservationService>.Create(new CreateReservationService(this))); }
        }

        /// <summary>
        /// 通知履歴の保存と取得をする
        /// </summary>
        public INotificationHistoryService NotificationHistoryService
        {
            get { return _NotificationHistoryService ?? (_NotificationHistoryService = BizProxy<INotificationHistoryService>.Create(new NotificationHistoryService(this))); }
        }

        /// <summary>
        /// お客様表示名を取得する
        /// </summary>
        public IGetCustomerDisplayNameService GetCustomerDisplayNameService
        {
            get { return _GetCustomerDisplayNameService ?? (_GetCustomerDisplayNameService = BizProxy<IGetCustomerDisplayNameService>.Create(new GetCustomerDisplayNameService(this))); }
        }
        /// <summary>
        /// 店内フロア一覧取得
        /// </summary>
        public ITenpoFloorService TenpoFloorService
        {
            get { return _TenpoFloorService ?? (_TenpoFloorService = BizProxy<ITenpoFloorService>.Create(new TenpoFloorService(this))); }
        }

        /// <summary>
        /// 詳細画面共通ヘッダ情報を取得する
        /// </summary>
        public IDetailCommonHeaderService DetailCommonHeaderService
        {
            get { return _DetailCommonHeaderService ?? (_DetailCommonHeaderService = BizProxy<IDetailCommonHeaderService>.Create(new DetailCommonHeaderService(this))); }
        }

        /// <summary>
        /// 目的確認・登録サービスを取得する
        /// </summary>
        public IPurposeService PurposeService
        {
            get { return _PurposeService ?? (_PurposeService = BizProxy<IPurposeService>.Create(new PurposeService(this))); }
        }

        /// <summary>
        /// 来店詳細画面サービスを取得する
        /// </summary>
        public ISC9L00243Service SC9L00243Service
        {
            get { return _SC9L00243Service ?? (_SC9L00243Service = BizProxy<ISC9L00243Service>.Create(new SC9L00243Service(this))); }
        }

        /// <summary>
        /// ご用命リストサービスを取得する
        /// </summary>
        public IGoyomeiService GoyomeiService
        {
            get { return _GoyomeiService ?? (_GoyomeiService = BizProxy<IGoyomeiService>.Create(new GoyomeiService(this))); }
        }
        public IZyuyoMemoService ZyuyoMemoService
        {
            get { return _ZyuyoMemoService ?? (_ZyuyoMemoService = BizProxy<IZyuyoMemoService>.Create(new ZyuyoMemoService(this))); }
        }
        /// <summary>
        /// 申し送りリストサービスを取得する
        /// </summary>
        public ITransferOfService TransferOfService
        {
            get { return _TransferOfService ?? (_TransferOfService = BizProxy<ITransferOfService>.Create(new TransferOfService(this))); }
        }

        /// <summary>
        /// 留意事項サービスを取得する
        /// </summary>
        public ICautionService CautionService
        {
            get { return _CautionService ?? (_CautionService = BizProxy<ICautionService>.Create(new CautionService(this))); }
        }

        /// <summary>
        /// 車名サービスを取得する
        /// </summary>
        public ISyameiService SyameiService
        {
            get { return _SyameiService ?? (_SyameiService = BizProxy<ISyameiService>.Create(new SyameiService(this))); }
        }

        /// <summary>
        /// 来店目的情報操作サービスを取得する
        /// </summary>
        public IVisitPurposeInfoService VisitPurposeInfo
        {
            get { return _VisitPurposeInfo ?? (_VisitPurposeInfo = BizProxy<IVisitPurposeInfoService>.Create(new VisitPurposeInfoService(this))); }
        }

        /// <summary>
        /// メモ情報更新サービスを取得する
        /// </summary>
        public IMemoService MemoService
        {
            get { return _MemoService ?? (_MemoService = BizProxy<IMemoService>.Create(new MemoService(this))); }
        }

        /// <summary>
        /// 施設予約サービスを取得する
        /// </summary>
        public IFacilityReservationService FacilityReservationService
        {
            get { return _FacilityReservationService ?? (_FacilityReservationService = BizProxy<IFacilityReservationService>.Create(new FacilityReservationService(this))); }
        }

        /// <summary>
        /// 鍵ラベル印刷サービスを取得する
        /// </summary>
        public IKeyTagLabelService KeyTagLabelService
        {
            get { return _KeyTagLabelService ?? (_KeyTagLabelService = BizProxy<IKeyTagLabelService>.Create(new KeyTagLabelService(this))); }
        }

        /// <summary>
        /// 車両状態サービスを取得する
        /// </summary>
        public IVehicleConditionService VehicleConditionService
        {
            get { return _VehicleConditionService ?? (_VehicleConditionService = BizProxy<IVehicleConditionService>.Create(new VehicleConditionService(this))); }
        }

        /// <summary>
        /// 洗車マスタメンテ
        /// </summary>
        public IVehicleWashMasterService VehicleWashMaster
        {
            get { return _VehicleWashMaster ?? (_VehicleWashMaster = BizProxy<IVehicleWashMasterService>.Create(new VehicleWashMasterService((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 予約更新Push共通
        /// </summary>
        public ISendNotifyUpdateReservationInfoService SendNotifyUpdateReservationInfo
        {
            get { return _SendNotifyUpdateReservationInfo ?? (_SendNotifyUpdateReservationInfo = BizProxy<ISendNotifyUpdateReservationInfoService>.Create(new SendNotifyUpdateReservationInfoService((L0ServiceContext)this))); }
        }

        /// <summary>
        /// RFID更新サービス取得
        /// </summary>
        public IRFtagInfoService RFtagInfo
        {
            get { return _RFtagInfoService ?? (_RFtagInfoService = BizProxy<IRFtagInfoService>.Create(new RFtagInfoService((L0ServiceContext)this))); }
        }

        public ISC9L00252Service SC9L00252Service
        {
            get { return _SC9L00252Service ?? (_SC9L00252Service = BizProxy<ISC9L00252Service>.Create(new SC9L00252Service((L0ServiceContext)this))); }
        }

        public ISC9L00254Service SC9L00254Service
        {
            get { return _SC9L00254Service ?? (_SC9L00254Service = BizProxy<ISC9L00254Service>.Create(new SC9L00254Service((L0ServiceContext)this))); }
        }

        public ISC9L09801Service SC9L09801
        {
            get { return _SC9L09801 ?? (_SC9L09801 = BizProxy<ISC9L09801Service>.Create(new SC9L09801Service((L0ServiceContext)this))); }
        }

        public ISC9L09802Service SC9L09802
        {
            get { return _SC9L09802 ?? (_SC9L09802 = BizProxy<ISC9L09802Service>.Create(new SC9L09802Service((L0ServiceContext)this))); }
        }

        public ISC9L09804Service SC9L09804
        {
            get { return _SC9L09804 ?? (_SC9L09804 = BizProxy<ISC9L09804Service>.Create(new SC9L09804Service((L0ServiceContext)this))); }
        }

        public ISC9L09805Service SC9L09805
        {
            get { return _SC9L09805 ?? (_SC9L09805 = BizProxy<ISC9L09805Service>.Create(new SC9L09805Service((L0ServiceContext)this))); }
        }

        public ISC9L09806Service SC9L09806
        {
            get { return _SC9L09806 ?? (_SC9L09806 = BizProxy<ISC9L09806Service>.Create(new SC9L09806Service((L0ServiceContext)this))); }
        }

        public ISC9L09807Service SC9L09807
        {
            get { return _SC9L09807 ?? (_SC9L09807 = BizProxy<ISC9L09807Service>.Create(new SC9L09807Service((L0ServiceContext)this))); }
        }

        public ISC9L09813Service SC9L09813
        {
            get { return _SC9L09813 ?? (_SC9L09813 = BizProxy<ISC9L09813Service>.Create(new SC9L09813Service((L0ServiceContext)this))); }
        }

        public ISC9L09815Service SC9L09815
        {
            get { return _SC9L09815 ?? (_SC9L09815 = BizProxy<ISC9L09815Service>.Create(new SC9L09815Service((L0ServiceContext)this))); }
        }

        public ISC9L09816Service SC9L09816
        {
            get { return _SC9L09816 ?? (_SC9L09816 = BizProxy<ISC9L09816Service>.Create(new SC9L09816Service((L0ServiceContext)this))); }
        }

        public ISC9L09817Service SC9L09817
        {
            get { return _SC9L09817 ?? (_SC9L09817 = BizProxy<ISC9L09817Service>.Create(new SC9L09817Service((L0ServiceContext)this))); }
        }

        public ISC9L09818Service SC9L09818
        {
            get { return _SC9L09818 ?? (_SC9L09818 = BizProxy<ISC9L09818Service>.Create(new SC9L09818Service((L0ServiceContext)this))); }
        }

        public ISC9L09819Service SC9L09819
        {
            get { return _SC9L09819 ?? (_SC9L09819 = BizProxy<ISC9L09819Service>.Create(new SC9L09819Service((L0ServiceContext)this))); }
        }

        public ISC9L09914Service SC9L09914
        {
            get { return _SC9L09914 ?? (_SC9L09914 = BizProxy<ISC9L09914Service>.Create(new SC9L09914Service((L0ServiceContext)this))); }
        }

        public ISC9L09915Service SC9L09915
        {
            get { return _SC9L09915 ?? (_SC9L09915 = BizProxy<ISC9L09915Service>.Create(new SC9L09915Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// SCスタッフメンテ
        /// </summary>
        public IScStaffControlService ScStaffControlService
        {
            get { return _ScStaffControlService ?? (_ScStaffControlService = BizProxy<IScStaffControlService>.Create(new ScStaffControlService((L0ServiceContext)this))); }
        }

        /// <summary>
        /// スタッフ行動設定
        /// </summary>
        public ISC9L09803Service SC9L09803Service
        {
            get { return _SC9L09803Service ?? (_SC9L09803Service = BizProxy<ISC9L09803Service>.Create(new SC9L09803Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// バッチ処理対象店舗マスタ取得
        /// </summary>
        public IGetBatchTargetTenpoService GetBatchTargetTenpoService
        {
            get { return _GetBatchTargetTenpoService ?? (_GetBatchTargetTenpoService = BizProxy<IGetBatchTargetTenpoService>.Create(new GetBatchTargetTenpoService((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 画面遷移メニュー
        /// </summary>
        public ISC9L00401Service SC9L00401
        {
            get { return _SC9L00401 ?? (_SC9L00401 = BizProxy<ISC9L00401Service>.Create(new SC9L00401Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// eケアウォーニング通知
        /// </summary>
        public IIC9L09902Service IC9L09902
        {
            get { return _IC9L09902 ?? (_IC9L09902 = BizProxy<IIC9L09902Service>.Create(new IC9L09902Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 顧客車両取込サービスを取得する
        /// </summary>
        public IBC9L09904Service BC9L09904
        {
            get { return _BC9L09904Service ?? (_BC9L09904Service = new BC9L09904Service(this)); }
        }

        /// トランザクションデータ削除サービスを取得する
        /// </summary>
        public IBC9L09907Service BC9L09907
        {
            get { return _BC9L09907Service ?? (_BC9L09907Service = new BC9L09907Service(this)); }
        }

        /// スタッフデータ削除サービスを取得する
        /// </summary>
        public IBC9L09908Service BC9L09908
        {
            get { return _BC9L09908Service ?? (_BC9L09908Service = new BC9L09908Service(this)); }
        }

        /// 夜間１回にLTCフラグを更新する（TM東京のみ）
        /// </summary>
        public IBC9L09913Service BC9L09913
        {
            get { return _BC9L09913Service ?? (_BC9L09913Service = new BC9L09913Service(this)); }
        }

        /// <summary>
        /// インフォメーションマーク表示有無を取得する
        /// </summary>
        public IInformationMarkService InformationMarkService
        {
            get { return _InformationMarkService ?? (_InformationMarkService = BizProxy<IInformationMarkService>.Create(new InformationMarkService((L0ServiceContext)this))); }
        }

        // おもてなし-1004 y.abe 2019/06/04 START
        /// <summary>
        /// 店舗種類サービスを取得する
        /// </summary>
        public IStoreTypeService StoreTypeService
        {
            get { return _StoreTypeService ?? (_StoreTypeService = BizProxy<IStoreTypeService>.Create(new StoreTypeService(this))); }
        }
        // おもてなし-1004 y.abe 2019/06/04 END

        /// <summary>
        /// フロアレイアウトマスメン用サービスを取得する
        /// </summary>
        public ISC9L09814Service SC9L09814
        {
            get { return _SC9L09814 ?? (_SC9L09814 = BizProxy<IInformationMarkService>.Create(new SC9L09814Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// ai21情報連携登録サービスを取得する
        /// </summary>
        public IIC9L09911Service IC9L09911Service
        {
            get { return _IC9L09911Service ?? (_IC9L09911Service = BizProxy<IIC9L09911Service>.Create(new IC9L09911Service((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 複製バッチ処理対象店舗マスタ取得
        /// </summary>
        public IGetCopyBatchTargetTenpoService GetCopyBatchTargetTenpoService
        {
            get { return _GetCopyBatchTargetTenpoService ?? (_GetCopyBatchTargetTenpoService = BizProxy<IGetCopyBatchTargetTenpoService>.Create(new GetCopyBatchTargetTenpoService((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 予約を複製する
        /// </summary>
        public ICreateCopyReservationService CreateCopyReservationService
        {
            get { return _CreateCopyReservationService ?? (_CreateCopyReservationService = BizProxy<ICreateCopyReservationService>.Create(new CreateCopyReservationService((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 販売店コードのチェック
        /// </summary>
        public IHanbaitenCheckerService HanbaitenCheckerService
        {
            get { return _HanbaitenCheckerService ?? (_HanbaitenCheckerService = BizProxy<IHanbaitenCheckerService>.Create(new HanbaitenCheckerService((L0ServiceContext)this))); }
        }

        /// <summary>
        /// 販売店コードのチェック
        /// </summary>
        public IGetRiyouHanbaitenMasterService GetRiyouHanbaitenMasterService
        {
            get { return _GetRiyouHanbaitenMasterService ?? (_GetRiyouHanbaitenMasterService = BizProxy<IGetRiyouHanbaitenMasterService>.Create(new GetRiyouHanbaitenMasterService((L0ServiceContext)this))); }
        }

        /// <summary>
        /// トークン発行
        /// </summary>
        public ITokenService TokenService
        {
            get { return _TokenService ?? (_TokenService = BizProxy<ITokenService>.Create(new TokenService((L0ServiceContext)this))); }
        }

        public IIphoneCookiesService IphoneCookiesService
        {
            get { return _IphoneCookiesService ?? (_IphoneCookiesService = BizProxy<IIphoneCookiesService>.Create(new IphoneCookiesService((L0ServiceContext)this))); }
        }

        #region テーブル
        public ITVWL310TService TVWL310TService
        {
            get { return _TVWL310TService ?? (_TVWL310TService = BizProxy<ITVWL310TService>.Create(new TVWL310TService((L0ServiceContext)this))); }
        }


        public ITVWL303MService TVWL303MService
        {
            get { return _TVWL303MService ?? (_TVWL303MService = BizProxy<ITVWL303MService>.Create(new TVWL303MService((L0ServiceContext)this))); }
        }
        #endregion

        #endregion
    }
}
