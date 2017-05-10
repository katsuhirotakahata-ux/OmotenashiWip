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
    public class IC9L30807Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="dtoList">通知履歴</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30807ResponseXmlData CreateResponseXml(IC9L30807ResponseXmlData.Common creCommon, List<string> list, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30807ResponseXmlData createResponse = new IC9L30807ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30807ResponseXmlData.RootHead createRespHead = new IC9L30807ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L30807ResponseXmlData.RootDetail createRespDetail = new IC9L30807ResponseXmlData.RootDetail()
            {
                Common = creCommon,
                WorkList = CreateForwardingList(list)
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// WorkListクラス生成
        /// </summary>
        /// <param name="list">通知履歴</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        private IC9L30807ResponseXmlData.WorkList CreateForwardingList(List<string> list)
        {
            IC9L30807ResponseXmlData.WorkList infoList = new IC9L30807ResponseXmlData.WorkList();
            if (list != null)
            {
                infoList.Count = list.Count;
                infoList.WorkInfo = new List<IC9L30807ResponseXmlData.WorkInfo>();
                foreach (string tutiXml in list)
                {
                    XDocument reqXml = XDocument.Parse(tutiXml);
                    string transmissionDate = WebServiceUtil.Track(reqXml, "Request", "Destination", "TransmissionDate").Value;
                    string tutiID = WebServiceUtil.Track(reqXml, "Request", "Destination", "TutiID").Value;
                    IEnumerable<XElement> nodeList = WebServiceUtil.TrackList(reqXml, "Request", "Parameters", "item");
                    infoList.WorkInfo.Add(new IC9L30807ResponseXmlData.WorkInfo(transmissionDate, tutiID, nodeList));
                }
            }
            return infoList;
        }
    }
}
