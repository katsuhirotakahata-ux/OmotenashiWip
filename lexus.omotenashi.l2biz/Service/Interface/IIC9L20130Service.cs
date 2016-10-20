using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    public interface IIC9L20130Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L20130ResponseXmlData CreateResponseXml(List<string[]> ret, string msg, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>実行結果</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        List<string[]> CheckAndSaveData(IC9L20130RequestXmlData xmlData);

        /// <summary>
        /// 顔認証情報を作成する
        /// </summary>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="transTime">顔通知日時</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <returns>顔認証情報</returns>
        TVWL213TDTO CreateTVWL213TDTO(int kaotutiCd, string kaisyaCd, string tenpoCd, DateTime transTime, int kaoTourokuId, string kaoImageSPath, string kaoImageLPath);
    }
}
