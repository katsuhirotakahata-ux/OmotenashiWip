using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30326AreaInfoData

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IIC9L30907Service
    {
        /// <summary>
        /// 洗車情報一覧取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        List<IC9L30907CarWashInfoData> GetTCarWashInfo(string kaisyaCd, string tenpoCd, string syainCd);

        /// <summary>
        /// 拭き上げ情報一覧取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        List<IC9L30907WipeUpInfoData> GetTWipeUpInfo(string kaisyaCd, string tenpoCd, string syainCd);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tAreaInfoData">エリア情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30907ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L30907CarWashInfoData> tCarWashInfoData, List<IC9L30907WipeUpInfoData> tWipeUpInfoData, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30907RequestXmlData xmlData);
    }
}
