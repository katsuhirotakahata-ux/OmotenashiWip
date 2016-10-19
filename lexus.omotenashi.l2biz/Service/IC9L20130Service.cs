using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2Biz.Util;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20130_顔認識受信IF
    /// </summary>
    class IC9L20130Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20130Service
    {
        #region コンストラクタ

        public IC9L20130Service(L2ServiceContext serviceContext)
            : base(serviceContext)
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
            /// 送信日時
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
            /// 顔画像(S)パス
            /// </summary>
            public static readonly string MjKaoImageSPath = "005";

            /// <summary>
            /// 顔画像(L)パス
            /// </summary>
            public static readonly string MjKaoImageLPath = "006";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日時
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
            /// 顔画像(S)パス
            /// </summary>
            public static readonly int MjKaoImageSPath = 256;

            /// <summary>
            /// 顔画像(L)パス
            /// </summary>
            public static readonly int MjKaoImageLPath = 256;
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        /*public IC9L20130RequestXmlData CreateRequestXml(string paraXml)
        {
            // Responseクラス生成
            IC9L20130RequestXmlData createRequest = new IC9L20130RequestXmlData();

            XDocument reqXml = XDocument.Parse(paraXml);
            IC9L20130RequestXmlData.RootDetail createReqHead = new IC9L20130RequestXmlData.RootHead()
            {
                TransmissionDate = reqXml.Elemen
            };

            // Headerクラスに値をセット
            IC9L20130ResponseXmlData.RootHead createRespHead = new IC9L20130ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラスに値をセット
            IC9L20130ResponseXmlData.RootDetail createRespDetail = new IC9L20130ResponseXmlData.RootDetail();
            createRespDetail.ResultInfomationList = new List<IC9L20130ResponseXmlData.ResultInformation>();
            createRespDetail.ResultInfomationList.Add(new IC9L20130ResponseXmlData.ResultInformation()
            {
                ResultCode = retCode,
                Message = msg
            });

            // Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            return createResponse;
        }*/

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20130ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20130ResponseXmlData createResponse = new IC9L20130ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20130ResponseXmlData.RootHead createRespHead = new IC9L20130ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラスに値をセット
            IC9L20130ResponseXmlData.RootDetail createRespDetail = new IC9L20130ResponseXmlData.RootDetail();
            createRespDetail.ResultInfomationList = new List<IC9L20130ResponseXmlData.ResultInformation>();
            createRespDetail.ResultInfomationList.Add(new IC9L20130ResponseXmlData.ResultInformation()
            {
                ResultCode = retCode,
                Message = msg
            });

            // Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            return createResponse;
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        /*public void CheckData()
        {
            // 送信日付
            WebServiceUtil.CheckItemValue(TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATE);

            // 会社コード
            WebServiceUtil.CheckItemValue(KaisyaCode, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(TenpoCode, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 顔登録ID
            WebServiceUtil.CheckItemValue(IdKaoTouroku, ItemID.IdKaoTouroku, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdKaoTouroku, WebServiceUtil.ValueType.NUMERIC);

            // 顔画像(S)パス
            WebServiceUtil.CheckItemValue(MjKaoImageSPath, ItemID.MjKaoImageSPath, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageSPath, WebServiceUtil.ValueType.OTHER);

            // 顔画像(L)パス
            WebServiceUtil.CheckItemValue(MjKaoImageLPath, ItemID.MjKaoImageLPath, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageLPath, WebServiceUtil.ValueType.OTHER);
        }*/

        #endregion
    }
}
