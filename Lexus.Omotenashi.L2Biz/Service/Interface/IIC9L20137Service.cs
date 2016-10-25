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

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckData(IC9L20137RequestXmlData xmlData, ref List<IC9L20137ResponseXmlData.ResultInformation> ResultList);

        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="xmlData">xmlData</param>
        /// <param name="resultList">結果リスト</param>
        /// <returns></returns>
        void UpdateFaceCheckInfo(IC9L20137RequestXmlData xmlData, ref List<IC9L20137ResponseXmlData.ResultInformation> resultList);
    }
}
