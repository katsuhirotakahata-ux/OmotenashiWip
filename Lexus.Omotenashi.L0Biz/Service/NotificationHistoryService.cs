using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Lexus.Omotenashi.Common.MVCUtil;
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
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public NotificationHistoryService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #region 変数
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
        /// 項目サイズ：送信日付
        /// </summary>
        private const int TRANSMISSION_DATE_SIZE = 19;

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
        #endregion

        /// <summary>
        /// 通知を保存します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="transDate">送信日時</param>
        /// <param name="tutiData">通知内容</param>
        /// <returns>通知のDetail</returns>
        public void CreateNotificationHistory(string kaisyaCd, string tenpoCd, string tutiCd, DateTime transDate, string tutiData)
        {
            // 通知情報を保存
            this.DbContext.NotificationHistory.CreateNotificationHistory(kaisyaCd, tenpoCd, tutiCd, transDate, tutiData);
        }

        /// <summary>
        /// 通知履歴を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="acquisitionDate">取得日付</param>
        /// <returns>通知履歴</returns>
        public List<TVWL020TDTO> GetNotificationHistory(string kaisyaCd, string tenpoCd, string tutiCd, DateTime acquisitionDate)
        {
            // 通知履歴を取得
            List<TVWL020TDTO> list = this.DbContext.NotificationHistory.GetNotificationHistory(kaisyaCd, tenpoCd, tutiCd, acquisitionDate);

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

            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, KAISYA_CD_CODE, WebServiceUtil.ItemType.MANDATORY, KAISYA_CD_SIZE, WebServiceUtil.ValueType.OTHER);
            if (xmlData.Detail.CdKaisya.Length != KAISYA_CD_SIZE)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Length + KAISYA_CD_CODE, WebServiceUtil.ErrorTypeMessage.Length);
            }

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, TENPO_CD_CODE, WebServiceUtil.ItemType.MANDATORY, TENPO_CD_SIZE, WebServiceUtil.ValueType.OTHER);
            if (xmlData.Detail.CdTenpo.Length != TENPO_CD_SIZE)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Length + TENPO_CD_CODE, WebServiceUtil.ErrorTypeMessage.Length);
            }

            // 取得日付
            WebServiceUtil.CheckItemValue(xmlData.Detail.AcquisitionDate, ACQUISITION_DATE_CODE, WebServiceUtil.ItemType.MANDATORY, ACQUISITION_DATE_SIZE, WebServiceUtil.ValueType.OTHER);
            try
            {
                DateTime.Parse(xmlData.Detail.AcquisitionDate);
            }
            catch
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Type + ACQUISITION_DATE_CODE, WebServiceUtil.ErrorTypeMessage.Type);
            }
        }
    }
}
