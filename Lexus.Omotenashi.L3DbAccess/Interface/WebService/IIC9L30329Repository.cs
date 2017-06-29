using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30329;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30329_顧客詳細情報取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L30329Repository
    {
        /// <summary>
        /// 顧客情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        IC9L30329CustomerInfoDataDTO GetCustomerInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId);

        /// <summary>
        /// 顧客情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        IC9L30329CustomerInfoDataDTO GetCustomerInfoMeigi(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId);

        /// <summary>
        /// 呈茶実績情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>呈茶実績情報</returns>
        List<IC9L30329DrinkInfoDataDTO> GetDrinkInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, decimal customerId);

        /// <summary>
        /// 入出庫区分のリストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<IC9L30329NyusyukkoDataDTO> GetNyusyukkoNameInfo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 来店通知IDより来店者リストを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<IC9L30329_CustomerDTO> GetTeicyaCustomer(string kaisyaCd, string tenpoCd, string rttId);
    }
}
