using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Xml.Serialization;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Xml;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20144_来店目的取得IF
    /// </summary>
    class IC9L20144Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20144Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L20144Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 非公開関数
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
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "004";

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

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="resultList">終了結果リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20144ResponseXmlData CreateResponseXml(IC9L20144ResponseXmlData.Common creCommon, IC9L20144ResponseXmlData.VisitPurposeList resultList, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20144ResponseXmlData createResponse = new IC9L20144ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20144ResponseXmlData.RootHead createRespHead = new IC9L20144ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L20144ResponseXmlData.RootDetail createRespDetail = new IC9L20144ResponseXmlData.RootDetail()
            {
                Common = creCommon,
                VisitPurposeList = resultList
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckData(IC9L20144RequestXmlData xmlData)
        {
                if (xmlData.Head == null)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
                }

                if (xmlData.Detail == null)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
                }

                // 送信日付
                WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

                // 販売店コード
                WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

                // 会社コード
                WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

                // 店舗コード
                WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);
        }


        /// <summary>
        /// 来店目的取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="resultList">来店目的リスト</param>
        /// <returns></returns>
        public void GetMokutekiMasterInfo(string CdKaisya, string CdTenpo, ref IC9L20144ResponseXmlData.VisitPurposeList resultList)
        {

            // 来店目的取得
            DataTable dt = this.DbContext.IC9L20144Repository.GetMokutekiMasterInfo(CdKaisya, CdTenpo);

            List<IC9L20144ResponseXmlData.VisitPurpose> list = new List<IC9L20144ResponseXmlData.VisitPurpose>();
            foreach (DataRow dr in dt.Rows)
            {
                var ri = new IC9L20144ResponseXmlData.VisitPurpose()
                {
                    VisitPurposeCode = dr["CD_MOKUTEKI"].ToString(),
                    VisitPurposeClass = dr["KB_MOKUTEKI"].ToString(),
                    VisitPurposeName = dr["MJ_MOKUTEKI"].ToString()
                };
                list.Add(ri);
            }
            resultList.VisitPurpose = list;
        }

        #endregion
    }
}
