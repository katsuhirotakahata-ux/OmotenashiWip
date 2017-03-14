using System;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Interface.WebService
{
    /// <summary>
    /// 回送応対受信IF
    /// </summary>
    public interface IIC9L30605Service
    {
        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30605RequestXmlData xmlData);

        /// <summary>
        /// 回送応対登録API実行
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclId">車両ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="opeKb">回送応対区分</param>
        /// <param name="syainCd">回送応対社員コード</param>
        /// <returns>API実行結果</returns>
        int SetKaisoAnswer(string kaisyaCd, string tenpoCd, string vclId, string rttCd, string opeKb, string syainCd);

        /// <summary>
        /// 駐車エリア登録API実行
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclId">車両ID</param>
        /// <returns>API実行結果</returns>
        int SetParkingArea(string kaisyaCd, string tenpoCd, string vclId);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30605ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate);
    }
}
