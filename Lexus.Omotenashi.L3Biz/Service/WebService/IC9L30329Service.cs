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
using Lexus.Omotenashi.L3Biz;       // DbUtil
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
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetReservationList"));
            customer.Reservation = L0Service.Reservation.GetReservationListForInsideManagement(kaisyaCd, tenpoCd, DateTime.Now.ToString("yyyyMMdd"), customerDTO.cdVcl, customerDTO.vclCustomr);

            // 入出庫区分名称
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetNyusyukkoNameInfo"));
            DbUtil.SetDTOListValueFromDTOList<IC9L30329NyusyukkoData, IC9L30329NyusyukkoDataDTO>(customer.Nyusyukko, this.DbContext.IC9L30329.GetNyusyukkoNameInfo(kaisyaCd, tenpoCd));

            // 呈茶実績の取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetDrinkInfo"));
            List<IC9L30329DrinkInfoDataDTO> drinkInfoDTO = DbContext.IC9L30329.GetDrinkInfo(kaisyaCd, tenpoCd, cdNotifyVisit, customerId);

            // 変換
            customer.DrinkInfoDataList = new List<IC9L30329DrinkInfoData>();
            DbUtil.SetDTOListValueFromDTOList<IC9L30329DrinkInfoData, IC9L30329DrinkInfoDataDTO>(customer.DrinkInfoDataList, drinkInfoDTO);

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
                // CustomerInfo値の設定
                createRespDetail.CustomerInfo = new IC9L30329ResponseXmlData.CustomerInfo()
                {
                    CustomerId = customerInfo.CustomerID != null ? customerInfo.CustomerID : "",
                    Okyakumei = customerInfo.OkyakuMei != null ? customerInfo.OkyakuMei : "",
                    Okyakusei = customerInfo.OkyakuSei != null ? customerInfo.OkyakuSei : "",
                    Siyousei = customerInfo.SiyosyaSei != null ? customerInfo.SiyosyaSei : "",
                    Siyoumei = customerInfo.SiyosyaMei != null ? customerInfo.SiyosyaMei : "",
                    Tanto = customerInfo.TantoSCMei != null ? customerInfo.TantoSCMei : "",
                    Pair = customerInfo.TantoSCPMei != null ? customerInfo.TantoSCPMei : "",
                    Image = customerInfo.KaoImag != null ? System.IO.Path.Combine(strFacePath, customerInfo.KaoImag.Replace(@"\", "/")) : "",
                    Ryuui = customerInfo.Ryui != null ? customerInfo.Ryui : "",
                };

                // 活動目的の設定
                if (customerInfo.Reservation.Count != 0)
                {
                    SetMokuteki(createRespDetail.CustomerInfo, customerInfo.Reservation, customerInfo.Nyusyukko);
                }
                else
                {
                    SetMokutekiWithoutReservation(createRespDetail.CustomerInfo, customerInfo);
                }

                // DrinkInfo値の設定
                createRespDetail.CustomerInfo.DrinkInfo = new IC9L30329ResponseXmlData.DrinkInfo();
                //if (customerInfo.TJisseki.HasValue) { createRespDetail.CustomerInfo.DrinkInfo.TeichaDate = customerInfo.TJisseki.Value; }
                if (customerInfo.TJisseki.HasValue) { createRespDetail.CustomerInfo.DrinkInfo.TeichaDate = customerInfo.TJisseki.Value.ToString("yyyy/MM/dd HH:mm:ss"); }
                createRespDetail.CustomerInfo.DrinkInfo.Memo = customerInfo.RTMemo;

                // 引渡日時の導出
                DateTime dateTime = DateTime.MaxValue;
                DateTime.TryParseExact(customerInfo.recvDate + customerInfo.recvTime, "yyyyMMddHHmm", new CultureInfo("ja-JP"), DateTimeStyles.None, out dateTime);

                // CarInfo値の設定
                createRespDetail.CustomerInfo.CarInfo = new IC9L30329ResponseXmlData.CarInfo()
                {
                    CarId = customerInfo.cdVcl.ToString() != null ? customerInfo.cdVcl.ToString() : "",
                    CarName = customerInfo.mjSyasyu != null ? Util.GetShortenVehicleModelName(customerInfo.mjSyasyu) : "",
                    CarColor = customerInfo.mjColor != null ? customerInfo.mjColor : "",
                    ParkingArea = customerInfo.cdPArea != null ? customerInfo.cdPArea : "",
                    WorkSituation = customerInfo.cdSttswork != null ? ConvUtil.GetWorkStatusText(customerInfo.Mokuteki, customerInfo.cdSttswork) : "",
                    DeliveryDate = dateTime != null ? dateTime.ToString("yyyy/MM/dd HH:mm:ss") : "",
                    CarNumber = customerInfo.noNoseiri ?? "",
                    WorkCompletionTime = customerInfo.tmSgyoend ?? "",
                };

                // Results値の設定
                createRespDetail.CustomerInfo.DrinkInfo.Results = new List<IC9L30329ResponseXmlData.Results>();
                if (customerInfo.DrinkInfoDataList != null)
                {
                    // リクエストの件数だけ結果をセットする
                    foreach (IC9L30329DrinkInfoData info in customerInfo.DrinkInfoDataList)
                    {
                        createRespDetail.CustomerInfo.DrinkInfo.Results.Add(new IC9L30329ResponseXmlData.Results()
                        {
                            //TeichaDate = info.TeicyaDate,
                            TeichaDate = info.TeicyaDate != null ? info.TeicyaDate.ToString("yyyy/MM/dd HH:mm:ss") : "",
                            DrinkName = info.DrinkName
                        });
                    }
                }

                if (customerInfo.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NEGOTIATION)  // 受付時来店目的が[商談]の場合
                {
                    // BussinessInfo値の設定
                    createRespDetail.CustomerInfo.BusinessInfo = new IC9L30329ResponseXmlData.BusinessInfo()
                    {
                        Memo = customerInfo.SDMemo
                    };
                }
            }

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// 活動目的を登録する
        /// </summary>
        /// <param name="CstmrInfo"></param>
        /// <param name="reservationList"></param>
        /// <param name="NyusyukkoList"></param>
        /// <returns></returns>
        private IC9L30329ResponseXmlData.CustomerInfo SetMokuteki(IC9L30329ResponseXmlData.CustomerInfo CstmrInfo,
                                                                  List<ReservationModel> reservationList,
                                                                  List<IC9L30329NyusyukkoData> NyusyukkoList)
        {

            int MaxCount = 5;

            CstmrInfo.MaxYotei = (reservationList.Count > MaxCount ? "5" : reservationList.Count.ToString());　　　 // 複数来店の最大値


            // 活動目的1
            int idx = 0;
            if (reservationList.Count == 0)
            {
                CstmrInfo.Mokuteki = " ";
                CstmrInfo.Katudo = " ";
                CstmrInfo.Yotei = " ";
                CstmrInfo.Hikyotei = " ";
                CstmrInfo.Mem = " ";
                CstmrInfo.Daisya = " ";
                CstmrInfo.StatusCd = " ";
            }
            else
            {
                CstmrInfo.Mokuteki = cnvNullToString(reservationList[idx].MjMokua);
                CstmrInfo.Katudo = cnvNullToString(GetKatudoMokuteki(reservationList[idx].CdNyushukko, NyusyukkoList));
                CstmrInfo.Yotei = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmYotei));
                CstmrInfo.Hikyotei = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmHkyotei));
                CstmrInfo.Mem = cnvNullToString(reservationList[idx].MjMem);
                CstmrInfo.Daisya = cnvNullToString(reservationList[idx].MjDaisyame);
                CstmrInfo.StatusCd = cnvNullToString(reservationList[idx].CdStatus);
            }

            // 活動目的2
            idx = 1;
            if (reservationList.Count > 1 && idx < MaxCount)
            {
                CstmrInfo.Mokuteki2 = cnvNullToString(reservationList[idx].MjMokua);
                CstmrInfo.Katudo2 = cnvNullToString(GetKatudoMokuteki(reservationList[idx].CdNyushukko, NyusyukkoList));
                CstmrInfo.Yotei2 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmYotei));
                CstmrInfo.Hikyotei2 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmHkyotei));
                CstmrInfo.Mem2 = cnvNullToString(reservationList[idx].MjMem);
                CstmrInfo.Daisya2 = cnvNullToString(reservationList[idx].MjDaisyame);
                CstmrInfo.StatusCd2 = cnvNullToString(reservationList[idx].CdStatus);
            }

            // 活動目的3
            idx = 2;
            if (reservationList.Count > 2 && idx < MaxCount)
            {
                CstmrInfo.Mokuteki3 = cnvNullToString(reservationList[idx].MjMokua);
                CstmrInfo.Katudo3 = cnvNullToString(GetKatudoMokuteki(reservationList[idx].CdNyushukko, NyusyukkoList));
                CstmrInfo.Yotei3 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmYotei));
                CstmrInfo.Hikyotei3 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmHkyotei));
                CstmrInfo.Mem3 = cnvNullToString(reservationList[idx].MjMem);
                CstmrInfo.Daisya3 = cnvNullToString(reservationList[idx].MjDaisyame);
                CstmrInfo.StatusCd3 = cnvNullToString(reservationList[idx].CdStatus);
            }

            // 活動目的4
            idx = 3;
            if (reservationList.Count > 3 && idx < MaxCount)
            {
                CstmrInfo.Mokuteki4 = cnvNullToString(reservationList[idx].MjMokua);
                CstmrInfo.Katudo4 = cnvNullToString(GetKatudoMokuteki(reservationList[idx].CdNyushukko, NyusyukkoList));
                CstmrInfo.Yotei4 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmYotei));
                CstmrInfo.Hikyotei4 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmHkyotei));
                CstmrInfo.Mem4 = cnvNullToString(reservationList[idx].MjMem);
                CstmrInfo.Daisya4 = cnvNullToString(reservationList[idx].MjDaisyame);
                CstmrInfo.StatusCd4 = cnvNullToString(reservationList[idx].CdStatus);
            }

            // 活動目的5
            idx = 4;
            if (reservationList.Count > 4 && idx < MaxCount)
            {
                CstmrInfo.Mokuteki5 = cnvNullToString(reservationList[idx].MjMokua);
                CstmrInfo.Katudo5 = cnvNullToString(GetKatudoMokuteki(reservationList[idx].CdNyushukko, NyusyukkoList));
                CstmrInfo.Yotei5 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmYotei));
                CstmrInfo.Hikyotei5 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmHkyotei));
                CstmrInfo.Mem5 = cnvNullToString(reservationList[idx].MjMem);
                CstmrInfo.Daisya5 = cnvNullToString(reservationList[idx].MjDaisyame);
                CstmrInfo.StatusCd5 = cnvNullToString(reservationList[idx].CdStatus);
            }

            // 活動目的6
            idx = 5;
            if (reservationList.Count > 5 && idx < MaxCount)
            {
                CstmrInfo.Mokuteki6 = cnvNullToString(reservationList[idx].MjMokua);
                CstmrInfo.Katudo6 = cnvNullToString(GetKatudoMokuteki(reservationList[idx].CdNyushukko, NyusyukkoList));
                CstmrInfo.Yotei6 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmYotei));
                CstmrInfo.Hikyotei6 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmHkyotei));
                CstmrInfo.Mem6 = cnvNullToString(reservationList[idx].MjMem);
                CstmrInfo.Daisya6 = cnvNullToString(reservationList[idx].MjDaisyame);
                CstmrInfo.StatusCd6 = cnvNullToString(reservationList[idx].CdStatus);
            }

            // 活動目的7
            idx = 6;
            if (reservationList.Count > 6 && idx < MaxCount)
            {
                CstmrInfo.Mokuteki7 = cnvNullToString(reservationList[idx].MjMokua);
                CstmrInfo.Katudo7 = cnvNullToString(GetKatudoMokuteki(reservationList[idx].CdNyushukko, NyusyukkoList));
                CstmrInfo.Yotei7 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmYotei));
                CstmrInfo.Hikyotei7 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmHkyotei));
                CstmrInfo.Mem7 = cnvNullToString(reservationList[idx].MjMem);
                CstmrInfo.Daisya7 = cnvNullToString(reservationList[idx].MjDaisyame);
                CstmrInfo.StatusCd7 = cnvNullToString(reservationList[idx].CdStatus);
            }

            // 活動目的8
            idx = 7;
            if (reservationList.Count > 7 && idx < MaxCount)
            {
                CstmrInfo.Mokuteki8 = cnvNullToString(reservationList[idx].MjMokua);
                CstmrInfo.Katudo8 = cnvNullToString(GetKatudoMokuteki(reservationList[idx].CdNyushukko, NyusyukkoList));
                CstmrInfo.Yotei8 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmYotei));
                CstmrInfo.Hikyotei8 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmHkyotei));
                CstmrInfo.Mem8 = cnvNullToString(reservationList[idx].MjMem);
                CstmrInfo.Daisya8 = cnvNullToString(reservationList[idx].MjDaisyame);
                CstmrInfo.StatusCd8 = cnvNullToString(reservationList[idx].CdStatus);
            }

            // 活動目的9
            idx = 8;
            if (reservationList.Count > 8 && idx < MaxCount)
            {
                CstmrInfo.Mokuteki9 = cnvNullToString(reservationList[idx].MjMokua);
                CstmrInfo.Katudo9 = cnvNullToString(GetKatudoMokuteki(reservationList[idx].CdNyushukko, NyusyukkoList));
                CstmrInfo.Yotei9 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmYotei));
                CstmrInfo.Hikyotei9 = Util.cnvTime0000(cnvNullToString(reservationList[idx].TmHkyotei));
                CstmrInfo.Mem9 = cnvNullToString(reservationList[idx].MjMem);
                CstmrInfo.Daisya9 = cnvNullToString(reservationList[idx].MjDaisyame);
                CstmrInfo.StatusCd9 = cnvNullToString(reservationList[idx].CdStatus);
            }
            return CstmrInfo;
        }


        /// <summary>
        /// 予約が無い場合の活動目的を登録する
        /// </summary>
        /// <param name="CstmrInfo"></param>
        /// <param name="reservationList"></param>
        /// <param name="NyusyukkoList"></param>
        /// <returns></returns>
        private IC9L30329ResponseXmlData.CustomerInfo SetMokutekiWithoutReservation(
                                                                IC9L30329ResponseXmlData.CustomerInfo CstmrInfo,
                                                                IC9L30329CustomerInfoData customerInfo)
        {
            CstmrInfo.MaxYotei = "1";
            CstmrInfo.Mokuteki = cnvNullToString(customerInfo.MokutekiMei);
            // 待ち外出区分が「待ち」の場合
            if (customerInfo.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait)
            {
                CstmrInfo.Hikyotei = cnvNullToString(customerInfo.tmHkyotei);
            }
            // 待ち外出区分が「外出」の場合
            else if (customerInfo.kbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut)
            {
                CstmrInfo.Hikyotei = cnvNullToString(customerInfo.tmUmodori);
            }
            else
            {
                CstmrInfo.Hikyotei = " ";
            }

            // 取得できない要素には空文字を代入する
            CstmrInfo.Katudo = " ";
            CstmrInfo.Yotei = " ";
            CstmrInfo.Mem = " ";
            CstmrInfo.Daisya = " ";
            CstmrInfo.StatusCd = " ";

            return CstmrInfo;
        }

        /// <summary>
        /// 活動目的名称を取得する
        /// </summary>
        /// <param name="cdNyusyukko"></param>
        /// <param name="Nyusyukko"></param>
        /// <returns></returns>
        private string GetKatudoMokuteki(string cdNyusyukko, List<IC9L30329NyusyukkoData> Nyusyukko)
        {
            string mjMokuteki = "";
            for (int i = 0; i < Nyusyukko.Count; i++)
            {
                if (Nyusyukko[i].cdNyusyukko == cdNyusyukko)
                {
                    mjMokuteki = Nyusyukko[i].mjNyusyukko;
                }
            }
            return mjMokuteki;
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
