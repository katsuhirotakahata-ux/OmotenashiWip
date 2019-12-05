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
    public interface IIC9L20141Service
    {
        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L20141ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate);

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>実行結果</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        List<IC9L20141ResultData> CheckAndSaveData(IC9L20141RequestXmlData xmlData);

        /// <summary>
        /// 来店目的の登録処理
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        void ResistVisitPurpose(IC9L20141RequestXmlData xmlData);

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        TVWL225TDTO GetNotifyVisitInfo(string notifyVisitId);

        /// <summary>
        /// 来店目的分類を確認し、洗車でもサービスでもない場合、洗車予約をキャンセル
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns></returns>
        void CheckCarWashCancel(IC9L20141RequestXmlData xmlData);

        /// <summary>
        /// 来店目的ワーク削除処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>処理結果</returns>
        int DeleteVisitPurpose(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr);

        /// <summary>
        /// モジュール固有の入力チェック
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <exception cref="WebServiceException">洗車を実施する目的が複数指定されている場合に送出する</exception>
        void CheckModuleInput(IC9L20141RequestXmlData xmlData);
    }
}
