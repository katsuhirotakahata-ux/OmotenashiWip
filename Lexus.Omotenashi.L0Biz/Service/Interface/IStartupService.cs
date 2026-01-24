
using System;
using static Lexus.Omotenashi.L0Biz.Models.StartupModel;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IStartupService
    {

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="ret">処理結果クラスのリスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        StartupResponseXmlData CreateResponseXml(StartupResponseXmlData.RootDetail ret, DateTime rcvDate);
    }
}
