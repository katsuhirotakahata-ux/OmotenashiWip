using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.WebService
{
    public class IC9L30804Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="dtoList">通知履歴</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30804ResponseXmlData CreateResponseXml(IC9L30804ResponseXmlData.Common creCommon, List<string> list, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30804ResponseXmlData createResponse = new IC9L30804ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30804ResponseXmlData.RootHead createRespHead = new IC9L30804ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L30804ResponseXmlData.RootDetail createRespDetail = new IC9L30804ResponseXmlData.RootDetail()
            {
                Common = creCommon,
                SendOffList = CreateForwardingList(list)
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// SendOffListクラス生成
        /// </summary>
        /// <param name="dtoList">通知履歴</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        private IC9L30804ResponseXmlData.SendOffList CreateForwardingList(List<string> list)
        {
            IC9L30804ResponseXmlData.SendOffList infoList = new IC9L30804ResponseXmlData.SendOffList();
            if (list != null)
            {
                infoList.Count = list.Count;
                infoList.SendOffInfo = new List<IC9L30804ResponseXmlData.SendOffInfo>();
                foreach (string tutiXml in list)
                {
                    XDocument reqXml = XDocument.Parse(tutiXml);
                    string transmissionDate = WebServiceUtil.Track(reqXml, "Request", "Destination", "TransmissionDate").Value;
                    string tutiID = WebServiceUtil.Track(reqXml, "Request", "Destination", "TutiID").Value;
                    IEnumerable<XElement> nodeList = WebServiceUtil.TrackList(reqXml, "Request", "Parameters", "item");
                    infoList.SendOffInfo.Add(new IC9L30804ResponseXmlData.SendOffInfo(transmissionDate, tutiID, nodeList));
                }
            }
            return infoList;
        }
    }
}
