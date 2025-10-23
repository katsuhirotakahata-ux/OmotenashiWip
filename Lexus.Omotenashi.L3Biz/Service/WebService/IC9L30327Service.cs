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

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "007";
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
        public IC9L30327Model GetAreaVisitors(string kaisyaCd, string tenpoCd, string AreaCode, string TransmissionDate)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // L0サービス作成
            L0ServiceContext L0Service = new L0ServiceContext(FUNC_ID, this.ServiceContext);

            // L0サービスからDBコンテキストを取得
            L0DbAccess.L0DbAccessContext l0DbContext = (L0DbAccess.L0DbAccessContext)L0Service.DbContext;

            //データ取得
            List<IC9L30327_DTO> list = new List<IC9L30327_DTO>();
            list = DbContext.IC9L30327.GetCustomerInfo(kaisyaCd, tenpoCd, AreaCode);


            //変換
            var aList = new List<L30327_AreaListData>();
            string saveAreaCd = "";
            string saveTableNo = "";
            string[] arrAreaCode = AreaCode.Split(',');
            L30327_AreaListData area = new L30327_AreaListData();
            L30327_TableListData table = new L30327_TableListData();
            foreach (IC9L30327_DTO data in list) 
            {
                // 引数のエリアコードに無いデータは飛ばす
                if (AreaCode.Trim().Length > 0 && !AreaCode.Contains(data.CdTArea))
                {
                    continue;
                }

                L30327_CustomerInfoData customer = new L30327_CustomerInfoData();
                
                customer.CdRtt = data.CdRtt.ToString();
                customer.CdCstmr = data.CdCstmr.ToString();
                customer.NoRChip = data.NoRChip;
                customer.KbRChip = data.KbRChip;
                customer.KnOkyakuse = data.KnOkyakuse;
                customer.KnOkyakume = data.KnOkyakume;
                customer.KjOkyaku = data.KjOkyaku;
                customer.ImageUrl = data.ImageUrl;
                customer.RyuuiFlag = data.RyuuiFlag;
                customer.MousiFlag = data.MousiFlag;
                customer.InformationMarkFlag = GetInformationMarkFlag(kaisyaCd, tenpoCd, customer.CdRtt, customer.RyuuiFlag, customer.MousiFlag);
                customer.LtcFlg = l0DbContext.CustomerDetails.GetLtcFlag(data.CdCstmr, kaisyaCd);

                if (saveAreaCd.Trim().Length == 0)
                {
                    area.CdTArea = data.CdTArea;
                    area.MjTANameA = data.MjTANameA;
                    table.CdTableNo = data.CdTableNo;
                    table.MjTableNo = data.MjTableNo;
                    table.Customer.Add(customer);
                    saveAreaCd = data.CdTArea;
                    saveTableNo = data.CdTableNo;
                }
                else if (saveAreaCd == data.CdTArea)
                {
                    if (saveTableNo == data.CdTableNo)
                    {
                        table.Customer.Add(customer);
                    }
                    else
                    {
                        area.Table.Add(table);
                        table = new L30327_TableListData();
                        table.CdTableNo = data.CdTableNo;
                        table.MjTableNo = data.MjTableNo;
                        table.Customer.Add(customer);
                        saveTableNo = data.CdTableNo;
                    }
                }
                else
                {
                    area.Table.Add(table);
                    aList.Add(area);
                    table = new L30327_TableListData();
                    area = new L30327_AreaListData();
                    area.CdTArea = data.CdTArea;
                    area.MjTANameA = data.MjTANameA;
                    table.CdTableNo = data.CdTableNo;
                    table.MjTableNo = data.MjTableNo;
                    table.Customer.Add(customer);
                    saveAreaCd = data.CdTArea;
                    saveTableNo = data.CdTableNo;
                }
            }

            if (area.CdTArea != null && area.CdTArea.Trim().Length > 0)
            {
                if (table.Customer !=  null && table.Customer.Count > 0)
                {
                    area.Table.Add(table);
                }
                aList.Add(area);
            }
            List<L30327_CustomerInfoData> tList = new List<L30327_CustomerInfoData>();
            IC9L30327Model ResultData = new IC9L30327Model();
            ResultData.ReceivedDate = TransmissionDate;
            ResultData.TransmissionDate = DateTime.Now.ToString();
            ResultData.Data = (aList.Count != 0) ? aList : null;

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
            createRespDetail.AreaList = new List<IC9L30327ResponseXmlData.AreaList>();

            if (tCustomerInfoData != null)
            {
                if (tCustomerInfoData.Data != null)
                {
                    string dispNameKana = "";

                    // 取得したエリア内顧客情報をエリア内顧客情報一覧取得IF（Response）に入れる
                    foreach (L30327_AreaListData info in tCustomerInfoData.Data)
                    {
                        // AreaList作成
                        IC9L30327ResponseXmlData.AreaList arealist = new IC9L30327ResponseXmlData.AreaList();
                        arealist.AreaCode = info.CdTArea != null ? info.CdTArea : "";
                        arealist.AreaName = info.MjTANameA != null ? info.MjTANameA : "";
                        foreach (L30327_TableListData table in info.Table)
                        {
                            // TableListInfo作成
                            IC9L30327ResponseXmlData.TableListInfo tableinfo = new IC9L30327ResponseXmlData.TableListInfo();
                            tableinfo.TableNo = table.CdTableNo != null ? table.CdTableNo : "";
                            tableinfo.TableName = table.MjTableNo != null ? table.MjTableNo : "";
                            foreach (L30327_CustomerInfoData customer in table.Customer)
                            {
                                // CustomerInfo作成
                                // お客様カナ 姓・名 生成
                                dispNameKana = customer.KnOkyakuse;
                                dispNameKana = (!string.IsNullOrEmpty(dispNameKana)) ? dispNameKana + " " + customer.KnOkyakume : customer.KnOkyakume;
                                IC9L30327ResponseXmlData.CustomerInfo customerinfo = new IC9L30327ResponseXmlData.CustomerInfo();
                                customerinfo.CdNotifyVisit = customer.CdRtt != null ? customer.CdRtt : "";
                                customerinfo.CustomerId = customer.CdCstmr != null ? customer.CdCstmr : "";
                                customerinfo.TipNo = customer.NoRChip != null ? customer.NoRChip : "";
                                customerinfo.TipKbn = customer.KbRChip != null ? customer.KbRChip : "";
                                customerinfo.Kanamei = dispNameKana != null ? dispNameKana : "";
                                customerinfo.Kanjimei = customer.KjOkyaku != null ? customer.KjOkyaku : "";
                                customerinfo.ImageUrl = customer.ImageUrl != null ? System.IO.Path.Combine(strFacePath, customer.ImageUrl.Replace(@"\", "/")) : "";
                                customerinfo.RyuuiFlag = customer.RyuuiFlag != null ? customer.RyuuiFlag : "";
                                customerinfo.MousiFlag = customer.MousiFlag != null ? customer.MousiFlag : "";
                                customerinfo.InformationMarkFlag = customer.InformationMarkFlag;
                                customerinfo.LtcFlg = customer.LtcFlg;
                                tableinfo.CustomerInfo.Add(customerinfo);
                            }
                            arealist.TableListInfo.Add(tableinfo);
                        }
                        createRespDetail.AreaList.Add(arealist);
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

            // 販売店コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            //エリアコード
            string[] arrayAreaCode = xmlData.Detail.AreaCode.Split(',');
            for (int i = 0; i < arrayAreaCode.Length; i++)
            {
                WebServiceUtil.CheckItemValue(arrayAreaCode[i], ItemID.AreaCode, WebServiceUtil.ItemType.OPTIONAL, ItemSize.AreaCode, WebServiceUtil.ValueType.OTHER);
            }

            //// リスト取得開始位置
            //WebServiceUtil.CheckItemValue(xmlData.Detail.Index, ItemID.Index, WebServiceUtil.ItemType.OPTIONAL, ItemSize.Index, WebServiceUtil.ValueType.NUMERIC);

            ////要求数
            //WebServiceUtil.CheckItemValue(xmlData.Detail.Size, ItemID.Size, WebServiceUtil.ItemType.OPTIONAL, ItemSize.Size, WebServiceUtil.ValueType.NUMERIC);
        }

        /// <summary>
        /// インフォメーションマークフラグの取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <param name="ryuuiFlag"></param>
        /// <param name="mousiFlag"></param>
        /// <returns></returns>
        private string GetInformationMarkFlag(string cdKaisya, string cdTenpo, string cdRtt, string ryuuiFlag, string mousiFlag)
        {
            const string HIHYOUJI = "0";
            const string HYOUJI = "1";
            string result = HIHYOUJI;

            L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, this.ServiceContext.HanbaitenCd);

            // インフォメーションマークフラグの取得用パラメータのセット(利用している値のみセットする)
            var infMarkParam = new InformationMarkDisplayJudgeInfo()
            {
                Key = cdRtt,
                Ryuui = (ryuuiFlag == "1") ? ryuuiFlag : null,
                Memo = (mousiFlag == "1") ? mousiFlag : null
            };

            // インフォメーションマークフラグの取得
            var infMarkRet = l0ServiceContext.InformationMarkService.CheckInformationMarkDisplay(cdKaisya, cdTenpo, infMarkParam);
            if (infMarkRet != null && infMarkRet.Result == true)
            {
                result = HYOUJI;
            }

            return result;
        }

        #endregion

    }
}
