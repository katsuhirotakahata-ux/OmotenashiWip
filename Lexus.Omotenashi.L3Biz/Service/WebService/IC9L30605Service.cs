using System;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.WebService;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30605Service _IC9L30605 = null;
        public IIC9L30605Service IC9L30605Service
        {
            get { return _IC9L30605 ?? (_IC9L30605 = new IC9L30605Service((L3ServiceContext)this)); }
        }
    }
    #endregion

    public class IC9L30605Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30605Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30605";
        #endregion

        #region コンストラクタ
        public IC9L30605Service(L3ServiceContext context)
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
        public void CheckXmlData(IC9L30605RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + PgConst.XmlItemSize.TransmissionDate,
                    WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, PgConst.XmlItemID.TransmissionDate,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + PgConst.XmlItemID.KaisyaCode,
                    WebServiceUtil.ErrorTypeMessage.Necessary);
            }
            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, PgConst.XmlItemID.KaisyaCode,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, PgConst.XmlItemID.TenpoCode,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 回送応対区分
            WebServiceUtil.CheckItemValue(xmlData.Detail.KbnOperation, PgConst.XmlItemID.OperationKbn,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.OperationKbn, WebServiceUtil.ValueType.OTHER);

            // 車両ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.KbnOperation, PgConst.XmlItemID.VehicleCode,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.VehicleCode, WebServiceUtil.ValueType.OTHER);

            // 来店通知ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdNotifyVisit, PgConst.XmlItemID.NotifyVisitCode, 
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.NotifyVisitCode, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

            // 回送応対社員コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdStaff, PgConst.XmlItemID.WelcomeStaffCode, 
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.WelcomeStaffCode, WebServiceUtil.ValueType.OTHER);

        }

        /// <summary>
        /// 回送応対登録API実行
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclId">車両ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="opeKb">回送応対区分</param>
        /// <param name="syainCd">回送応対社員コード</param>
        /// <returns></returns>
        public int SetKaisoAnswer(string kaisyaCd, string tenpoCd, string vclId, string rttCd, string opeKb, string syainCd)
        {
            var vcl = decimal.Parse(vclId);
            var rtt = decimal.Parse(rttCd);
            // 共通キークラス
            var ck = new CommonKey
            {
                KaisyaCd = kaisyaCd,
                TenpoCd = tenpoCd
            };

            // 回送応対クラス
            var arg = new KaisoAnswerInfo
            {
                vclId = vcl,
                rttCd = rtt,
                operationKb = opeKb,
                syainCd = syainCd
            };

            // 回送応対登録API実行
            int ret = ServiceContext.kaiso.SetKaisoAnswer(ck, arg);
            if (ret == ReturnCode.SUCCESS)
            {
                // Push通知
                ServiceContext.L3PushNotify.SendNotifyKaisoAnswerWatch(FUNC_ID, ck, vcl, syainCd);
            }
            return ret;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30605ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            // Responseクラス生成
            var createResponse = new IC9L30605ResponseXmlData();

            // Headerクラスに値をセット
            var createRespHead = new IC9L30605ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            var createRespDetail = new IC9L30605ResponseXmlData.RootDetail()
            {
                ResultCode = retCode,
                Message = msg,
            };

            // Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }
        #endregion
    }
}
