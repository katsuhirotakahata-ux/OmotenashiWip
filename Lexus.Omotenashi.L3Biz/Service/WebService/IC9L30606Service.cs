using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.WebService
{
    public class IC9L30606Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="dtoList">通知履歴</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30606ResponseXmlData CreateResponseXml(IC9L30606ResponseXmlData.Common creCommon, List<TVWL020TDTO> dtoList, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30606ResponseXmlData createResponse = new IC9L30606ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30606ResponseXmlData.RootHead createRespHead = new IC9L30606ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L30606ResponseXmlData.RootDetail createRespDetail = new IC9L30606ResponseXmlData.RootDetail()
            {
                Common = creCommon,
                ForwardingList = CreateForwardingList(dtoList)
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// ForwardingListクラス生成
        /// </summary>
        /// <param name="dtoList">通知履歴</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        private IC9L30606ResponseXmlData.ForwardingList CreateForwardingList(List<TVWL020TDTO> dtoList)
        {
            IC9L30606ResponseXmlData.ForwardingList infoList = new IC9L30606ResponseXmlData.ForwardingList();
            if (dtoList != null)
            {
                infoList.Count = dtoList.Count;
                infoList.ForwardingInfo = new List<IC9L30606ResponseXmlData.ForwardingInfo>();
                foreach (TVWL020TDTO dto in dtoList)
                {
                    XDocument reqXml = XDocument.Parse(dto.MjTuti);
                    string transmissionDate = WebServiceUtil.Track(reqXml, "Request", "Destination", "TransmissionDate").Value;
                    string tutiID = WebServiceUtil.Track(reqXml, "Request", "Destination", "TutiID").Value;
                    IEnumerable<XElement> nodeList = WebServiceUtil.TrackList(reqXml, "Request", "Parameters", "item");
                    infoList.ForwardingInfo.Add(new IC9L30606ResponseXmlData.ForwardingInfo(transmissionDate, tutiID, nodeList));
                }
            }
            return infoList;
        }
    }
}
