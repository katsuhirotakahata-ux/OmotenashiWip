using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.WebService
{
    public interface IIC9L30330Service
    {
        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30330RequestXmlData xmlData);

        /// <summary>
        /// AppleWatch向け店内顧客情報取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>顧客情報リスト</returns>
        List<IC9L30330Model> GetCustomerInfoAppleWatch(CommonKey ck, string tAreaCd);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="list">顧客情報リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30330ResponseXmlData CreateResponseXml(CommonKey ck, string retCode, string msg, List<IC9L30330Model> list, DateTime rcvDate);
    }
}
