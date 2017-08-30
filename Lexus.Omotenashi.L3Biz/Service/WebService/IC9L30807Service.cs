using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.WebService
{
    public class IC9L30807Service
    {
        #region 非公開定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string PROGRAM_ID = "IC9L30807";

        /// <summary>
        /// タグ名
        /// </summary>
        private const string INFO_NAME = "Work";
        #endregion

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
                L0ServiceContext l0 = new L0ServiceContext(PROGRAM_ID);
                infoList.WorkInfo = l0.NotificationHistoryService.CreateInfoList(PROGRAM_ID, INFO_NAME, list);
            }
            return infoList;
        }
    }
}
