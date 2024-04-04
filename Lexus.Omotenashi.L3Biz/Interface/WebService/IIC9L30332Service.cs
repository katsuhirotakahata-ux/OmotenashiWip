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
    /// 作業通知別ウォッチ表示選択状態登録サービスインターフェイス
    /// </summary>
    public interface IIC9L30332Service
    {
        /// <summary>
        /// 作業通知別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">データリスト</param>
        void RegisterWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<IC9L30332RequestXmlData.WorkNotificationWatchDisplaySelection> dataList);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30332ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30332RequestXmlData xmlData);

    }
}
