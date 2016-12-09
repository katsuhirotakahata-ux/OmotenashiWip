using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30326AreaInfoData


namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IIC9L30329Service
    {
        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        IC9L30329CustomerInfoData GetCustomerInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tAreaInfoData">エリア情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30329ResponseXmlData CreateResponseXml(string retCode, string msg, IC9L30329CustomerInfoData customerInfo, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30329RequestXmlData xmlData);
    }
}
