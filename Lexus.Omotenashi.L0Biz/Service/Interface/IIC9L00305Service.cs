using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 工程別ウォッチ表示選択状態登録サービスインターフェイス
    /// </summary>
    public interface IIC9L00305Service
    {
        /// <summary>
        /// 工程別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">データリスト</param>
        void RegisterProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<IC9L00305RequestXmlData.ProcessWatchDisplaySelection> dataList);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L00305ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L00305RequestXmlData xmlData);

    }
}
