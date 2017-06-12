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
        private IVehicleWashReservationService _VehicleWashReservationService;
        private IVehicleWashScheduleService _VehicleWashScheduleService;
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

        #endregion

        public L0ServiceContext(string programId)
            : base(programId, new L0DbAccessContext(programId))
        {
        }

        public L0ServiceContext(string programId, BaseServiceContext serviceContext)
            : base(programId, new L0DbAccessContext(programId, serviceContext.DbContext.Connection,
                serviceContext.DbContext.TransactionHolder))
        {
            this.SetUserIdFunc(serviceContext.UserIdFunc);
        }

        #region サービスコンテキスト取得

        /// <summary>
        /// ログインサービスを取得する
        /// </summary>
        public ILoginService Login
        {
            get { return _loginService ?? (_loginService = new LoginService((L0ServiceContext)this)); }
        }

        public IGetMessageService GetMessage
        {
            get { return _getMessageService ?? (_getMessageService = new GetMessageService((L0ServiceContext)this)); }
        }

        /// <summary>
        /// 汎用通知サービスを取得する
        /// </summary>
        public IGeneralNotificationService GeneralPurposeNotification
        {
            get { return _generalPurposeNotificationService ?? (_generalPurposeNotificationService = new GeneralNotificationService(this)); }
        }

        /// <summary>
        /// 来店予定リストサービスを取得する
        /// </summary>
        public IGetReservationListService Reservation
        {
            get { return _getReservationListService ?? (_getReservationListService = new GetReservationListService(this)); }
        }
        /// <summary>
        /// 設定値マスタサービスを取得する
        /// </summary>
        public IGetSettingMasterService SettingMaster
        {
            get { return _getSettingMasterService ?? (_getSettingMasterService = new GetSettingMasterService(this)); }
        }

        /// <summary>
        /// 顧客詳細情報サービスを取得する
        /// </summary>
        public ICustomerDetailsService CustomerDetailsService
        {
            get { return _customerDetailsService ?? (_customerDetailsService = new CustomerDetailsService(this)); }
        }
        /// <summary>
        /// 受付情報サービスを取得する
        /// </summary>
        public IOC9L00212Service OC9L00212
        {
            get { return _OC9L00212Service ?? (_OC9L00212Service = new OC9L00212Service(this)); }
        }

        /// <summary>
        /// 来店者情報サービスを取得する
        /// </summary>
        public IOC9L00213Service OC9L00213
        {
            get { return _OC9L00213Service ?? (_OC9L00213Service = new OC9L00213Service(this)); }
        }
        public IReservationsCustomerService ReservationsCustomer
        {
            get { return _ReservationsCustomerService ?? (_ReservationsCustomerService = new ReservationsCustomerService(this)); }
        }

        public IReservationService ReservationService
        {
            get { return _ReservationService ?? (_ReservationService = new ReservationService(this)); }
        }
        
        /// <summary>
        /// 来店者サービスを取得する
        /// </summary>
        public IVisitorService VisitorService
        {
            get { return _visitorService ?? (_visitorService = new VisitorService(this)); }
        }

        public IOC9L00216Service OC9L00216
        {
            get { return _OC9L00216Service ?? (_OC9L00216Service = new OC9L00216Service(this)); }
        }

        /// <summary>
        /// 来店者チップサービスを取得する
        /// </summary>
        public IVisitorChipService VisitorChipService
        {
            get { return _visitorChipService ?? (_visitorChipService = new VisitorChipService(this)); }
        }
        

        /// <summary>
        /// 顧客基本操作サービスを取得する
        /// </summary>
        public IOmotenashiKokyakuService OmotenashiKokyakuService
        {
            get { return _OmotenashiKokyakuService ?? (_OmotenashiKokyakuService = new OmotenashiKokyakuService(this)); }
        }

        /// <summary>
        /// 車両基本操作サービスを取得する
        /// </summary>
        public IOmotenashiSyaryoService OmotenashiSyaryoService
        {
            get { return _OmotenashiSyaryoService ?? (_OmotenashiSyaryoService = new OmotenashiSyaryoService(this)); }
        }

        /// <summary>
        /// 来店通知情報操作サービスを取得する
        /// </summary>
        public INotifyVisitInfomationService NotifyVisitInfomationService
        {
            get { return _NotifyVisitInfomationService ?? (_NotifyVisitInfomationService = new NotifyVisitInfomationService(this)); }
        }
        /// <summary>
        /// 特徴、行先登録サービスを取得する
        /// </summary>
        public ISC9L00242Service SC9L00242Service
        {
            get { return _SC9L00242Service ?? (_SC9L00242Service = new SC9L00242Service(this)); }
        }
        /// <summary>
        /// 顧客車両情報検索サービスを取得する
        /// </summary>
        public ISC9L00402Service SC9L00402Service
        {
            get { return _SC9L00402Service ?? (_SC9L00402Service = new SC9L00402Service(this)); }
        }
        /// <summary>
        /// 新規登録・お客様検索サービスを取得する
        /// </summary>
        public ISC9L00225Service SC9L00225Service
        {
            get { return _SC9L00225Service ?? (_SC9L00225Service = new SC9L00225Service(this)); }
        }
        /// <summary>
        /// 来店通知共通処理サービスを取得する
        /// </summary>
        public INotifyVisitService NotifyVisitService
        {
            get { return _NotifyVisitService ?? (_NotifyVisitService = new NotifyVisitService(this)); }
        }

        /// <summary>
        /// 顔認証関連共通処理サービスを取得する
        /// </summary>
        public IFaceAuthenticationService FaceAuthenticationService
        {
            get { return _FaceAuthenticationService ?? (_FaceAuthenticationService = new FaceAuthenticationService(this)); }
        }
        /// <summary>
        /// 呈茶指示登録サービスを取得する
        /// </summary>
        public ITeicyaService TeicyaService
        {
            get { return _teicyaSijiService ?? (_teicyaSijiService = new TeicyaService(this)); }
        }

        /// <summary>
        /// 店内エリア情報サービスを取得する
        /// </summary>
        public ITenpoAreaService TenpoAreaService
        {
            get { return _tenpoAreaService ?? (_tenpoAreaService = new TenpoAreaService(this)); }
        }

        /// <summary>
        /// 顧客詳細情報 - 作業状況サービスを取得する
        /// </summary>
        public IOC9L00214Service OC9L00214Service
        {
            get { return _OC9L00214Service ?? (_OC9L00214Service = new OC9L00214Service(this)); }
        }

        /// <summary>
        /// 顧客詳細情報 - 来店者メモサービスを取得する
        /// </summary>
        public IOC9L00215Service OC9L00215Service
        {
            get { return _OC9L00215Service ?? (_OC9L00215Service = new OC9L00215Service(this)); }
        }

        /// <summary>
        /// 顧客情報更新通知を送信する
        /// </summary>
        public ISendNotifyUpdateCustomerInfoService SendNotifyUpdateCustomerInfoService
        {
            get { return _sendNotifyUpdateCustomerInfo ?? (_sendNotifyUpdateCustomerInfo = new SendNotifyUpdateCustomerInfoService(this)); }
        }

        /// <summary>
        /// eケア情報サービスを取得する
        /// </summary>
        public IECareService ECareService
        {
            get { return _ECareService ?? (_ECareService = new ECareService(this)); }
        }

        /// <summary>
        /// iBeacon設定取得サービスを取得する
        /// </summary>
        public IIC9L00303Service IC9L00303Service
        {
            get { return _IC9L00303Service ?? (_IC9L00303Service = new IC9L00303Service((L0ServiceContext)this)); }
        }

        /// <summary>
        /// 工程情報取得サービスを取得する
        /// </summary>
        public IIC9L00304Service IC9L00304Service
        {
            get { return _IC9L00304Service ?? (_IC9L00304Service = new IC9L00304Service((L0ServiceContext)this)); }
        }

        /// <summary>
        /// 洗車予約を作成する
        /// </summary>
        public IVehicleWashReservationService VehicleWashReservationService
        {
            get { return _VehicleWashReservationService ?? (_VehicleWashReservationService = new VehicleWashReservationService(this)); }
        }

        /// <summary>
        /// 洗車予約を作成する
        /// </summary>
        public IVehicleWashScheduleService VehicleWashScheduleService
        {
            get { return _VehicleWashScheduleService ?? (_VehicleWashScheduleService = new VehicleWashScheduleService(this)); }
        }

        /// <summary>
        /// 洗車計画および洗車待ち時間の算出をする
        /// </summary>
        public IVehicleWashService VehicleWash
        {
            get { return _VehicleWash ?? (_VehicleWash = new VehicleWashService(this)); }
        }

        /// <summary>
        /// 受付共通
        /// </summary>
        public IReceptionService ReceptionService
        {
            get { return _ReceptionService ?? (_ReceptionService = new ReceptionService(this)); }
        }

        /// <summary>
        /// 来店予定を作成する
        /// </summary>
        public ICreateReservationService CreateReservationService
        {
            get { return _CreateReservationService ?? (_CreateReservationService = new CreateReservationService(this)); }
        }

        /// <summary>
        /// 通知履歴の保存と取得をする
        /// </summary>
        public INotificationHistoryService NotificationHistoryService
        {
            get { return _NotificationHistoryService ?? (_NotificationHistoryService = new NotificationHistoryService(this)); }
        }

        /// <summary>
        /// お客様表示名を取得する
        /// </summary>
        public IGetCustomerDisplayNameService GetCustomerDisplayNameService
        {
            get { return _GetCustomerDisplayNameService ?? (_GetCustomerDisplayNameService = new GetCustomerDisplayNameService(this)); }
        }
        /// <summary>
        /// 店内フロア一覧取得
        /// </summary>
        public ITenpoFloorService TenpoFloorService
        {
            get { return _TenpoFloorService ?? (_TenpoFloorService = new TenpoFloorService(this)); }
        }

        /// <summary>
        /// 詳細画面共通ヘッダ情報を取得する
        /// </summary>
        public IDetailCommonHeaderService DetailCommonHeaderService
        {
            get { return _DetailCommonHeaderService ?? (_DetailCommonHeaderService = new DetailCommonHeaderService(this)); }
        }

        /// <summary>
        /// 目的確認・登録サービスを取得する
        /// </summary>
        public IPurposeService PurposeService
        {
            get { return _PurposeService ?? (_PurposeService = new PurposeService(this)); }
        }

        /// <summary>
        /// 来店詳細画面サービスを取得する
        /// </summary>
        public ISC9L00243Service SC9L00243Service
        {
            get { return _SC9L00243Service ?? (_SC9L00243Service = new SC9L00243Service(this)); }
        }

        /// <summary>
        /// ご用命リストサービスを取得する
        /// </summary>
        public IGoyomeiService GoyomeiService
        {
            get { return _GoyomeiService ?? (_GoyomeiService = new GoyomeiService(this)); }
        }

        /// <summary>
        /// 申し送りリストサービスを取得する
        /// </summary>
        public ITransferOfService TransferOfService
        {
            get { return _TransferOfService ?? (_TransferOfService = new TransferOfService(this)); }
        }

        /// <summary>
        /// 留意事項サービスを取得する
        /// </summary>
        public ICautionService CautionService
        {
            get { return _CautionService ?? (_CautionService = new CautionService(this)); }
        }

        /// <summary>
        /// 車名サービスを取得する
        /// </summary>
        public ISyameiService SyameiService
        {
            get { return _SyameiService ?? (_SyameiService = new SyameiService(this)); }
        }

        /// <summary>
        /// 来店目的情報操作サービスを取得する
        /// </summary>
        public IVisitPurposeInfoService VisitPurposeInfo
        {
            get { return _VisitPurposeInfo ?? (_VisitPurposeInfo = new VisitPurposeInfoService(this)); }
        }

        /// <summary>
        /// メモ情報更新サービスを取得する
        /// </summary>
        public IMemoService MemoService
        {
            get { return _MemoService ?? (_MemoService = new MemoService(this)); }
        }

        /// <summary>
        /// 施設予約サービスを取得する
        /// </summary>
        public IFacilityReservationService FacilityReservationService
        {
            get { return _FacilityReservationService ?? (_FacilityReservationService = new FacilityReservationService(this)); }
        }

        /// <summary>
        /// 鍵ラベル印刷サービスを取得する
        /// </summary>
        public IKeyTagLabelService KeyTagLabelService
        {
            get { return _KeyTagLabelService ?? (_KeyTagLabelService = new KeyTagLabelService(this)); }
        }
        
        /// <summary>
        /// 車両状態サービスを取得する
        /// </summary>
        public IVehicleConditionService VehicleConditionService
        {
            get { return _VehicleConditionService ?? (_VehicleConditionService = new VehicleConditionService(this)); }
        }

        /// <summary>
        /// 洗車マスタメンテ
        /// </summary>
        public IVehicleWashMasterService VehicleWashMaster
        {
            get { return _VehicleWashMaster ?? (_VehicleWashMaster = new VehicleWashMasterService((L0ServiceContext)this)); }
        }
        #endregion
    }
}
