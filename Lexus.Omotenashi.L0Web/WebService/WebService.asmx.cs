using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.Xml;

namespace Lexus.Omotenashi.L0Web.WebService
{
    /// <summary>
    /// WebService の概要の説明です
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class WebService : System.Web.Services.WebService
    {
        #region 定数
        /// <summary>
        /// 終了コード(正常終了)
        /// </summary>
        private const int NO_ERROR_CODE = 0;

        /// <summary>
        /// 終了コード(XML不正)
        /// </summary>
        private const int ILLEGAL_XML = -1;

        /// <summary>
        /// 終了コード(項目必須エラー)
        /// </summary>
        private const int FIELD_REQUIRED_ERROR = 1000;

        /// <summary>
        /// 終了コード(想定外エラー発生)
        /// </summary>
        private const int EXCEPTION_ERROR = 9999;


        private const string FIELD_KAISYA_CD_NAME = "KaisyaCD";
        private const int FIELD_KAISYA_CD_INDEX = 1;

        private const string FIELD_TENPO_CD_NAME = "TenpoCD";
        private const int FIELD_TENPO_CD_INDEX = 2;

        private const string FIELD_TUTI_CD_NAME = "TutiID";
        private const int FIELD_TUTI_CD_INDEX = 3;

        private const string FIELD_PARAMETERS_NAME = "Parameters";

        private const string FIELD_KEY_NAME = "key";

        private const string FIELD_VALUE_NAME = "value";


        #endregion


        #region メソッド

        [WebMethod]
        [ValidateInput(false)]
        public XmlDocument OC9L00301(string paraXml)
        {
            DateTime startDt = DateTime.Now;
            var resultCode = NO_ERROR_CODE;
            string responseMessage = null;

            try
            {
                string kaisyaCd;
                string tenpoCd;
                string tutiCd;
                Dictionary<string, string> parameters;
                resultCode = ParseOC9L00301Request(paraXml, out kaisyaCd, out tenpoCd, out tutiCd, out parameters);
                if (resultCode == NO_ERROR_CODE)
                {
                    var serviceContext = new L0ServiceContext("OC9L00301");
                    serviceContext.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, tutiCd, parameters);
                }
            }
            catch (Exception ex)
            {
                resultCode = EXCEPTION_ERROR;
                responseMessage = ex.Message;
            }

            return CreateOC9L00301Response(startDt, resultCode, responseMessage);
        }

        private int ParseOC9L00301Request(string paraXml, out string kaisyaCd, out string tenpoCd, out string tutiCd, out Dictionary<string, string> parameters)
        {
            kaisyaCd = null;
            tenpoCd = null;
            tutiCd = null;
            parameters = new Dictionary<string, string>();

            try
            {
                XmlDocument xml = new XmlDocument();
                xml.LoadXml(paraXml);

                kaisyaCd = GetXmlElementValue(xml, FIELD_KAISYA_CD_NAME);
                if (string.IsNullOrEmpty(kaisyaCd))
                {
                    return FIELD_REQUIRED_ERROR + FIELD_KAISYA_CD_INDEX;
                }

                tenpoCd = GetXmlElementValue(xml, FIELD_TENPO_CD_NAME);
                if (string.IsNullOrEmpty(tenpoCd))
                {
                    return FIELD_REQUIRED_ERROR + FIELD_TENPO_CD_INDEX;
                }

                tutiCd = GetXmlElementValue(xml, FIELD_TUTI_CD_NAME);
                if (string.IsNullOrEmpty(tutiCd))
                {
                    return FIELD_REQUIRED_ERROR + FIELD_TUTI_CD_INDEX;
                }
                
                var para = xml.GetElementsByTagName(FIELD_PARAMETERS_NAME);
                if (para != null && para.Count > 0)
                {
                    for (int i = 0; i < para[0].ChildNodes.Count; i++)
                    {
                        var item = para[0].ChildNodes[i];
                        string key = null;
                        string value = null;
                        for (int j = 0; j < item.ChildNodes.Count; j++)
                        {
                            var elem = item.ChildNodes[j];
                            switch (elem.Name)
                            {
                                case FIELD_KEY_NAME:
                                    key = elem.InnerText;
                                    break;

                                case FIELD_VALUE_NAME:
                                    value = elem.InnerText;
                                    break;
                            }
                        }
                        if (key != null && value != null)
                        {
                            parameters[key] = value;
                        }
                    }
                }
            }
            catch
            {
                return ILLEGAL_XML;
            }

            return NO_ERROR_CODE;
        }

        private string GetXmlElementValue(XmlDocument xml, string tagName)
        {
            var elements = xml.GetElementsByTagName(tagName);
            return elements.Count > 0 ? elements[0].InnerText : null;
        }

        private XmlDocument CreateOC9L00301Response(DateTime startDt, int resultCode, string message)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<Response>");
            sb.AppendLine("<Head>");
            sb.AppendFormat("<ReceivedDate>{0}</ReceivedDate>\r\n", startDt.ToString("yyyy/MM/dd HH:mm:ss"));
            sb.AppendFormat("<TransmissionDate>{0}</TransmissionDate>\r\n", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
            sb.AppendLine("</Head>");
            sb.AppendLine("<Detail>");
            sb.AppendFormat("<ResultCode>{0}</ResultCode>\r\n", resultCode);
            if (!string.IsNullOrEmpty(message))
            {
                sb.AppendFormat("<Message>{0}</Message>\r\n", message);
            }
            sb.AppendLine("</Detail>");
            sb.AppendLine("</Response>");

            XmlDocument xml = new XmlDocument();
            xml.LoadXml(sb.ToString());
            return xml;
        }

        #endregion
    }
}
