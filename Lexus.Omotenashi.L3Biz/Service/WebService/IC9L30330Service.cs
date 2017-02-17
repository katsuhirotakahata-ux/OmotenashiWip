using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.WebService;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30330Service _IC9L30330 = null;
        public IIC9L30330Service IC9L30330Service
        {
            get { return _IC9L30330 ?? (_IC9L30330 = new IC9L30330Service((L3ServiceContext)this)); }
        }
    }
    #endregion

    /// <summary>
    /// IC9L30330 近辺エリア顧客情報一覧取得
    /// </summary>
    public class IC9L30330Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30330Service
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30330";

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
            /// 店内エリアコード
            /// </summary>
            public static readonly string TenpoAreaCode = "004";
        }

        #endregion

        #region コンストラクタ
        public IC9L30330Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30330RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + PgConst.XmlItemSize.TransmissionDate,
                    WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode,
                    WebServiceUtil.ErrorTypeMessage.Necessary);
            }
            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 店内エリアコード
            WebServiceUtil.CheckItemValue(xmlData.Detail.AreaCode, ItemID.TenpoAreaCode,
                WebServiceUtil.ItemType.OPTIONAL, PgConst.XmlItemSize.TenpoAreaCode, WebServiceUtil.ValueType.OTHER);
        }

        /// <summary>
        /// AppleWatch向け店内顧客情報取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>顧客情報リスト</returns>
        public List<IC9L30330Model> GetCustomerInfoAppleWatch(CommonKey ck, string tAreaCd)
        {
            Log.Trace(ck.StopWatchStart("GetCustomerInfoAppleWatch", tAreaCd));

            // 店内顧客情報取得
            Log.Trace(ck.StopWatchProgress("SelectSQL-GetCustomerInfo"));
            List<IC9L30330_DTO> dtoList = DbContext.IC9L30330.GetCustomerInfo(ck.KaisyaCd, ck.TenpoCd, tAreaCd);

            // データをモデルクラスに詰め替える
            var modelList = new List<IC9L30330Model>();
            DbUtil.SetDTOListValueFromDTOList<IC9L30330Model, IC9L30330_DTO>(modelList, dtoList);

            Log.Trace(ck.StopWatchEnd());
            return modelList;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="list">駐車場空き情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30330ResponseXmlData CreateResponseXml(CommonKey ck, string retCode, string msg, List<IC9L30330Model> list, DateTime rcvDate)
        {
            Log.Trace(ck.StopWatchStart("GetCustomerInfoAppleWatch", retCode));

            // Responseクラス生成
            var createResponse = new IC9L30330ResponseXmlData();

            // Headerクラスに値をセット
            var createRespHead = new IC9L30330ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            var createRespDetail = new IC9L30330ResponseXmlData.RootDetail();

            // Commonクラス生成
            createRespDetail.Common = new IC9L30330ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            // AreaListクラス生成
            createRespDetail.AreaList = new List<IC9L30330ResponseXmlData.AreaList>();

            // データが存在する場合、中身のデータを抽出する
            if (list != null)
            {
                foreach (IC9L30330Model item in list)
                {
                    // データが存在しない場合、処理を中断する
                    if (item == null)
                    {
                        break;
                    }

                    // 要素数を取得
                    int count = createRespDetail.AreaList.Count;

                    // 顧客情報
                    var customerInfo = new List<IC9L30330ResponseXmlData.CustomerInfo>();
                    customerInfo.Add(new IC9L30330ResponseXmlData.CustomerInfo()
                    {
                        CdNotifyVisit = item.cdRtt,
                        CustomerId = item.cdCstmr,
                        Okyakusei = item.knOkyakuse != null ? item.knOkyakuse : "",
                        Okyakumei = item.knOkyakume != null ? item.knOkyakume : "",
                        ImageUrl = item.mjSskaoimg != null ? item.mjSskaoimg : "",
                        RyuuiFlag = item.fgRyuui != null ? item.fgRyuui : ""
                    });

                    // テーブル情報
                    var tableInfo = new IC9L30330ResponseXmlData.TableList()
                    {
                        TableNo = item.cdTableNo!=null ? item.cdTableNo : "",
                        CustomerInfo = customerInfo
                    };

                    // 入力データとデータ重複が無い場合、エリア情報を新規追加する
                    if (count == 0 ||
                        createRespDetail.AreaList[count - 1].AreaCode != item.cdPArea)
                    {
                        // 新規テーブルリスト
                        var tableList = new List<IC9L30330ResponseXmlData.TableList>();
                        tableList.Add(tableInfo);

                        // エリア情報
                        createRespDetail.AreaList.Add(new IC9L30330ResponseXmlData.AreaList()
                        {
                            AreaCode = item.cdPArea,
                            AreaName = item.mjTanamea,
                            TableList = tableList
                        });
                    }
                    // エリア情報が既に存在する場合、テーブル情報を追加する
                    else
                    {
                        createRespDetail.AreaList[count - 1].TableList.Add(tableInfo);
                    }
                }
            }

            // Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            Log.Trace(ck.StopWatchEnd());
            return createResponse;
        }
        #endregion
    }
}
