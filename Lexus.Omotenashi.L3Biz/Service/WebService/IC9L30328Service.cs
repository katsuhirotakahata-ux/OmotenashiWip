using System;
using System.Collections.Generic;
using System.Data;                      // DataTable
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           // WebServiceException
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L0Biz.Util;      // WebServiceUtil
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30326AreaInfoData
using Lexus.Omotenashi.Common.DbUtil;   // CommonUtil
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30328Service _IC9L30328 = null;
        public IIC9L30328Service IC9L30328Service
        {
            get { return _IC9L30328 ?? (_IC9L30328 = new IC9L30328Service((L3ServiceContext)this)); }
        }
    }
    #endregion

    class IC9L30328Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30328Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30328";
        #endregion

        #region コンストラクタ
        public IC9L30328Service(L3ServiceContext context)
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
        public IC9L30328CustomerInfoData GetCustomerInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            IC9L30328CustomerInfoData custmerInfo = null;

            // 会社コードのチェックを行う
            WebServiceUtil.CheckItemValue(kaisyaCd, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コードのチェックを行う
            WebServiceUtil.CheckItemValue(tenpoCd, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 来店通知IDのチェックを行う
            WebServiceUtil.CheckItemValue(kaisyaCd, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 顧客IDのチェックを行う
            WebServiceUtil.CheckItemValue(tenpoCd, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 顧客情報の取得
            DataTable customerInfoData = DbContext.IC9L30328.GetCustomerInfo(kaisyaCd, tenpoCd, cdNotifyVisit, customerId);
            if (1 <= customerInfoData.Rows.Count)
            {
                // データの領域確保
                custmerInfo = new IC9L30328CustomerInfoData();
                CommonUtil.SetDTOValueFromDataTable(custmerInfo, customerInfoData);
            }

            // 呈茶実績の取得
            DataTable drinkInfoData = DbContext.IC9L30328.GetDrinkInfo(kaisyaCd, tenpoCd, cdNotifyVisit, customerId);
            if (1 <= drinkInfoData.Rows.Count)
            {
                // データの領域確保
                custmerInfo.DrinkInfoDataList = new List<IC9L30328DrinkInfoData>();
                CommonUtil.SetDTOListValueFromDataTable(custmerInfo.DrinkInfoDataList, drinkInfoData);
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return custmerInfo;
        }


        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tAreaInfoData">エリア情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30328ResponseXmlData CreateResponseXml(string retCode, string msg, IC9L30328CustomerInfoData customerInfo, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30328ResponseXmlData createResponse = new IC9L30328ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30328ResponseXmlData.RootHead createRespHead = new IC9L30328ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30328ResponseXmlData.RootDetail createRespDetail = new IC9L30328ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30328ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            if (customerInfo != null) 
            {
                // CustomerInfo値の設定
                createRespDetail.CustomerInfo = new IC9L30328ResponseXmlData.CustomerInfo()
                {
                    CustomerId = customerInfo.CustomerID,
                    Okyakumei = customerInfo.OkyakuMei,
                    Okyakusei = customerInfo.OkyakuSei,
                    Siyousei = customerInfo.SiyosyaSei,
                    Siyoumei = customerInfo.SiyosyaMei,
                    Tanto = customerInfo.TantoSCMei,
                    Pair = customerInfo.TantoSCPMei,
                    DisplayOrder = customerInfo.CustomerID,
                    Image = customerInfo.KaoImag,
                    Ryuui = customerInfo.Ryui
                };

                // DrinkInfo値の設定
                createRespDetail.CustomerInfo.DrinkInfo = new IC9L30328ResponseXmlData.DrinkInfo()
                {
                    TeichaDate = customerInfo.TJisseki,
                    Memo = customerInfo.RTMemo
                };

                // Results値の設定
                createRespDetail.CustomerInfo.DrinkInfo.Results = new List<IC9L30328ResponseXmlData.Results>();
                if (customerInfo.DrinkInfoDataList != null)
                {
                    // リクエストの件数だけ結果をセットする
                    foreach (IC9L30328DrinkInfoData info in customerInfo.DrinkInfoDataList)
                    {
                        createRespDetail.CustomerInfo.DrinkInfo.Results.Add(new IC9L30328ResponseXmlData.Results()
                        {
                            TaichaDate = info.TeicyaDate,
                            DrinkName = info.DrinkName
                        });
                    }
                }

                if (customerInfo.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NEGOTIATION)  // 受付時来店目的が[商談]の場合
                {
                    // BussinessInfo値の設定
                    createRespDetail.CustomerInfo.BusinessInfo = new IC9L30328ResponseXmlData.BusinessInfo()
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
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30328RequestXmlData xmlData)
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
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdNotifyVisit, ItemID.CdNotifyVisit, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdNotifyVisit, WebServiceUtil.ValueType.OTHER);

            // 顧客ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CustomerId, ItemID.CustomerId, WebServiceUtil.ItemType.MANDATORY, ItemSize.CustomerId, WebServiceUtil.ValueType.OTHER);
        }
        #endregion

    }
}
