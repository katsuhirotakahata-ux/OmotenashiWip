using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service
{
    public class IC9L20201Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="list">通知履歴</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20201ResponseXmlData CreateResponseXml(IC9L20201ResponseXmlData.Common creCommon, List<string> list, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20201ResponseXmlData createResponse = new IC9L20201ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20201ResponseXmlData.RootHead createRespHead = new IC9L20201ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L20201ResponseXmlData.RootDetail createRespDetail = new IC9L20201ResponseXmlData.RootDetail()
            {
                Common = creCommon,
                WelcomeInfoList = CreateWelcomeInfoList(list)
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// WelcomeInfoListクラス生成
        /// </summary>
        /// <param name="list">通知履歴</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        private IC9L20201ResponseXmlData.WelcomeInfoList CreateWelcomeInfoList(List<string> list)
        {
            IC9L20201ResponseXmlData.WelcomeInfoList infoList = new IC9L20201ResponseXmlData.WelcomeInfoList();
            if (list != null)
            {
                infoList.Count = list.Count;
                infoList.WelcomeInfo = new List<IC9L20201ResponseXmlData.WelcomeInfo>();
                foreach (string tutiXml in list)
                {
                    XDocument reqXml = XDocument.Parse(tutiXml);
                    string transmissionDate = WebServiceUtil.Track(reqXml, "Request", "Destination", "TransmissionDate").Value;
                    string tutiID = WebServiceUtil.Track(reqXml, "Request", "Destination", "TutiID").Value;
                    IEnumerable<XElement> nodeList = WebServiceUtil.TrackList(reqXml, "Request", "Parameters", "item");
                    infoList.WelcomeInfo.Add(new IC9L20201ResponseXmlData.WelcomeInfo(transmissionDate, tutiID, nodeList));
                }
            }
            return infoList;
        }
    }
}
