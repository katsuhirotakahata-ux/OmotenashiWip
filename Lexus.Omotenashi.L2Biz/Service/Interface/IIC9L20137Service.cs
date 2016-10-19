using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// IC9L20137_顔認証登録結果受信IFのインターフェイス
    /// </summary>
    public interface IIC9L20137Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="resultList">終了結果リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L20137ResponseXmlData CreateResponseXml(List<IC9L20137ResponseXmlData.ResultInformation> resultList, DateTime rcvDate);
    }
}
