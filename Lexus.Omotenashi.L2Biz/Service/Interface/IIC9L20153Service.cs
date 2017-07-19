using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// IC9L20153_その他ご用命情報取得IFのインターフェイス
    /// </summary>
    public interface IIC9L20153Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="Common">終了結果</param>
        /// <param name="resultList">顔認証紐付結果リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L20153ResponseXmlData CreateResponseXml(IC9L20153ResponseXmlData.Common Common, IC9L20153ResponseXmlData.GoyomeiList resultList, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <param name="xmlData">受信XML</param>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckData(IC9L20153RequestXmlData xmlData);

        /// <summary>
        /// その他ご用命情報取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="resultList">来店目的リスト</param>
        /// <returns></returns>
        void GetGoyomeiMasterInfo(string CdKaisya, string CdTenpo, ref IC9L20153ResponseXmlData.GoyomeiList resultList);
    }
}
