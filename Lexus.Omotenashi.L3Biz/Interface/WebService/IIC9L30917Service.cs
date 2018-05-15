using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IIC9L30917Service
    {
        /// <summary>
        /// 洗車実績登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="washKbn">洗車作業区分</param>
        /// <param name="washWorkKbn">洗車実績区分</param>
        /// <param name="rikushCd">登録NO陸支コード</param>
        /// <param name="syasyuKbn">登録NO車種区分</param>
        /// <param name="gyotaiCd">登録NO業態コード</param>
        /// <param name="seiriNo">登録NO整理番号</param>
        /// <param name="rfidTag">RFIDタグ情報</param>
        /// <returns></returns>
        int WashWorkRegist(string kaisyaCd, string tenpoCd, string washKbn, string washWorkKbn, 
                           string rikushCd, string syasyuKbn, string gyotaiCd, string seiriNo, string rfidTag);
    
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30917ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30917RequestXmlData xmlData);

    }
}
