using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// IC9L09902_eケアウォーニング通知サービスのインタフェースクラス
    /// </summary>
    public interface IIC9L09902Service
    {
        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックし、AppleWatchへ通知する
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>処理結果クラスのリスト</returns>
        List<IC9L09902ResponseXmlData.RootResultInformation> CheckAndSendAppleWatch(IC9L09902RequestXmlData xmlData);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="ret">処理結果クラスのリスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L09902ResponseXmlData CreateResponseXml(List<IC9L09902ResponseXmlData.RootResultInformation> ret, DateTime rcvDate);
    }
}
