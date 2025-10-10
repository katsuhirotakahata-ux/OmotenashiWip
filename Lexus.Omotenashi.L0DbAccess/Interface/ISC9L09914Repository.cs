using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ISC9L09914Repository
    {

        /// <summary>
        ///  通知履歴を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>通知履歴</returns>
        List<SC9L09914DTO> GetNotificationHistoryMaster(string cdKaisya, string cdTenpo);

        /// <summary>
        ///  車両情報を取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>車両情報</returns>
        CarInfoDTO GetCarInfo(string cdRtt);

        /// <summary>
        ///  車両情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>車両情報</returns>
        CarInfoDTO GetSendCarInfo(string cdKaisya, string cdTenpo, string cdCstmr);

        /// <summary>
        /// テーブル名を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdArea">エリアコード</param>
        /// <param name="cdTableNo">テーブルコード</param>
        /// <returns>テーブル名</returns>
        string GetTableName(string cdKaisya, string cdTenpo, string cdArea, string cdTableNo);

        /// <summary>
        /// エリア名を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdArea">エリアコード</param>
        /// <returns>エリア名</returns>
        SC9L09914AreaDataDTO GetAreaData(string cdKaisya, string cdTenpo, string cdArea);

        /// <summary>
        ///  留意事項を取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>留意事項</returns>
        string GetRyuui(string cdRtt);

        /// <summary>
        ///  店内移動時通知の顧客情報を取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>顧客情報</returns>
        SC9L09914CustomerInfoDTO GetCustomerInfo(string cdRtt);
    }
}
