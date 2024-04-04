using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;


namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// 作業通知別ウォッチ表示選択状態取得サービスインターフェイス
    /// </summary>
    public interface IIC9L30331Service
    {
        /// <summary>
        /// 作業通知別ウォッチ表示選択状態取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        List<IC9L30331WorkNotificationWatchDisplaySelectionData> GetWorkNotificationWatchDisplaySelectionList(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="dataList">作業通知別ウォッチ表示選択状態リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30331ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L30331WorkNotificationWatchDisplaySelectionData> dataList, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30331RequestXmlData xmlData);

    }
}
