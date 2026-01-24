using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using static Lexus.Omotenashi.L0Biz.Models.StartupModel;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class StartupService : BaseService<L0ServiceContext, L0DbAccessContext>, IStartupService
    {

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public StartupService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="ret">処理結果クラスのリスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public StartupResponseXmlData CreateResponseXml(StartupResponseXmlData.RootDetail ret, DateTime rcvDate)
        {
            // Responseクラス生成
            StartupResponseXmlData response = new StartupResponseXmlData();

            // Headerクラスに値をセット
            StartupResponseXmlData.RootHead head = new StartupResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラスに値をセット
            StartupResponseXmlData.RootDetail detail = new StartupResponseXmlData.RootDetail();
            detail = ret;

            // Header,Detailにセットした値をResponseに反映
            response.Head = head;
            response.Detail = detail;

            return response;
        }
    }
}
