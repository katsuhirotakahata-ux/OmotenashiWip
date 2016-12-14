using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;    


namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IIC9L30327Service
    {
        /// <summary>
        /// エリア情報一覧取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaCd">エリアコード</param>
        /// <returns>エリア情報</returns>
        IC9L30327Model GetAreaVisitors(string kaisyaCd, string tenpoCd, string AreaCode, string Index, string Size, string TransmissionDate);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tAreaInfoData">顧客情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <param name="xmlData">リクエストXML情報</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30327ResponseXmlData CreateResponseXml(string retCode, string msg, IC9L30327Model tCustomerInfoData, DateTime rcvDate, IC9L30327RequestXmlData xmlData);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30327RequestXmlData xmlData);

    }
}
