using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// IC9L20136_顔認証紐付結果取得IFのインターフェイス
    /// </summary>
    public interface IIC9L20136Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="Common">終了結果</param>
        /// <param name="resultList">顔認証紐付結果リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L20136ResponseXmlData CreateResponseXml(IC9L20136ResponseXmlData.Common Common, IC9L20136ResponseXmlData.ResultLinkingKaoImageList resultList, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <param name="xmlData">受信XML</param>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckData(IC9L20136RequestXmlData xmlData);

        /// <summary>
        /// 顔認証紐付結果取得更新
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="KbGet">取得区分</param>
        /// <param name="resultList">顔認証紐付結果リスト</param>
        /// <returns></returns>
        void GetAndUpdateFaceLinkingInfo(string CdKaisya, string CdTenpo, string KbGet, ref IC9L20136ResponseXmlData.ResultLinkingKaoImageList resultList);
    }
}
