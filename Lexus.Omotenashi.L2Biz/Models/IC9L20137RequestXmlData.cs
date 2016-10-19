using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Lexus.Omotenashi.L2Biz.Util;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// IC9L20137_顔認証登録結果受信IFの要求XMLをチェックし、有効な値を抽出して保持するデータクラス。
    /// </summary>
    public class IC9L20137RequestXmlData
    {
        #region 公開プロパティ

        /// <summary>
        /// 送信日付
        /// </summary>
        public string TransmissionDate { get; private set; }

        /// <summary>
        /// LIST<
        /// 会社コード
        /// 店舗コード
        /// 顔登録ID
        /// 顧客ID
        /// 終了コード>
        /// </summary>
        public List<KaoTourokuResultInformation> KaoTourokuResultInformationList { get; private set; }

        /// <summary>
        /// エラー発生判定フラグ
        /// </summary>
        public bool IsHasError { get; private set; }

        /// <summary>
        /// 処理結果リスト
        /// </summary>
        public List<IC9L20137ResponseXmlData.ResultInformation> ResultList { get; private set; }

        #endregion
        
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// XMLオブジェクトを受け取り、値のチェック・抽出を行い、プロパティに保持する。
        /// </summary>
        public IC9L20137RequestXmlData(XDocument xmlDocument)
        {
            LoadData(xmlDocument);
            CheckData();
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
            /// 顔登録ID
            /// </summary>
            public static readonly string IdKaoTouroku = "004";

            /// <summary>
            /// 顧客ID
            /// </summary>
            public static readonly string IdCustomer = "005";

            /// <summary>
            /// 終了コード
            /// </summary>
            public static readonly string ResultCode = "006";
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
            /// 顔登録ID
            /// </summary>
            public static readonly int IdKaoTouroku = 10;

            /// <summary>
            /// 顧客ID
            /// </summary>
            public static readonly int IdCustomer = 10;

            /// <summary>
            /// 終了コード
            /// </summary>
            public static readonly int ResultCode = 4;
        }
        #endregion

        #region 非公開関数

        /// <summary>
        /// XMLオブジェクトからプロパティに値を設定する。
        /// </summary>
        /// <param name="dataXml">XMLオブジェクト</param>
        private void LoadData(XDocument dataXml)
        {
            // Headノードの値設定
            XElement headNode = WebServiceUtil.Track(dataXml, "Request", "Head");
            TransmissionDate = WebServiceUtil.Value(WebServiceUtil.Track(headNode, "TransmissionDate"));

            // Detailノードの値設定
            XElement detailNode = WebServiceUtil.Track(dataXml, "Request", "Detail");

            //KaoTourokuResultInformationListノードの値設定
            XElement listNode = WebServiceUtil.Track(detailNode, "KaoTourokuResultInformationList");
            if (listNode == null)
            {
                throw new L2WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            //KaoTourokuResultInformation複数ノード取得
            var list = WebServiceUtil.TrackList(listNode, "KaoTourokuResultInformation");
            if (list == null || list.Count() == 0)
            {
                throw new L2WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            KaoTourokuResultInformationList = new List<KaoTourokuResultInformation>();
            foreach (var item in list)
            {
                KaoTourokuResultInformationList.Add(new KaoTourokuResultInformation()
                {
                    CdKaisya = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdKaisya")),
                    CdTenpo = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdTenpo")),
                    IdCustomer = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "IdCustomer")),
                    IdKaoTouroku = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "IdKaoTouroku")),
                    ResultCode = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "ResultCode"))
                });
            }
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        private void CheckData()
        {
            IsHasError = false;
            ResultList = new List<IC9L20137ResponseXmlData.ResultInformation>();
            try
            {
                // 送信日付
                WebServiceUtil.CheckItemValue(TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);
            }
            catch (L2WebServiceException wex)
            {
                IsHasError = true;
                ResultList.Add(new IC9L20137ResponseXmlData.ResultInformation()
                {
                    ResultCode = wex.ResultCode,
                    Message = wex.Message
                });
                return;
            }

            foreach (var item in KaoTourokuResultInformationList)
            {
                var result = new IC9L20137ResponseXmlData.ResultInformation()
                    {
                        ResultCode = WebServiceUtil.Succeed,
                        Message = string.Empty
                    };

                try
                {
                    // 会社コード
                    WebServiceUtil.CheckItemValue(item.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

                    // 店舗コード
                    WebServiceUtil.CheckItemValue(item.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

                    // 顔登録ID
                    WebServiceUtil.CheckItemValue(item.IdKaoTouroku, ItemID.IdKaoTouroku, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdKaoTouroku, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

                    // 顧客ID
                    WebServiceUtil.CheckItemValue(item.IdCustomer, ItemID.IdCustomer, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdCustomer, WebServiceUtil.ValueType.OTHER);

                    // 終了コード
                    WebServiceUtil.CheckItemValue(item.ResultCode, ItemID.ResultCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.ResultCode, WebServiceUtil.ValueType.OTHER);
                }
                catch (L2WebServiceException wex)
                {
                    IsHasError = true;
                    result.ResultCode = wex.ResultCode;
                    result.Message = wex.Message;
                    //continue;
                }
                finally {
                    ResultList.Add(result);
                }
            }
        }

        #endregion
    }

    /// <summary>
    /// 顔認証システム情報
    /// </summary>
    public class KaoTourokuResultInformation
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }
        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }
        /// <summary>
        /// 顔登録ID
        /// </summary>
        public string IdKaoTouroku { get; set; }
        /// <summary>
        /// 顧客ID
        /// </summary>
        public string IdCustomer { get; set; }
        /// <summary>
        /// 終了コード
        /// </summary>
        public string ResultCode { get; set; }
    }
}
