using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// IC9L20135_カメラ設置場所一覧取得IFのインターフェイス
    /// </summary>
    public interface IIC9L20135Service
    {
        /// <summary>
        /// ゲートカメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>ゲートカメラ情報</returns>
        List<IC9L20135GateCameraData> GetGateCameraInfo(string kaisyaCd, string tenpoCd, string shainCd);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="data">ゲートカメラ情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L20135ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L20135GateCameraData> data, DateTime rcvDate);
    }
}
