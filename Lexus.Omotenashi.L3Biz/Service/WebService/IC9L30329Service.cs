using System;
using System.Linq;
using System.Collections.Generic;
using System.Configuration;
using System.Data;                      // DataTable
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;   // CommonUtil
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           // WebServiceException
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;      // WebServiceUtil
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz;           // DbUtil
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30329CustomerInfoData
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30329;
using System.Globalization;
using CD_MOKUTEKI = Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI;
using CD_MAINTSTAT = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_MAINTSTAT;
using CD_WASHSTAT = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_WASHSTAT;
using CD_WIPESTAT = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_WIPESTAT;

namespace Lexus.Omotenashi.L3Biz.Service
{

    class IC9L30329Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30329Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private static readonly string FUNC_ID = "IC9L30329";

        /// <summary>
        /// カルテレスサーバーURL
        /// </summary>
        private static readonly string KARTELESS_URL = "KartelessUrl";

        /// <summary>
        /// ロケ情報取得APIのパス
        /// </summary>
        private const string API_PATH_GET_LOCATION_INFO = "/A0/08/IC9A09908.asmx/GetLocationInfo";

        /// <summary>
        /// AppleWatch用洗車フラグ：オン
        /// </summary>
        public static readonly string SELF_CAR_WASH_ON = "1";

        /// <summary>
        /// AppleWatch用洗車フラグ：オフ
        /// </summary>
        public static readonly string SELF_CAR_WASH_OFF = "";
        #endregion

        #region コンストラクタ
        public IC9L30329Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion


        #region 公開定数
        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly string TransmissionDate = "001";

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly string KaisyaCode = "002";

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string TenpoCode = "003";

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly string CdNotifyVisit = "004";

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string CustomerId = "005";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "006";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly int TransmissionDate = 19;

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly int CdNotifyVisit = 10;

            /// <summary>
            /// 顧客ID
            /// </summary>
            public static readonly int CustomerId = 10;
        }
        #endregion


        #region メソッド

        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        public IC9L30329CustomerInfoData GetCustomerInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId)
        {
            // L0サービス作成
            L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.ServiceContext);

            // L0サービスからDBコンテキストを取得
            L0DbAccess.L0DbAccessContext l0DbContext = (L0DbAccess.L0DbAccessContext)L0Service.DbContext;

            // 顧客情報の取得（客リストの基準）
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetCustomerInfo"));
            IC9L30329CustomerInfoDataDTO customerDTO = DbContext.IC9L30329.GetCustomerInfo(kaisyaCd, tenpoCd, cdNotifyVisit, customerId);

            if (customerDTO.CustomerID == null)
            {   // 客リストにデータが存在しない場合

                // 顧客情報の取得（来店通知の名義人基準）
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetCustomerInfoMeigi"));
                customerDTO = DbContext.IC9L30329.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, cdNotifyVisit, customerId);
            }
            // 変換
            IC9L30329CustomerInfoData customer = new IC9L30329CustomerInfoData();
            DbUtil.SetDTOValueFromDTO<IC9L30329CustomerInfoData, IC9L30329CustomerInfoDataDTO>(customer, customerDTO);

            // 顧客情報に完了前通知年月日をセットする
            SetWorkCompletionBeforeTime(kaisyaCd, tenpoCd, customer);

            // 呈茶リスト取得
            List<IC9L30329_CustomerDTO> teicyaCus = DbContext.IC9L30329.GetTeicyaCustomer(kaisyaCd, tenpoCd, cdNotifyVisit);
            DbUtil.SetDTOListValueFromDTOList<IC9L30329DrinkCustomerInfo, IC9L30329_CustomerDTO>(customer.DrinkCustomerInfo, teicyaCus);

            for (int i = 0; i < customer.DrinkCustomerInfo.Count; i++)
            {
                if (customer.DrinkCustomerInfo[i].KbZokugara == "0") // 本人以外
                {
                    customer.DrinkCustomerInfo[i].KnOkyakuse = customer.DispNameKanaSei;
                    customer.DrinkCustomerInfo[i].KnOkyakume = customer.DispNameKanaMei;
                    customer.DrinkCustomerInfo[i].KjOkyakum = customer.DispNameKanji;
                }
                else
                {
                    customer.DrinkCustomerInfo[i].KnOkyakuse = "ｵﾂﾚｻﾏ" + i;
                    customer.DrinkCustomerInfo[i].KnOkyakume = "";
                    customer.DrinkCustomerInfo[i].KjOkyakum = "お連れ様" + i;
                }

                // 呈茶実績の取得
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetDrinkInfo: " + i));
                List<IC9L30329DrinkInfoDataDTO> drinkInfoDTO = DbContext.IC9L30329.GetDrinkInfo(
                                                                    kaisyaCd,
                                                                    tenpoCd,
                                                                    cdNotifyVisit,
                                                                    customer.DrinkCustomerInfo[i].CdCstmr);

                DbUtil.SetDTOListValueFromDTOList<IC9L30329DrinkInfoData, IC9L30329DrinkInfoDataDTO>(
                                            customer.DrinkCustomerInfo[i].DrinkInfoDataList, drinkInfoDTO);
            }

            // 設定値マスタからサービス入庫区分取得
            SettingMasterModel setting = L0Service.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L01, L3Constant.CD_SETTING.KB_SERVICE_DISP);
            customer.KbServiceDisp = setting.SettingValue;

            // 客リストにデータが存在する場合
            if (customerDTO.CustomerID != null)
            {
                //ロケ情報取得
                customer.CarLocation = GetCarLocation(kaisyaCd, tenpoCd, customerId, customer);

                //洗車フラグ設定
                customer.SelfCarWashFlg = GetSelfCarWashFlg(kaisyaCd, tenpoCd, customer);

                if (decimal.TryParse(customerId, out decimal cdCstmr))
                {
                    customer.LtcFlg = l0DbContext.CustomerDetails.GetLtcFlag(cdCstmr, kaisyaCd);

                    List<ZyuyoMemoModel> zyuyoMemoList = L0Service.ZyuyoMemoService.GetZyuyoMemoList(kaisyaCd, cdCstmr);
                    customer.JuyoMemo = L0Service.GeneralPurposeNotification.ToParameterValue(zyuyoMemoList);
                    customer.FgJms = zyuyoMemoList.Count > 1 ? "1" : "0";
                }
            }

            return customer;
        }


        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tAreaInfoData">エリア情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30329ResponseXmlData CreateResponseXml(string retCode, string msg, IC9L30329CustomerInfoData customerInfo, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30329ResponseXmlData createResponse = new IC9L30329ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30329ResponseXmlData.RootHead createRespHead = new IC9L30329ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30329ResponseXmlData.RootDetail createRespDetail = new IC9L30329ResponseXmlData.RootDetail();

            //AppleWatch用にPathを取得
            string strFacePath = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE_AW];

            //AppleWatch用に車両画像Pathを取得
            string strVclPath = ConfigurationManager.AppSettings[PgConst.AppSettings.GATE_CAMERA_IMAGE_PATH_BASE_AW];

            // Common値の設定
            createRespDetail.Common = new IC9L30329ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            if (customerInfo != null)
            {
                string DispNameKana = "";
                DispNameKana = customerInfo.DispNameKanaSei;
                if (!string.IsNullOrEmpty(DispNameKana))
                {
                    DispNameKana += " " + customerInfo.DispNameKanaMei;
                }

                // CustomerInfo値の設定
                createRespDetail.CustomerInfo = new IC9L30329ResponseXmlData.CustomerInfo()
                {
                    CustomerId = customerInfo.CustomerID != null ? customerInfo.CustomerID : "",
                    Kanamei = DispNameKana != null ? DispNameKana : "",
                    Kanjimei = customerInfo.DispNameKanji != null ? customerInfo.DispNameKanji : "",
                    SamaFlag = customerInfo.NewFlg != null ? customerInfo.NewFlg : "",
                    Tanto = customerInfo.TantoSCMei != null ? customerInfo.TantoSCMei : "",
                    Pair = customerInfo.TantoSCPMei != null ? customerInfo.TantoSCPMei : "",
                    Image = customerInfo.KaoImag != null ? System.IO.Path.Combine(strFacePath, customerInfo.KaoImag.Replace(@"\", "/")) : "",
                    Tokki = customerInfo.TokkiJiko != null ? customerInfo.TokkiJiko : "",
                    Ryuui = customerInfo.Ryui != null ? customerInfo.Ryui : "",
                    Goyomei = customerInfo.Goyomei != null ? customerInfo.Goyomei : "",
                    Memo = customerInfo.MjMemo != null ? customerInfo.MjMemo : "",
                    Mokuteki = (customerInfo.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING)
                             ? ""
                             : Util.CnvNullToString(customerInfo.MokutekiMei),
                    FgMokutekiColor = (customerInfo.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING ||
                                       customerInfo.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH_UNFIX)
                                    ? "1"
                                    : "0",
                    Daisya = customerInfo.Daisyame != null ? customerInfo.Daisyame : "",
                    TantoCode = customerInfo.TantoSCCd != null ? customerInfo.TantoSCCd : "",
                    TantoTS = (customerInfo.TantoTSMei != null) && (customerInfo.KbServiceDisp != "0") ? customerInfo.TantoTSMei : "",
                    LtcFlg = customerInfo.LtcFlg,
                    JuyoMemo = customerInfo.JuyoMemo,
                    FgJms = customerInfo.FgJms,
                };

                // DrinkInfo値の設定
                createRespDetail.CustomerInfo.DrinkInfo = new IC9L30329ResponseXmlData.DrinkInfo();
                if (customerInfo.TJisseki.HasValue) { createRespDetail.CustomerInfo.DrinkInfo.TeichaDate = customerInfo.TJisseki.Value.ToString("yyyy/MM/dd HH:mm:ss"); }
                var latestTJisseki = customerInfo.TJisseki; // 呈茶日時(最新)
                createRespDetail.CustomerInfo.DrinkInfo.Memo = customerInfo.RTMemo;

                // DrinkCustomer値の設定
                createRespDetail.CustomerInfo.DrinkInfo.DrinkCustomer = new List<IC9L30329ResponseXmlData.DrinkCustomer>();

                foreach (var drinkCustomerInfo in customerInfo.DrinkCustomerInfo)
                {
                    var drinkCustomer = new IC9L30329ResponseXmlData.DrinkCustomer();
                    drinkCustomer.Kanamei = drinkCustomerInfo.KnOkyakuse + (string.IsNullOrEmpty(drinkCustomerInfo.KnOkyakume) ? "" : " " + drinkCustomerInfo.KnOkyakume);
                    drinkCustomer.Kanjimei = drinkCustomerInfo.KjOkyakum;
                    drinkCustomer.ImageUrl = drinkCustomerInfo.MjSskaoimg != null ? System.IO.Path.Combine(strFacePath, drinkCustomerInfo.MjSskaoimg.Replace(@"\", "/")) : "";

                    var results = new List<IC9L30329ResponseXmlData.Results>();
                    foreach (var drinkInfo in drinkCustomerInfo.DrinkInfoDataList)
                    {
                        var result = new IC9L30329ResponseXmlData.Results();
                        result.TeichaDate = drinkInfo.TeicyaDate != null ? drinkInfo.TeicyaDate.ToString("yyyy/MM/dd HH:mm:ss") : "";
                        result.DrinkName = Util.CnvNullToString(drinkInfo.DrinkName);
                        result.DrinkName2 = Util.CnvNullToString(drinkInfo.DrinkName2);
                        results.Add(result);
                        // 呈茶時刻の最新と比較
                        if (latestTJisseki == null ||
                            latestTJisseki < drinkInfo.TeicyaDate)
                        {
                            latestTJisseki = drinkInfo.TeicyaDate;
                        }
                    }
                    drinkCustomer.Results = results;
                    // 呈茶0件の場合でもタグのみ生成する
                    if (drinkCustomer.Results.Count == 0)
                    {
                        drinkCustomer.Results.Add(new IC9L30329ResponseXmlData.Results {
                            TeichaDate = "",
                            DrinkName = "",
                            DrinkName2 = ""
                        });
                    }

                    createRespDetail.CustomerInfo.DrinkInfo.DrinkCustomer.Add(drinkCustomer);
                }
                createRespDetail.CustomerInfo.DrinkInfo.TeichaDate = latestTJisseki != null ? ((DateTime)latestTJisseki).ToString("yyyy/MM/dd HH:mm:ss") : "";

                // 洗車が無効か
                bool isWashDisabled = (
                    customerInfo.Mokuteki == CD_MOKUTEKI.SERVICE &&
                    customerInfo.cdSttsmaint == CD_MAINTSTAT.COMPLETE &&
                    customerInfo.cdSttswash == CD_WASHSTAT.WAIT &&
                    customerInfo.cdSttswipe == CD_WIPESTAT.WAIT
                    ) ? (customerInfo.DtWashDisabled != null ? true : false) : false;

                // CarInfo値の設定
                createRespDetail.CustomerInfo.CarInfo = new IC9L30329ResponseXmlData.CarInfo()
                {
                    CarId = customerInfo.cdVcl.ToString() != null ? customerInfo.cdVcl.ToString() : "",
                    CarName = customerInfo.mjSyasyu != null ? Util.GetShortenVehicleModelName(customerInfo.mjSyasyu) : "",
                    CarColor = customerInfo.mjColor != null ? customerInfo.mjColor : "",
                    CarNumber = customerInfo.noNoseiri ?? "",
                    WarehousingTime = Util.CnvNullToString(customerInfo.DtYoyaku + customerInfo.TmYoyaku),
                    WorkSituation = ConvUtil.GetWorkStatusText(customerInfo.Mokuteki, customerInfo.cdSttsmaint, customerInfo.cdSttswash, customerInfo.cdSttswipe, isWashDisabled),
                    WorkCompletionBeforeTime = customerInfo.WorkCompletionBeforeTime != null ? customerInfo.WorkCompletionBeforeTime : "",
                    WorkCompletionTime = Util.CnvNullToString(customerInfo.ddSgyoend + customerInfo.tmSgyoend),
                    ParkingArea = customerInfo.cdPArea != null ? customerInfo.cdPArea : "",
                    // おもてなし-1278 mod start
                    //DeliveryTime = customerInfo.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait ? Util.CnvNullToString(customerInfo.ddUHkyotei + customerInfo.tmUHkyotei)
                    //             : customerInfo.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut ? Util.CnvNullToString(customerInfo.ddUmodori + customerInfo.tmUmodori)
                    //             : " "
                    DeliveryTime = customerInfo.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait && customerInfo.fgKyukeigaisyutu != "1" ? Util.CnvNullToString(customerInfo.ddUHkyotei + customerInfo.tmUHkyotei)
                                 : customerInfo.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut && customerInfo.fgKyukeigaisyutu != "1" ? Util.CnvNullToString(customerInfo.ddUmodori + customerInfo.tmUmodori)
                                 : customerInfo.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait && customerInfo.fgKyukeigaisyutu == "1" ? Util.CnvNullToString(customerInfo.ddUmodori + customerInfo.tmUmodori)
                                 : " "
                        // おもてなし-1278 mod end
                                 ,
                    CarLocation = customerInfo.CarLocation != null ? customerInfo.CarLocation : "-",
                    SelfCarWashFlg = customerInfo.SelfCarWashFlg != null ? customerInfo.SelfCarWashFlg : "",
                    VclImage = customerInfo.Vclpicnm != null ? System.IO.Path.Combine(strVclPath, customerInfo.Vclpicnm.Replace(@"\", "/")) : "",
                };

                // BussinessInfo値の設定
                createRespDetail.CustomerInfo.BusinessInfo = new IC9L30329ResponseXmlData.BusinessInfo()
                {
                    Memo = customerInfo.MjGoyomei
                };

                // セルフ洗車フラグがオンの場合、作業状況を編集する
                if (SELF_CAR_WASH_ON.Equals(customerInfo.SelfCarWashFlg))
                {
                    // 洗車管理有無区分＝セルフ洗車、来店目的＝洗車の場合、作業状況を連携しない
                    createRespDetail.CustomerInfo.CarInfo.WorkSituation = "-";
                }
            }

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30329RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }
            // 販売店コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 来店通知ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdNotifyVisit, ItemID.CdNotifyVisit, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdNotifyVisit, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

            // 顧客ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CustomerId, ItemID.CustomerId, WebServiceUtil.ItemType.MANDATORY, ItemSize.CustomerId, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);
        }

        /// <summary>
        /// AppleWatch用に洗車フラグを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="custmerId">顧客ID</param>
        /// <param name="customer">顧客情報</param>
        /// <returns>洗車フラグ</returns>
        private string GetCarLocation(string cdKaisya, string cdTenpo, string custmerId, IC9L30329CustomerInfoData customer)
        {
            // L0サービス作成
            L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.ServiceContext);

            // 設定値マスタからカルテレスロケ情報取得区分を取得
            var kartelessLocation = L0Service.SettingMaster.GetSettingMaster(cdKaisya, cdTenpo, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.KARTELESS_LOCATION);
            if (kartelessLocation == null || L3Constant.DB.KB_KARTELESS_LOCATION.OFF.Equals(kartelessLocation.SettingValue))
            {
                return ""; //ロケ機能を使用しない(responseで空タグを送信)
            }

            // 顧客IDを数値に変換
            decimal cdCstmr;
            if (!Decimal.TryParse(custmerId, out cdCstmr))
            {
                return null;
            }

            // 予約日がない場合、予約IDは取得できない
            if (string.IsNullOrEmpty(customer.DtYoyaku) || string.IsNullOrEmpty(customer.TmYoyaku))
            {
                return null;
            }

            // 予約IDを取得
            var yoyakuId = L0Service.PurposeService.GetYoyakuId(cdKaisya, cdTenpo, cdCstmr, customer.cdVcl, customer.DtYoyaku, customer.TmYoyaku).FirstOrDefault();
            if (yoyakuId == null)
            {
                return null;
            }

            // SMB予約IDを取得
            var noSmbYoyakuId = GetCdSmbYoyaku(yoyakuId);
            if (noSmbYoyakuId == null)
            {
                return null;
            }

            // ロケ取得APIを呼び出す
            var location = CallGetLocationInfoWebService(cdKaisya, cdTenpo, noSmbYoyakuId);
            return location;
        }

        /// <summary>
        /// カルテレスのWebServiceを呼び出してロケ情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="noSmbYoyakuId">SMB予約ID</param>
        /// <returns>ロケ情報</returns>
        private static string CallGetLocationInfoWebService(string cdKaisya, string cdTenpo, decimal? noSmbYoyakuId)
        {
            var request = new IC9A09908RequestXmlData()
            {
                Head = new IC9A09908RequestXmlData.RootHead()
                {
                    TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
                },
                Detail = new IC9A09908RequestXmlData.RootDetail()
                {
                    CdKaisya = cdKaisya,
                    CdTenpo = cdTenpo,
                    NoYoyakuId = noSmbYoyakuId.ToString(),
                },
            };

            try
            {
                var uriBuilder = new UriBuilder(ConfigurationManager.AppSettings[KARTELESS_URL]);
                uriBuilder.Path = API_PATH_GET_LOCATION_INFO;

                var caller = new Lexus.Common.WebServiceCaller<IC9A09908RequestXmlData, IC9A09908ResponseXmlData>();
                var response = caller.Send(FUNC_ID, uriBuilder.Uri, request);

                IC9A09908ResponseXmlData.IC9A09908ResultId resultId;
                if (response != null
                    && Enum.TryParse(response.Detail.Common.ResultId, out resultId))
                {
                    switch (resultId)
                    {
                        case IC9A09908ResponseXmlData.IC9A09908ResultId.SUCCESS:
                            return response.Detail.LocationInfo.Location;
                        case IC9A09908ResponseXmlData.IC9A09908ResultId.ERR_NOT_FOUND:
                            return IC9A09908ResponseXmlData.LOCATION_NOT_FOND;
                        default:
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                Log.Error(string.Format("appId:{0}", FUNC_ID), e);
            }
            return IC9A09908ResponseXmlData.LOCATION_ERROR;
        }

        /// <summary>
        /// 予約IDに紐付くSMB予約IDを取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>SMB予約ID</returns>
        private decimal? GetCdSmbYoyaku(decimal cdYoyaku)
        {
            // L0サービス作成
            L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.ServiceContext);

            // L0サービスからDBコンテキストを取得
            var L0DbContext = (L0DbAccess.L0DbAccessContext)L0Service.DbContext;

            // 予約IDに紐付くTVWL101Tを取得
            var reservation = L0DbContext.ReservationRepository.GetReservationInfo(cdYoyaku);
            if (reservation == null || string.IsNullOrEmpty(reservation.CdSmbyoyaku))
            {
                return null;
            }

            // SMB予約IDを数値に変換する
            decimal noSmbYoyakuId;
            if (!Decimal.TryParse(reservation.CdSmbyoyaku, out noSmbYoyakuId))
            {
                return null;
            }
            return noSmbYoyakuId;
        }

        /// <summary>
        /// AppleWatch用に洗車フラグを取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="customer">顧客情報</param>
        /// <returns>洗車フラグ</returns>
        private string GetSelfCarWashFlg(string kaisyaCd, string tenpoCd, IC9L30329CustomerInfoData customer)
        {
            // L0サービス作成
            L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.ServiceContext);

            // 洗車管理有無区分
            var washManage = L0Service.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L00, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting).SettingValue;

            //セルフ洗車で来店目的に「洗車」を含む場合
            var selfCarWashFlg = L0Constant.TVWL003MConst.L0.WashManageKbn.SELF.Equals(washManage)
                && L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash.Equals(customer.Mokuteki);

            return selfCarWashFlg ? SELF_CAR_WASH_ON : SELF_CAR_WASH_OFF;
        }

        /// <summary>
        /// 顧客情報に作業完了前通知時間をセットする
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="customer"></param>
        private void SetWorkCompletionBeforeTime(string kaisyaCd, string tenpoCd, IC9L30329CustomerInfoData customer)
        {
            // L0サービス作成
            L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.ServiceContext);

            //設定値マスタから作業完了前通知有無区分取得
            SettingMasterModel wCompbfrNtcSetting = L0Service.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd,
                                                                                                 L3Constant.DB.CD_GMBLOCK.L03,
                                                                                                 L3Constant.CD_SETTING.WORK_COMPBFR_NOTICE);
            //設定値マスタから作業完了前通知するN分前時間を取得
            SettingMasterModel wCompbfrNtcNMinSetting = L0Service.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd,
                                                                                                 L3Constant.DB.CD_GMBLOCK.L03,
                                                                                                 L3Constant.CD_SETTING.WORK_COMPBFR_NOTICE_TIME);

            int wCompbfrNMin;
            if (wCompbfrNtcSetting.SettingValue == L3Constant.DB.KB_WORK_COMPBFR_NOTICE.ON &&
                    int.TryParse(wCompbfrNtcNMinSetting.SettingValue, out wCompbfrNMin) == true)
            {//作業完了前通知区分が1: 通知有　になっている かつ 作業完了前通知するN分前時間が数値の場合

                // SMB予約である かつ 入庫状態である場合
                if (!string.IsNullOrEmpty(customer.CdSmbyoyaku) &&
                    customer.CdNyusyukko == L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_MACHI &&
                    customer.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)           // 来店目的がサービスである
                {
                    // おもてなし-1300 mod start 作業完了日時で判断ではなく出庫日時(引渡日時)で判断に変更
                    //DateTime? dtSagyoStart = Util.ConvDbDate(customer.ddSgyostart, customer.tmSgyostart);
                    //DateTime? dtSagyoEnd = Util.ConvDbDate(customer.ddSgyoend, customer.tmSgyoend);
                    DateTime? dtSagyoStart = Util.ConvDbDate(customer.ddSgyostart, customer.tmSgyostart);
                    DateTime? dtSagyoEnd = Util.ConvDbDate(customer.ddYHkyotei, customer.tmYHkyotei);
                    // おもてなし-1300 mod end 作業完了日時で判断ではなく出庫日時(引渡日時)で判断に変更

                    // 開始・終了時間の取得に成功した場合
                    if (dtSagyoStart != null && dtSagyoEnd != null)
                    {
                        // XXX 作業時間が、作業完了前通知するN分前時間より大きかどうかは見ない
                        // XXX 現在時刻が、作業完了のN分前時間～作業完了時間に、含まれるかどうかは見ない

                        // 作業完了前通知年月日に値をセット
                        customer.WorkCompletionBeforeTime = dtSagyoEnd.Value.AddMinutes(-wCompbfrNMin).ToString("yyyyMMddHHmm");
                    }
                }
            }
        }

        #endregion

    }
}
