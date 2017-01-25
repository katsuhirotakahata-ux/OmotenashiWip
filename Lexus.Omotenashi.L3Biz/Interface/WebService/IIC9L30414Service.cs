using System;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Interface.WebService
{
    public interface IIC9L30414Service
    {
        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        void CheckXmlData(IC9L30414RequestXmlData xmlData);

        /// <summary>
        /// 洗車待ち時間表示有無取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>洗車待ち時間表示有無</returns>
        string GetSettingMasterWashWaitTime(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 洗車待ち時間取得API実行
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>洗車待ち時間情報クラス</returns>
        VehicleWashWaitTimeModel.VehicleWashWaitTimeInfo GetVehicleWashWaitTime(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="dispKbn">洗車待ち表示有無</param>
        /// <param name="waitTime">洗車待ち時間</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L30414ResponseXmlData CreateResponseXml(string retCode, string msg, string dispKbn, string waitTIme, DateTime rcvDate);
    }
}
