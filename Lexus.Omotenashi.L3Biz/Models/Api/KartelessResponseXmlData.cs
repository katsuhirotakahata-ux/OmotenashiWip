using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L3Biz.Models.Api
{
    /// <summary>
    /// カルテレス連携の応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [XmlRoot("string", Namespace = "http://tempuri.org/")]
    public class KartelessResponseXmlData
    {
        /// <summary>
        /// stringタグの中身
        /// </summary>
        /// <remarks></remarks>
        [XmlText]
        public string content{get;set;}
    }
}
