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

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30329Service _IC9L30329 = null;
        public IIC9L30329Service IC9L30329Service
        {
            get { return _IC9L30329 ?? (_IC9L30329 = new IC9L30329Service((L3ServiceContext)this)); }
        }
    }
    #endregion

    class IC9L30329Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30329Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30329";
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

            // 予約情報を取得
            //Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetReservationList"));
            //customer.Reservation = L0Service.Reservation.GetReservationListForInsideManagement(kaisyaCd, tenpoCd, DateTime.Now.ToString("yyyyMMdd"), customerDTO.cdVcl, customerDTO.vclCustomr);

            //// 呈茶実績の取得
            //Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetDrinkInfo"));
            //List<IC9L30329DrinkInfoDataDTO> drinkInfoDTO = DbContext.IC9L30329.GetDrinkInfo(kaisyaCd, tenpoCd, cdNotifyVisit, customerId);

            //// 変換
            //customer.DrinkInfoDataList = new List<IC9L30329DrinkInfoData>();
            //DbUtil.SetDTOListValueFromDTOList<IC9L30329DrinkInfoData, IC9L30329DrinkInfoDataDTO>(customer.DrinkInfoDataList, drinkInfoDTO);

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
                    customer.DrinkCustomerInfo[i].KnOkyakuse = "Oturesama" + i;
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
                    Mem = customerInfo.MjMemo != null ? customerInfo.MjMemo : "",
                    Daisya = "",
                    Mokuteki = (customerInfo.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING)
                             ? ""
                             : cnvNullToString(customerInfo.MokutekiMei),
                    FgMokutekiColor = (customerInfo.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING ||
                                       customerInfo.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH_UNFIX)
                                    ? "1"
                                    : "0",
                    Mousiokuri = customerInfo.Mousi != null ? customerInfo.Mousi : "",
                };

                // DrinkInfo値の設定
                createRespDetail.CustomerInfo.DrinkInfo = new IC9L30329ResponseXmlData.DrinkInfo();
                if (customerInfo.TJisseki.HasValue) { createRespDetail.CustomerInfo.DrinkInfo.TeichaDate = customerInfo.TJisseki.Value.ToString("yyyy/MM/dd HH:mm:ss"); }
                createRespDetail.CustomerInfo.DrinkInfo.Memo = customerInfo.RTMemo;

                // CarInfo値の設定
                createRespDetail.CustomerInfo.CarInfo = new IC9L30329ResponseXmlData.CarInfo()
                {
                    CarId = customerInfo.cdVcl.ToString() != null ? customerInfo.cdVcl.ToString() : "",
                    CarName = customerInfo.mjSyasyu != null ? Util.GetShortenVehicleModelName(customerInfo.mjSyasyu) : "",
                    CarColor = customerInfo.mjColor != null ? customerInfo.mjColor : "",
                    CarNumber = customerInfo.noNoseiri ?? "",
                    WarehousingTime = cnvNullToString(customerInfo.DtYoyaku + customerInfo.TmYoyaku),
                    WorkSituation =  ConvUtil.GetWorkStatusText(customerInfo.Mokuteki, customerInfo.cdSttsmaint, customerInfo.cdSttswash, customerInfo.cdSttswipe),
                    WorkCompletionTime = cnvNullToString(customerInfo.ddSgyoend + customerInfo.tmSgyoend),
                    ParkingArea = customerInfo.cdPArea != null ? customerInfo.cdPArea : "",

                    DeliveryTime = customerInfo.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait ? cnvNullToString(customerInfo.ddUHkyotei + customerInfo.tmUHkyotei)
                                 : customerInfo.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut ? cnvNullToString(customerInfo.ddUmodori + customerInfo.tmUmodori)
                                 : " "
                                 ,
                };


                // 引渡時間を設定する
                //SetHikiwatashi(createRespDetail.CustomerInfo, customerInfo);

                // DrinkCustomer値の設定
                createRespDetail.CustomerInfo.DrinkInfo.DrinkCustomer = new List<IC9L30329ResponseXmlData.DrinkCustomer>();

                foreach (var drinkCustomerInfo in customerInfo.DrinkCustomerInfo)
                {
                    var drinkCustomer = new IC9L30329ResponseXmlData.DrinkCustomer();
                    drinkCustomer.Kanamei = drinkCustomerInfo.KnOkyakuse + (string.IsNullOrEmpty(drinkCustomerInfo.KnOkyakume) ? "" : " " + drinkCustomerInfo.KnOkyakume);
                    drinkCustomer.Kanjimei = drinkCustomerInfo.KjOkyakum;
                    drinkCustomer.ImageUrl = drinkCustomerInfo.MjSskaoimg;

                    var results = new List<IC9L30329ResponseXmlData.Results>();
                    foreach (var drinkInfo in drinkCustomerInfo.DrinkInfoDataList)
                    {
                        var result = new IC9L30329ResponseXmlData.Results();
                        result.TeichaDate = drinkInfo.TeicyaDate != null ? drinkInfo.TeicyaDate.ToString("yyyy/MM/dd HH:mm:ss") : "";
                        result.DrinkName = drinkInfo.DrinkName;
                        result.DrinkName2 = drinkInfo.DrinkName2;
                        results.Add(result);
                    }
                    drinkCustomer.Results = results;

                    createRespDetail.CustomerInfo.DrinkInfo.DrinkCustomer.Add(drinkCustomer);
                }

                // BussinessInfo値の設定
                createRespDetail.CustomerInfo.BusinessInfo = new IC9L30329ResponseXmlData.BusinessInfo()
                {
                    Memo = customerInfo.MjGoyomei
                };
            }

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// 引渡時間を設定する
        /// </summary>
        /// <param name="CstmrInfo"></param>
        /// <param name="reservationList"></param>
        /// <returns></returns>
        private IC9L30329ResponseXmlData.CustomerInfo SetHikiwatashi(IC9L30329ResponseXmlData.CustomerInfo CstmrInfo,
                                                                     IC9L30329CustomerInfoData cstmerInfoData)
        {
            // 待ち外出区分が「待ち」の場合
            if (cstmerInfoData.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait)
            {
                CstmrInfo.CarInfo.DeliveryTime = cnvNullToString(cstmerInfoData.ddUHkyotei + cstmerInfoData.tmUHkyotei);
            }
            // 待ち外出区分が「外出」の場合
            else if (cstmerInfoData.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut)
            {
                CstmrInfo.CarInfo.DeliveryTime = cnvNullToString(cstmerInfoData.ddUmodori + cstmerInfoData.tmUmodori);
            }
            else
            {
                CstmrInfo.CarInfo.DeliveryTime = " ";
            }

            return CstmrInfo;
        }

        /// <summary>
        /// 対象データがnull または string.Emptyの時は半角スペースを入れる
        /// </summary>
        /// <param name="cdNyusyukko"></param>
        /// <param name="Nyusyukko"></param>
        /// <returns></returns>
        private string cnvNullToString(string val)
        {
            string ret = " ";
            if (string.IsNullOrEmpty(val) == false)
            {
                ret = val;
            }
            return ret;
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
            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 来店通知ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdNotifyVisit, ItemID.CdNotifyVisit, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdNotifyVisit, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

            // 顧客ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CustomerId, ItemID.CustomerId, WebServiceUtil.ItemType.MANDATORY, ItemSize.CustomerId, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);
        }
        #endregion

    }
}
