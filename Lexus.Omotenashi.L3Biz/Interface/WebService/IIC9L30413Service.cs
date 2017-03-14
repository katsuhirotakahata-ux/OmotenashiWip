using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Interface.WebService
{
    public interface IIC9L30413Service
    {
        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30413RequestXmlData xmlData);

        /// <summary>
        /// エリア空き情報取得APIの実行
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<ParkingAreaModel.ParkingInfo> GetParkingAreaInfo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="list">駐車場空き情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30413ResponseXmlData CreateResponseXml(string retCode, string msg, List<ParkingAreaModel.ParkingInfo> list, DateTime rcvDate);
    }
}
