using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 設定取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response",Namespace = "http://tempuri.org/WatchSettingResponse.xsd")]
    public class IC9L00306ResponseXmlData
    {
        /// <summary>
        /// HEADタグ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head { get; set; }
        
        /// <summary>
        /// DETAILタグ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        public RootDetail Detail { get; set; }

        /// <summary>
        /// Headタグ用クラス
        /// </summary>
        public class RootHead
        {
            /// <summary>
            /// ReceivedDateタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            public string ReceivedDate { get; set; }

            /// <summary>
            /// TransmissionDateタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public string TransmissionDate { get; set; }
        }


        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        public class RootDetail
        {
            /// <summary>
            /// Commonタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public DetailCommon Common { get; set; }

            /// <summary>
            /// SettingInfoタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SettingInfo", IsNullable = false)]
            public SettingInfo SettingInfo { get; set; }
        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        public class DetailCommon
        { 
            #region プロパティ
            /// <summary>
            /// ResultCodeタグ用
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            public string ResultCode { get; set; }

            /// <summary>
            /// Messageタグ用
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
            public string Message { get; set; }
            #endregion
        }

        /// <summary>
        /// SettingInfoタグ用クラス
        /// </summary>
        public class SettingInfo
        {
            #region プロパティ
            /// <summary>
            /// WashFuncタグ用
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WashFunc", IsNullable = false)]
            public string WashFunc { get; set; }
            #endregion
        }
    }
}
