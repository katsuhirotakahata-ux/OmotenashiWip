using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    public interface IIC9L20136Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>XMLオブジェクト</returns>
        IC9L20136ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate);

        // TODO: DB設計が決まり次第、処理追加
    }
}
