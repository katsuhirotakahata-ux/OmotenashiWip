using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// ai21運用情報連携登録サービスのインターフェイスクラス
    /// </summary>
    public interface IIC9L09911Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="detail">Detailクラス</param>
        /// <param name="rcvDate">受信時間</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L09911ResponseXmlData CreateResponseXml(IC9L09911ResponseXmlData.RootDetail detail, DateTime rcvDate);
    }
}
