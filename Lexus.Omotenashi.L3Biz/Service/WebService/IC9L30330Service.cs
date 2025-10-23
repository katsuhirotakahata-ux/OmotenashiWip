using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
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

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "005";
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
            // 販売店コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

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

            //AppleWatch用にPathを取得
            string strFacePath = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE_AW];

            // AreaListクラス生成
            createRespDetail.AreaList = new List<IC9L30330ResponseXmlData.AreaList>();

            var groupByList = list.GroupBy(m => new { AreaCode = m.cdPArea, AreaName = m.mjTanamea});
            foreach (var areaInfo in groupByList)
            {
                var groupByArea = areaInfo.GroupBy(t => t.cdTableNo);
                var area = new IC9L30330ResponseXmlData.AreaList();
                area.AreaCode = areaInfo.Key.AreaCode;
                area.AreaName = areaInfo.Key.AreaName;
                area.TableList = new List<IC9L30330ResponseXmlData.TableList>();
                foreach (var tableInfo in groupByArea)
                {
                    var tableList = new IC9L30330ResponseXmlData.TableList();
                    tableList.TableNo = tableInfo.Key ?? "";

                    var customerInfoList = new List<IC9L30330ResponseXmlData.CustomerInfo>();
                    string dispName = "";
                    foreach (var customer in tableInfo)
                    {
                        // お客様カナ 姓・名 生成
                        dispName = customer.knOkyakuse;
                        dispName = (!string.IsNullOrEmpty(dispName)) ? dispName + " " + customer.knOkyakume : customer.knOkyakume;

                        var customerInfo = new IC9L30330ResponseXmlData.CustomerInfo()
                        {
                            CdNotifyVisit = customer.cdRtt,
                            CustomerId = customer.cdCstmr,
                            TipNo = customer.NoRChip != null ? customer.NoRChip : "",
                            TipKbn = customer.KbRChip != null ? customer.KbRChip : "",
                            Kanamei = dispName != null ? dispName : "",
                            Kanjimei = customer.kjOkyaku != null ? customer.kjOkyaku : "",
                            ImageUrl = customer.mjSskaoimg != null ? System.IO.Path.Combine(strFacePath,  customer.mjSskaoimg.Replace(@"\", "/")) : "",
                            RyuuiFlag = customer.fgRyuui

                        };
                        customerInfoList.Add(customerInfo);                        
                    }
                    tableList.CustomerInfo = customerInfoList;
                    area.TableList.Add(tableList);
                }
                createRespDetail.AreaList.Add(area);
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
