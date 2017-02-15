using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Interface.WebService
{
    /// <summary>
    /// 洗車待ち時間取得IFのサービスクラスのインターフェース
    /// </summary>
    public interface IIC9L30414Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="carWashWaitTime">洗車待ち時間</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30414ResponseXmlData CreateResponseXml(string retCode, string msg, int carWashWaitTime, DateTime rcvDate);
    }
}
