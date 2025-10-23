using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class NotificationHistoryService : BaseService<L0ServiceContext, L0DbAccessContext>, INotificationHistoryService
    {
        /// <summary>
        /// 一意制約エラーのデフォルトリトライ回数
        /// </summary>
        private const int DEFAULT_RETRY_COUNT = 10;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public NotificationHistoryService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #region 定数
        /// <summary>
        /// 項目コード：送信日付
        /// </summary>
        private const string TRANSMISSION_DATE_CODE = "001";

        /// <summary>
        /// 項目コード：会社コード
        /// </summary>
        private const string KAISYA_CD_CODE = "002";

        /// <summary>
        /// 項目コード：店舗コード
        /// </summary>
        private const string TENPO_CD_CODE = "003";

        /// <summary>
        /// 項目コード：取得日付
        /// </summary>
        private const string ACQUISITION_DATE_CODE = "004";

        /// <summary>
        /// 項目コード：販売店コード
        /// </summary>
        private const string HANBAITEN_CD_CODE = "005";

        /// <summary>
        /// 項目サイズ：送信日付
        /// </summary>
        private const int TRANSMISSION_DATE_SIZE = 19;

        /// <summary>
        /// 項目サイズ：販売店コード
        /// </summary>
        private const int HANBAITEN_CD_SIZE = 5;

        /// <summary>
        /// 項目サイズ：会社コード
        /// </summary>
        private const int KAISYA_CD_SIZE = 2;

        /// <summary>
        /// 項目サイズ：店舗コード
        /// </summary>
        private const int TENPO_CD_SIZE = 3;

        /// <summary>
        /// 項目サイズ：取得日付
        /// </summary>
        private const int ACQUISITION_DATE_SIZE = 10;

        /// <summary>
        /// XMLのURL
        /// </summary>
        private const string XML_URL = "http://tempuri.org/{0}Response.xsd";

        /// <summary>
        /// XMLのタグ名
        /// </summary>
        private const string XML_TAG = "{0}Info";
        #endregion

        /// <summary>
        /// 通知を保存します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="transDate">送信日時</param>
        /// <param name="tutiData">通知内容</param>
        public void CreateNotificationHistory(string kaisyaCd, string tenpoCd, string tutiCd, DateTime transDate, string tutiData)
        {
            int retryCount;

            SettingMasterModel sm = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0020");
            if (sm != null)
            {
                try
                {
                    retryCount = Convert.ToInt32(sm.SettingValue);
                }
                catch (Exception)
                {
                    retryCount = DEFAULT_RETRY_COUNT;
                }
            }
            else
            {
                retryCount = DEFAULT_RETRY_COUNT;
            }

            Log.Trace(string.Format("Get. retryCount:{0}", retryCount));

            // 通知情報を保存
            this.DbContext.NotificationHistory.CreateNotificationHistory(kaisyaCd, tenpoCd, tutiCd, transDate, tutiData, retryCount);
        }

        /// <summary>
        /// 通知履歴を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCdList">通知IDリスト</param>
        /// <param name="acquisitionDate">取得日付</param>
        /// <returns>通知履歴</returns>
        public List<string> GetNotificationHistory(string kaisyaCd, string tenpoCd, List<string> tutiCdList, DateTime acquisitionDate)
        {
            // 通知履歴を取得
            List<TVWL020TDTO> dtoList = this.DbContext.NotificationHistory.GetNotificationHistory(kaisyaCd, tenpoCd, tutiCdList, acquisitionDate);
            List<string> list = new List<string>();

            // 通知内容のみを取り出す
            foreach (TVWL020TDTO dto in dtoList)
            {
                list.Add(dto.MjTuti);
            }

            return list;
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckData(NotificationHistoryRequestXmlData xmlData)
        {
            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, TRANSMISSION_DATE_CODE, WebServiceUtil.ItemType.MANDATORY, TRANSMISSION_DATE_SIZE, WebServiceUtil.ValueType.DATETIME);

            // 販売店コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, HANBAITEN_CD_CODE, WebServiceUtil.ItemType.MANDATORY, HANBAITEN_CD_SIZE, WebServiceUtil.ValueType.OTHER);

            // 会社コード
            CheckCode(xmlData.Detail.CdKaisya, KAISYA_CD_CODE, KAISYA_CD_SIZE);

            // 店舗コード
            CheckCode(xmlData.Detail.CdTenpo, TENPO_CD_CODE, TENPO_CD_SIZE);

            // 取得日付
            CheckDate(xmlData.Detail.AcquisitionDate, ACQUISITION_DATE_CODE, ACQUISITION_DATE_SIZE);
        }

        /// <summary>
        /// 会社コード、店舗コード等の値をチェックする。
        /// </summary>
        /// <param name="item">チェックする値</param>
        /// <param name="itemCode">項目コード</param>
        /// <param name="itemSize">項目サイズ</param>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        private void CheckCode(string item, string itemCode, int itemSize)
        {
            WebServiceUtil.CheckItemValue(item, itemCode, WebServiceUtil.ItemType.MANDATORY, itemSize, WebServiceUtil.ValueType.OTHER);
            if (item.Length != itemSize)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Length + itemCode, WebServiceUtil.ErrorTypeMessage.Length);
            }
        }

        /// <summary>
        /// 年月日(yyyy/MM/dd)の値をチェックする。
        /// </summary>
        /// <param name="item">チェックする値</param>
        /// <param name="itemCode">項目コード</param>
        /// <param name="itemSize">項目サイズ</param>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        private void CheckDate(string item, string itemCode, int itemSize)
        {
            WebServiceUtil.CheckItemValue(item, itemCode, WebServiceUtil.ItemType.MANDATORY, itemSize, WebServiceUtil.ValueType.OTHER);
            try
            {
                DateTime.Parse(item);
            }
            catch
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Type + itemCode, WebServiceUtil.ErrorTypeMessage.Type);
            }
        }

        /// <summary>
        /// XML形式の通知履歴リストを作成する
        /// </summary>
        /// <param name="programId">機能ID</param>
        /// <param name="infoName">タグ名</param>
        /// <param name="list">通知履歴リスト</param>
        /// <returns>XML形式の通知履歴リスト</returns>
        public List<XElement> CreateInfoList(string programId, string infoName, List<string> list)
        {
            XNamespace xmlns = string.Format(XML_URL, programId);
            string xmlTag = string.Format(XML_TAG, infoName);
            List<XElement> infoList = new List<XElement>();

            // 通知履歴リストある時のみ処理を行う
            if (list != null)
            {
                // DBから取得した通知履歴をXML形式の通知履歴に変換する
                foreach (string tutiXml in list)
                {
                    XElement info = new XElement(xmlns + xmlTag);
                    XDocument reqXml = XDocument.Parse(tutiXml);

                    // TransmissionDateを取得
                    string transmissionDate = WebServiceUtil.Track(reqXml, "Request", "Destination", "TransmissionDate").Value;
                    info.Add(new XElement(xmlns + "TransmissionDate", transmissionDate));

                    // TutiIDを取得
                    string tutiID = WebServiceUtil.Track(reqXml, "Request", "Destination", "TutiID").Value;
                    info.Add(new XElement(xmlns + "TutiID", tutiID));

                    // 通知情報を取得
                    IEnumerable<XElement> nodeList = WebServiceUtil.TrackList(reqXml, "Request", "Parameters", "item");
                    foreach (XElement node in nodeList)
                    {
                        // タグ名を取得
                        string key = WebServiceUtil.Track(node, "key").Value;
                        // 値を取得
                        string value = WebServiceUtil.Track(node, "value").Value;
                        info.Add(new XElement(xmlns + key, value));
                    }
                    infoList.Add(info);
                }
            }
            return infoList;
        }
    }
}
