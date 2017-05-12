using System;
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
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30326AreaInfoData
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;


namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30327Service _IC9L30327 = null;
        public IIC9L30327Service IC9L30327Service
        {
            get { return _IC9L30327 ?? (_IC9L30327 = new IC9L30327Service((L3ServiceContext)this)); }
        }
    }
    #endregion

    class IC9L30327Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30327Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30327";
        #endregion

        #region コンストラクタ
        public IC9L30327Service(L3ServiceContext context)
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
            /// エリアコード
            /// </summary>
            public static readonly string AreaCode = "004";

            /// <summary>
            /// リストの取得開始位置
            /// </summary>
            public static readonly string Index = "005";

            /// <summary>
            /// リスト要求数
            /// </summary>
            public static readonly string Size = "006";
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
            /// エリアコード
            /// </summary>
            public static readonly int AreaCode = 2;

            /// <summary>
            /// リストの取得開始位置
            /// </summary>
            public static readonly int Index = 10;

            /// <summary>
            /// リスト要求数
            /// </summary>
            public static readonly int Size = 10;
        }
        #endregion


        #region メソッド
        /// </summary>
        /// 顧客情報一覧を取得する
        /// <param name="xmlData">IC9L30327RequestXmlData</param>
        /// <returns>エリア情報</returns>
        public IC9L30327Model GetAreaVisitors(string kaisyaCd, string tenpoCd, string AreaCode, string Index, string Size, string TransmissionDate)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            //データ取得
            List<IC9L30327_DTO> list = new List<IC9L30327_DTO>();
            list = DbContext.IC9L30327.GetCustomerInfo(kaisyaCd, tenpoCd, AreaCode, Index, Size);

            List<L30327_CustomerInfoData> tList = new List<L30327_CustomerInfoData>();
            IC9L30327Model ResultData = new IC9L30327Model();
            ResultData.Count = "0";
            //ResultData.ResultCode = "0000";
            //ResultData.Message = string.Empty;

            if (list != null && list.Count > 0)
            {
                //変換
                DbUtil.SetDTOListValueFromDTOList<L30327_CustomerInfoData, IC9L30327_DTO>(tList, list);
            }
            ResultData.ReceivedDate = TransmissionDate;
            ResultData.TransmissionDate = DateTime.Now.ToString();
            ResultData.Count = tList.Count.ToString();
            ResultData.Data = (tList.Count != 0) ? tList : null;

            //ResultData.setParameter(xmlData.Head.TransmissionDate, "0000", string.Empty, list);
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));

            return ResultData;
        }


        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="IC9L30327Model">顧客情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <param name="IC9L30327RequestXmlData">リクエストXML</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30327ResponseXmlData CreateResponseXml(string retCode, string msg, IC9L30327Model tCustomerInfoData, DateTime rcvDate, IC9L30327RequestXmlData xmlData)
        {
            // Responseクラス生成
            IC9L30327ResponseXmlData createResponse = new IC9L30327ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30327ResponseXmlData.RootHead createRespHead = new IC9L30327ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30327ResponseXmlData.RootDetail createRespDetail = new IC9L30327ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30327ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            //AppleWatch用にPathを取得
            string strFacePath = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE_AW];

            // CustomerList値の設定
            createRespDetail.CustomerList = new IC9L30327ResponseXmlData.CustomerList();
            createRespDetail.CustomerList.Count = "0";
            if (xmlData != null &&
                xmlData.Detail != null &&
                string.IsNullOrEmpty(xmlData.Detail.Index))
            {
                createRespDetail.CustomerList.Index = "0";
            }
            else if (!string.IsNullOrEmpty(xmlData.Detail.Index))
            {
                createRespDetail.CustomerList.Index = xmlData.Detail.Index;
            }
            else
            {
                createRespDetail.CustomerList.Index = "";
            }

            if (tCustomerInfoData != null)
            {
                //データ件数をセット
                createRespDetail.CustomerList.Count = tCustomerInfoData.Count;

                if (tCustomerInfoData.Data != null)
                {
                    string dispNameKana = "";

                    // リクエストの件数だけ結果をセットする
                    foreach (L30327_CustomerInfoData info in tCustomerInfoData.Data)
                    {
                        // お客様カナ 姓・名 生成
                        dispNameKana = info.KnOkyakuse;
                        dispNameKana = (!string.IsNullOrEmpty(dispNameKana)) ? dispNameKana + " " + info.KnOkyakume : info.KnOkyakume;

                        createRespDetail.CustomerList.CustomerInfo.Add(new IC9L30327ResponseXmlData.CustomerInfo()
                        {
                            CdNotifyVisit = info.CdRtt != null ? info.CdRtt: "",
                            CustomerId = info.CdCstmr != null ? info.CdCstmr : "",
                            TipNo = info.NoRChip != null ? info.NoRChip : "",
                            TipKbn = info.KbRChip != null ? info.KbRChip : "",
                            Kanamei = dispNameKana != null ? dispNameKana : "",
                            Kanjimei = info.KjOkyaku != null ? info.KjOkyaku : "",
                            ImageUrl = info.ImageUrl != null ? System.IO.Path.Combine(strFacePath,  info.ImageUrl.Replace(@"\","/")) : "",
                            RyuuiFlag = info.RyuuiFlag != null ? info.RyuuiFlag : ""
                        });
                    }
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
        public void CheckXmlData(IC9L30327RequestXmlData xmlData)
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

            //エリアコード
            WebServiceUtil.CheckItemValue(xmlData.Detail.AreaCode, ItemID.AreaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.AreaCode, WebServiceUtil.ValueType.OTHER);

            // リスト取得開始位置
            WebServiceUtil.CheckItemValue(xmlData.Detail.Index, ItemID.Index, WebServiceUtil.ItemType.OPTIONAL, ItemSize.Index, WebServiceUtil.ValueType.NUMERIC);

            //要求数
            WebServiceUtil.CheckItemValue(xmlData.Detail.Size, ItemID.Size, WebServiceUtil.ItemType.OPTIONAL, ItemSize.Size, WebServiceUtil.ValueType.NUMERIC);
        }

        #endregion

    }
}
