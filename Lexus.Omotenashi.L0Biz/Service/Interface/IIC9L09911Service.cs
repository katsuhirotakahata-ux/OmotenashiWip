using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IIC9L09911Service
    {
        /// <summary>
        /// キャッシュの更新
        /// </summary>
        /// <param name="xmlData">リクエストXML</param>
//        void UpdateAi21OperationInfo(IC9L09911RequestXmlData xmlData);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L09911ResponseXmlData CreateResponseXml(IC9L09911ResponseXmlData.RootDetail detail, DateTime rcvDate);
    }
}
