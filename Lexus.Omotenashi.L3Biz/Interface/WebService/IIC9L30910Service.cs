using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;


namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IIC9L30910Service
    {
        /// <summary>
        /// 洗車拭上作業予約
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleCd">車両ID</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="washWishedDt">洗車予約希望日時</param>
        /// <param name="washReservationKb">洗車予約区分</param>
        /// <returns></returns>
        string UpdateYoyakuCarWashWipeUp(string kaisyaCd, string tenpoCd, string vehicleCd, string notifyVisitCd, string washWishedDt, string washReservationKb);


        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <param name="washCompletionDate">洗車完了予定日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30910ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate, string washCompletionDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30910RequestXmlData xmlData);

    }
}
